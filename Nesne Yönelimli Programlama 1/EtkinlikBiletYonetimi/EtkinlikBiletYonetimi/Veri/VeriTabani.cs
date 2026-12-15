using System.Data;
using EtkinlikBiletYonetimi.Modeller;
using Microsoft.Data.SqlClient;

namespace EtkinlikBiletYonetimi.Veri;

public sealed class VeriTabani
{
    private const string BaglantiCumlesi =
        @"Server=(localdb)\MSSQLLocalDB;Database=EtkinlikBiletDB;Integrated Security=True;TrustServerCertificate=True;";

    public DataTable MekanlariListele()
    {
        return TabloGetir("""
            SELECT MekanId, Ad, Adres, Sehir, Kapasite
            FROM dbo.Mekanlar
            ORDER BY Ad, MekanId;
            """);
    }

    public DataTable EtkinlikleriListele()
    {
        return TabloGetir("""
            SELECT e.EtkinlikId, e.Ad, e.Tur, e.Tarih, e.MekanId, m.Ad AS MekanAdi,
                   e.Kapasite, e.TemelFiyat, e.Aciklama, e.Sanatci, e.Yonetmen, e.Konusmaci
            FROM dbo.Etkinlikler AS e
            INNER JOIN dbo.Mekanlar AS m ON m.MekanId = e.MekanId
            ORDER BY e.Tarih, e.EtkinlikId;
            """);
    }

    public void MekanEkle(Mekan mekan)
    {
        KomutCalistir("""
            INSERT INTO dbo.Mekanlar (Ad, Adres, Sehir, Kapasite)
            VALUES (@Ad, @Adres, @Sehir, @Kapasite);
            """,
            Metin("@Ad", 100, mekan.Ad),
            Metin("@Adres", 200, mekan.Adres),
            Metin("@Sehir", 50, mekan.Sehir),
            new SqlParameter("@Kapasite", SqlDbType.Int) { Value = mekan.Kapasite });
    }

    public bool EtkinlikEkle(Etkinlik etkinlik)
    {
        return KomutCalistir("""
            INSERT INTO dbo.Etkinlikler
                (Ad, Tur, Tarih, MekanId, Kapasite, TemelFiyat, Aciklama, Sanatci, Yonetmen, Konusmaci)
            SELECT @Ad, @Tur, @Tarih, m.MekanId, @Kapasite, @TemelFiyat, @Aciklama, @Sanatci, @Yonetmen, @Konusmaci
            FROM dbo.Mekanlar AS m
            WHERE m.MekanId = @MekanId AND @Kapasite <= m.Kapasite;
            """, EtkinlikParametreleri(etkinlik)) > 0;
    }

    public bool EtkinlikGuncelle(Etkinlik etkinlik)
    {
        var parametreler = EtkinlikParametreleri(etkinlik);
        parametreler.Add(new SqlParameter("@EtkinlikId", SqlDbType.Int) { Value = etkinlik.EtkinlikId });

        return KomutCalistir("""
            UPDATE e
            SET Ad = @Ad, Tur = @Tur, Tarih = @Tarih, MekanId = m.MekanId,
                Kapasite = @Kapasite, TemelFiyat = @TemelFiyat, Aciklama = @Aciklama,
                Sanatci = @Sanatci, Yonetmen = @Yonetmen, Konusmaci = @Konusmaci
            FROM dbo.Etkinlikler AS e
            INNER JOIN dbo.Mekanlar AS m ON m.MekanId = @MekanId
            WHERE e.EtkinlikId = @EtkinlikId
              AND @Kapasite <= m.Kapasite
              AND @Kapasite >= (SELECT COUNT(*) FROM dbo.Biletler WHERE EtkinlikId = e.EtkinlikId);
            """, parametreler) > 0;
    }

    public bool EtkinlikSil(int etkinlikId)
    {
        return KomutCalistir("""
            DELETE FROM dbo.Etkinlikler
            WHERE EtkinlikId = @EtkinlikId;
            """, new SqlParameter("@EtkinlikId", SqlDbType.Int) { Value = etkinlikId }) > 0;
    }

    public List<Etkinlik> SatisEtkinlikleriniListele()
    {
        using var tablo = TabloGetir("""
            SELECT EtkinlikId, Ad, Tur, Tarih, Kapasite, TemelFiyat
            FROM dbo.Etkinlikler
            ORDER BY Tarih, EtkinlikId;
            """);
        return tablo.Rows.Cast<DataRow>().Select(SatisEtkinligiOlustur).ToList();
    }

    public DataTable KatilimcilariListele()
    {
        return TabloGetir("""
            SELECT KatilimciId, CONCAT(AdSoyad, N' · ', Eposta) AS Katilimci
            FROM dbo.Katilimcilar
            ORDER BY AdSoyad, KatilimciId;
            """);
    }

    public Bilet BiletSat(int etkinlikId, int katilimciId, string kategori, string koltukNo)
    {
        using var baglanti = new SqlConnection(BaglantiCumlesi);
        baglanti.Open();
        // Aynı etkinlik için satışlar sırayla ilerler. Kapasite kontrolü ve kayıt birlikte tamamlanır.
        using var islem = baglanti.BeginTransaction();
        using var etkinlikKomutu = new SqlCommand("""
            SELECT EtkinlikId, Ad, Tur, Tarih, Kapasite, TemelFiyat
            FROM dbo.Etkinlikler WITH (UPDLOCK, HOLDLOCK)
            WHERE EtkinlikId = @EtkinlikId;
            """, baglanti, islem);
        etkinlikKomutu.Parameters.Add("@EtkinlikId", SqlDbType.Int).Value = etkinlikId;
        using var etkinlikTablosu = new DataTable();
        using (var okuyucu = etkinlikKomutu.ExecuteReader())
            etkinlikTablosu.Load(okuyucu);

        if (etkinlikTablosu.Rows.Count == 0)
            throw new InvalidOperationException("Etkinlik artık mevcut değil. Satış ekranını yeniden açın.");

        Etkinlik etkinlik = SatisEtkinligiOlustur(etkinlikTablosu.Rows[0]);
        using var sayim = new SqlCommand("""
            SELECT COUNT(*) FROM dbo.Biletler WHERE EtkinlikId = @EtkinlikId;
            """, baglanti, islem);
        sayim.Parameters.Add("@EtkinlikId", SqlDbType.Int).Value = etkinlikId;
        int satilanBilet = (int)sayim.ExecuteScalar();

        if (satilanBilet >= etkinlik.Kapasite)
            throw new KapasiteDoluException();

        string koltuk = etkinlik is Tiyatro ? koltukNo?.Trim().ToUpperInvariant() : null;
        if (!etkinlik.KapasiteKontrol(satilanBilet, koltuk))
            throw new ArgumentException("Kapasiteye uygun bir koltuk girin. Örnek: A-01.");

        decimal fiyat = etkinlik.BiletFiyatiHesapla(kategori);
        if (fiyat > 99999999.99m)
            throw new InvalidOperationException("Hesaplanan bilet fiyatı veritabanının üst sınırını aşıyor.");

        var bilet = new Bilet
        {
            BiletNo = "TKT-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant(),
            EtkinlikId = etkinlikId,
            KatilimciId = katilimciId,
            Kategori = kategori,
            KoltukNo = koltuk,
            Fiyat = fiyat,
            SatisTarihi = DateTime.Now
        };

        using var ekle = new SqlCommand("""
            INSERT INTO dbo.Biletler
                (BiletNo, EtkinlikId, KatilimciId, Kategori, KoltukNo, Fiyat, SatisTarihi)
            VALUES (@BiletNo, @EtkinlikId, @KatilimciId, @Kategori, @KoltukNo, @Fiyat, @SatisTarihi);
            """, baglanti, islem);
        ekle.Parameters.AddRange(
        [
            Metin("@BiletNo", 20, bilet.BiletNo),
            new SqlParameter("@EtkinlikId", SqlDbType.Int) { Value = bilet.EtkinlikId },
            new SqlParameter("@KatilimciId", SqlDbType.Int) { Value = bilet.KatilimciId },
            Metin("@Kategori", 20, bilet.Kategori),
            Metin("@KoltukNo", 10, bilet.KoltukNo),
            new SqlParameter("@Fiyat", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = bilet.Fiyat },
            new SqlParameter("@SatisTarihi", SqlDbType.DateTime) { Value = bilet.SatisTarihi }
        ]);
        ekle.ExecuteNonQuery();
        islem.Commit();
        return bilet;
    }

    private static Etkinlik SatisEtkinligiOlustur(DataRow satir)
    {
        string tur = satir.Field<string>("Tur");
        Etkinlik etkinlik = tur switch
        {
            "Konser" => new Konser(),
            "Tiyatro" => new Tiyatro(),
            "Seminer" => new Seminer(),
            _ => throw new InvalidOperationException("Etkinlik türü tanınmadı.")
        };
        etkinlik.EtkinlikId = satir.Field<int>("EtkinlikId");
        etkinlik.Ad = satir.Field<string>("Ad");
        etkinlik.Tur = tur;
        etkinlik.Tarih = satir.Field<DateTime>("Tarih");
        etkinlik.Kapasite = satir.Field<int>("Kapasite");
        etkinlik.TemelFiyat = satir.Field<decimal>("TemelFiyat");
        return etkinlik;
    }

    private static List<SqlParameter> EtkinlikParametreleri(Etkinlik etkinlik)
    {
        return
        [
            Metin("@Ad", 150, etkinlik.Ad),
            Metin("@Tur", 20, etkinlik.Tur),
            new SqlParameter("@Tarih", SqlDbType.DateTime) { Value = etkinlik.Tarih },
            new SqlParameter("@MekanId", SqlDbType.Int) { Value = etkinlik.MekanId },
            new SqlParameter("@Kapasite", SqlDbType.Int) { Value = etkinlik.Kapasite },
            new SqlParameter("@TemelFiyat", SqlDbType.Decimal)
            {
                Precision = 10,
                Scale = 2,
                Value = etkinlik.TemelFiyat
            },
            Metin("@Aciklama", 500, etkinlik.Aciklama),
            Metin("@Sanatci", 100, (etkinlik as Konser)?.Sanatci),
            Metin("@Yonetmen", 100, (etkinlik as Tiyatro)?.Yonetmen),
            Metin("@Konusmaci", 100, (etkinlik as Seminer)?.Konusmaci)
        ];
    }

    private static SqlParameter Metin(string ad, int uzunluk, string deger)
    {
        return new SqlParameter(ad, SqlDbType.NVarChar, uzunluk)
        {
            Value = string.IsNullOrWhiteSpace(deger) ? DBNull.Value : (object)deger.Trim()
        };
    }

    private static DataTable TabloGetir(string sorgu)
    {
        using var baglanti = new SqlConnection(BaglantiCumlesi);
        using var komut = new SqlCommand(sorgu, baglanti);
        baglanti.Open();
        using var okuyucu = komut.ExecuteReader();
        var tablo = new DataTable();
        tablo.Load(okuyucu);
        return tablo;
    }

    private static int KomutCalistir(string sorgu, params SqlParameter[] parametreler)
    {
        using var baglanti = new SqlConnection(BaglantiCumlesi);
        using var komut = new SqlCommand(sorgu, baglanti);
        komut.Parameters.AddRange(parametreler);
        baglanti.Open();
        return komut.ExecuteNonQuery();
    }

    private static int KomutCalistir(string sorgu, List<SqlParameter> parametreler)
    {
        return KomutCalistir(sorgu, parametreler.ToArray());
    }
}
