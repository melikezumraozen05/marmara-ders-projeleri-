using System.Data;
using System.Globalization;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed record RaporBolumu(string Baslik, string Donem, DataTable Tablo);

public sealed class GiseRaporu : IDisposable
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public IReadOnlyList<RaporBolumu> Bolumler { get; }
    public DateTime Gun { get; }

    private GiseRaporu(DateTime gun, IReadOnlyList<RaporBolumu> bolumler)
    {
        Gun = gun;
        Bolumler = bolumler;
    }

    public static GiseRaporu Hazirla(VeriTabani veri, DateTime tarih)
    {
        DateTime gun = tarih.Date;
        DateTime dolulukBitisi = gun.AddDays(30);
        var bolumler = new List<RaporBolumu>(3);
        try
        {
            DataTable satislar = veri.SatisRaporu(gun, gun.AddDays(1));
            bolumler.Add(new RaporBolumu("Günlük satışlar", SatisOzeti(gun, satislar), satislar));

            DataTable sinema = satislar.Clone();
            foreach (DataRow satir in satislar.Rows)
                if (satir.Field<string>("Tur") == "Sinema")
                    sinema.ImportRow(satir);
            bolumler.Add(new RaporBolumu("Sinema satışları", SatisOzeti(gun, sinema), sinema));

            DataTable doluluk = veri.DolulukRaporu(gun, dolulukBitisi);
            bolumler.Add(new RaporBolumu("Doluluk oranları",
                $"Etkinlik tarihleri {gun:dd.MM.yyyy} – {dolulukBitisi.AddDays(-1):dd.MM.yyyy}", doluluk));
            DolulukOraniniEkle(doluluk);
            foreach (RaporBolumu bolum in bolumler)
                SutunlariAdlandir(bolum.Tablo);
            return new GiseRaporu(gun, bolumler);
        }
        catch
        {
            foreach (RaporBolumu bolum in bolumler)
                bolum.Tablo.Dispose();
            throw;
        }
    }

    public DataTable Onizleme()
    {
        var tablo = new DataTable();
        tablo.Columns.Add("Rapor bölümü", typeof(string));
        tablo.Columns.Add("Kapsam", typeof(string));
        tablo.Columns.Add("Kayıt sayısı", typeof(int));
        foreach (RaporBolumu bolum in Bolumler)
            tablo.Rows.Add(bolum.Baslik, bolum.Donem, bolum.Tablo.Rows.Count);
        return tablo;
    }

    internal static void DolulukOraniniEkle(DataTable tablo)
    {
        tablo.Columns.Add("Doluluk", typeof(decimal));
        foreach (DataRow satir in tablo.Rows)
            satir["Doluluk"] = satir.Field<int>("Satilan") / (decimal)satir.Field<int>("Kapasite");
    }

    internal static void SutunlariAdlandir(DataTable tablo)
    {
        foreach (var (ad, etiket) in new (string, string)[]
        {
            ("BiletNo", "Bilet no"), ("Tur", "Tür"), ("Mekan", "Mekân"), ("Katilimci", "Katılımcı"),
            ("SatisTarihi", "Satış tarihi"), ("KoltukNo", "Koltuk"), ("Satilan", "Satılan"),
            ("Girisler", "Girişler"), ("GirisYapildi", "Giriş yapıldı"), ("GirisZamani", "Giriş zamanı")
        })
            if (tablo.Columns.Contains(ad))
                tablo.Columns[ad].ColumnName = etiket;
    }

    public void Dispose()
    {
        foreach (RaporBolumu bolum in Bolumler)
            bolum.Tablo.Dispose();
    }

    private static string SatisOzeti(DateTime gun, DataTable tablo)
    {
        decimal gelir = tablo.Rows.Cast<DataRow>().Sum(satir => satir.Field<decimal>("Fiyat"));
        return $"{gun:dd.MM.yyyy} | {tablo.Rows.Count} bilet · {gelir.ToString("C2", Turkce)}";
    }
}
