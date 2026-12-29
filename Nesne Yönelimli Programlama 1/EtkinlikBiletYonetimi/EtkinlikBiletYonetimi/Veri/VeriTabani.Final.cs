using System.Data;
using System.Net.Mail;
using EtkinlikBiletYonetimi.Modeller;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace EtkinlikBiletYonetimi.Veri;

public sealed partial class VeriTabani
{
    public int KatilimciEkle(Katilimci katilimci)
    {
        if (string.IsNullOrWhiteSpace(katilimci.AdSoyad) || katilimci.AdSoyad.Trim().Length > 100)
            throw new ArgumentException("Katılımcı adı zorunludur ve en çok 100 karakter olmalıdır.");
        string eposta = katilimci.Eposta?.Trim() ?? "";
        if (eposta.Length > 150 || !MailAddress.TryCreate(eposta, out var adres) || adres.Address != eposta)
            throw new ArgumentException("Geçerli bir e-posta adresi girin.");
        if (katilimci.Yas is < 0 or > 120 || katilimci.Telefon?.Length > 20)
            throw new ArgumentException("Yaş veya telefon bilgisi geçersiz.");

        return KomutCalistir("""
            INSERT INTO dbo.Katilimcilar (AdSoyad, Eposta, Telefon, Yas)
            VALUES (@Ad, @Eposta, @Telefon, @Yas);
            """, Metin("@Ad", 100, katilimci.AdSoyad), Metin("@Eposta", 150, eposta),
            Metin("@Telefon", 20, katilimci.Telefon),
            new SqlParameter("@Yas", SqlDbType.Int) { Value = (object)katilimci.Yas ?? DBNull.Value });
    }

    public DataTable BiletDetayi(string biletNo)
    {
        return TabloGetir("""
            SELECT b.BiletNo, e.Ad AS Etkinlik, e.Tur, e.Tarih,
                   m.Ad AS Mekan, k.AdSoyad AS Katilimci, b.Kategori,
                   b.KoltukNo, b.Fiyat, b.SatisTarihi, b.GirisYapildi, b.GirisZamani
            FROM dbo.Biletler b
            JOIN dbo.Etkinlikler e ON b.EtkinlikId = e.EtkinlikId
            JOIN dbo.Mekanlar m ON e.MekanId = m.MekanId
            JOIN dbo.Katilimcilar k ON b.KatilimciId = k.KatilimciId
            WHERE b.BiletNo = @BiletNo;
            """, Metin("@BiletNo", 20, biletNo));
    }

    public GirisSonucu BiletGirisYap(int etkinlikId, string biletNo)
    {
        using var baglanti = BaglantiAc();
        using var islem = IslemBaslat(baglanti);
        using var guncelle = KomutOlustur(baglanti, """
            UPDATE dbo.Biletler
            SET GirisYapildi = 1, GirisZamani = @Zaman
            WHERE BiletNo = @BiletNo AND EtkinlikId = @EtkinlikId AND GirisYapildi = 0;
            """, islem);
        ParametreEkle(guncelle, Metin("@BiletNo", 20, biletNo), Kimlik("@EtkinlikId", etkinlikId),
            ZamanParametresi("@Zaman", DateTime.Now));

        if (guncelle.ExecuteNonQuery() == 1)
        {
            islem.Commit();
            return GirisSonucu.Onaylandi;
        }

        using var ara = KomutOlustur(baglanti, """
            SELECT EtkinlikId FROM dbo.Biletler WHERE BiletNo = @BiletNo;
            """, islem);
        ParametreEkle(ara, Metin("@BiletNo", 20, biletNo));
        object kayit = ara.ExecuteScalar();
        islem.Commit();

        if (kayit is null)
            return GirisSonucu.Bulunamadi;

        return Convert.ToInt32(kayit) == etkinlikId ? GirisSonucu.Kullanilmis : GirisSonucu.YanlisEtkinlik;
    }

    public DataTable SatisRaporu(DateTime baslangic, DateTime bitis, string tur = null)
    {
        return TabloGetir("""
            SELECT b.BiletNo, e.Ad AS Etkinlik, e.Tur, b.SatisTarihi,
                   b.Kategori, b.KoltukNo, b.Fiyat, k.AdSoyad AS Katilimci
            FROM dbo.Biletler b
            JOIN dbo.Etkinlikler e ON b.EtkinlikId = e.EtkinlikId
            JOIN dbo.Katilimcilar k ON b.KatilimciId = k.KatilimciId
            WHERE b.SatisTarihi >= @Baslangic AND b.SatisTarihi < @Bitis
              AND (@Tur IS NULL OR e.Tur = @Tur)
            ORDER BY b.SatisTarihi DESC, b.BiletNo;
            """, ZamanParametresi("@Baslangic", baslangic), ZamanParametresi("@Bitis", bitis),
            Metin("@Tur", 20, tur));
    }

    public DataTable DolulukRaporu(DateTime baslangic, DateTime bitis, string tur = null, int? mekanId = null)
    {
        return TabloGetir("""
            SELECT e.Ad AS Etkinlik, e.Tur, e.Tarih, m.Ad AS Mekan, e.Kapasite,
                   COUNT(b.BiletId) AS Satilan, COALESCE(SUM(b.Fiyat), 0) AS Tutar,
                   SUM(CASE WHEN b.GirisYapildi = 1 THEN 1 ELSE 0 END) AS Girisler
            FROM dbo.Etkinlikler e
            JOIN dbo.Mekanlar m ON e.MekanId = m.MekanId
            LEFT JOIN dbo.Biletler b ON e.EtkinlikId = b.EtkinlikId
            WHERE e.Tarih >= @Baslangic AND e.Tarih < @Bitis
              AND (@Tur IS NULL OR e.Tur = @Tur)
              AND (@MekanId IS NULL OR e.MekanId = @MekanId)
            GROUP BY e.EtkinlikId, e.Ad, e.Tur, e.Tarih, m.Ad, e.Kapasite
            ORDER BY e.Tarih, e.EtkinlikId;
            """, ZamanParametresi("@Baslangic", baslangic), ZamanParametresi("@Bitis", bitis),
            Metin("@Tur", 20, tur),
            new SqlParameter("@MekanId", SqlDbType.Int) { Value = (object)mekanId ?? DBNull.Value });
    }

    public DataTable KatilimciBiletGecmisi(int katilimciId)
    {
        return TabloGetir("""
            SELECT b.BiletNo, e.Ad AS Etkinlik, e.Tur, b.SatisTarihi, b.Kategori,
                   b.KoltukNo, b.Fiyat, b.GirisYapildi, b.GirisZamani
            FROM dbo.Biletler b
            JOIN dbo.Etkinlikler e ON b.EtkinlikId = e.EtkinlikId
            WHERE b.KatilimciId = @KatilimciId
            ORDER BY b.SatisTarihi DESC, b.BiletNo;
            """, Kimlik("@KatilimciId", katilimciId));
    }

    public bool SqliteKullaniliyor => sqliteYolu is not null;

    public void YedekAl(string yol)
    {
        if (!SqliteKullaniliyor)
        {
            KomutCalistir("""
                BACKUP DATABASE EtkinlikBiletDB TO DISK = @Yol WITH COPY_ONLY, INIT;
                """, Metin("@Yol", 4000, yol));
            return;
        }

        if (string.Equals(Path.GetFullPath(yol), Path.GetFullPath(sqliteYolu), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Yedek için farklı bir dosya seçin.");

        using var kaynak = (SqliteConnection)BaglantiAc();
        using var hedef = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = yol }.ToString());
        hedef.Open();
        kaynak.BackupDatabase(hedef);
    }

    private static SqlParameter ZamanParametresi(string ad, DateTime zaman)
    {
        return new SqlParameter(ad, SqlDbType.DateTime) { Value = zaman };
    }
}
