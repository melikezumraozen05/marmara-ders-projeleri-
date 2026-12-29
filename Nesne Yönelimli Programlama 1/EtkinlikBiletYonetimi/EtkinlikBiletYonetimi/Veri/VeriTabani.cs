using System.Data;
using System.Data.Common;
using System.Globalization;
using EtkinlikBiletYonetimi.Modeller;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace EtkinlikBiletYonetimi.Veri;

public sealed partial class VeriTabani
{
    private const string BaglantiCumlesi =
        @"Server=(localdb)\MSSQLLocalDB;Database=EtkinlikBiletDB;Integrated Security=True;TrustServerCertificate=True;";

    private readonly string sqliteYolu;

    public VeriTabani(bool sqlServer = false, string dosyaYolu = null)
    {
        if (sqlServer)
            return;

        sqliteYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EtkinlikBiletYonetimi", "EtkinlikFinal.db");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(sqliteYolu))!);
        using var baglanti = (SqliteConnection)BaglantiAc();
        using var islem = baglanti.BeginTransaction(deferred: false);
        using var kontrol = KomutOlustur(baglanti, "PRAGMA user_version;", islem);
        long surum = Convert.ToInt64(kontrol.ExecuteScalar(), CultureInfo.InvariantCulture);
        if (surum == 0)
        {
            using var kaynak = typeof(VeriTabani).Assembly.GetManifestResourceStream("OrnekVeri.sqlite.sql")
                ?? throw new InvalidOperationException("Örnek veri betiği bulunamadı.");
            using var okuyucu = new StreamReader(kaynak);
            using var kurulum = KomutOlustur(baglanti, okuyucu.ReadToEnd(), islem);
            kurulum.ExecuteNonQuery();
            using var kaydet = KomutOlustur(baglanti, "PRAGMA user_version = 1;", islem);
            kaydet.ExecuteNonQuery();
        }
        islem.Commit();
    }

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
            UPDATE dbo.Etkinlikler
            SET Ad = @Ad, Tur = @Tur, Tarih = @Tarih, MekanId = @MekanId,
                Kapasite = @Kapasite, TemelFiyat = @TemelFiyat, Aciklama = @Aciklama,
                Sanatci = @Sanatci, Yonetmen = @Yonetmen, Konusmaci = @Konusmaci
            WHERE EtkinlikId = @EtkinlikId
              AND @Kapasite <= (SELECT Kapasite FROM dbo.Mekanlar WHERE MekanId = @MekanId)
              AND @Kapasite >= (SELECT COUNT(*) FROM dbo.Biletler WHERE EtkinlikId = @EtkinlikId)
              AND (Tur = @Tur OR NOT EXISTS (SELECT 1 FROM dbo.Biletler WHERE EtkinlikId = @EtkinlikId));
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
        string ad = sqliteYolu is null ? "CONCAT(AdSoyad, N' · ', Eposta)" : "(AdSoyad || ' · ' || Eposta)";
        return TabloGetir($"""
            SELECT KatilimciId, {ad} AS Katilimci FROM dbo.Katilimcilar ORDER BY AdSoyad, KatilimciId;
            """);
    }

    public Bilet BiletSat(int etkinlikId, int katilimciId, string kategori, string koltukNo)
    {
        using var baglanti = BaglantiAc();
        // Aynı etkinlik için satışlar sırayla ilerler. Kapasite kontrolü ve kayıt birlikte tamamlanır.
        using var islem = IslemBaslat(baglanti);
        using var etkinlikKomutu = KomutOlustur(baglanti, """
            SELECT EtkinlikId, Ad, Tur, Tarih, Kapasite, TemelFiyat
            FROM dbo.Etkinlikler WITH (UPDLOCK, HOLDLOCK)
            WHERE EtkinlikId = @EtkinlikId;
            """, islem);
        ParametreEkle(etkinlikKomutu, Kimlik("@EtkinlikId", etkinlikId));
        using var etkinlikTablosu = KomutuOku(etkinlikKomutu);

        if (etkinlikTablosu.Rows.Count == 0)
            throw new InvalidOperationException("Etkinlik artık mevcut değil. Satış ekranını yeniden açın.");

        Etkinlik etkinlik = SatisEtkinligiOlustur(etkinlikTablosu.Rows[0]);
        if (etkinlik.Tarih <= DateTime.Now)
            throw new InvalidOperationException("Başlamış veya geçmiş etkinliğe bilet satılamaz.");

        using var sayim = KomutOlustur(baglanti, """
            SELECT COUNT(*) FROM dbo.Biletler WHERE EtkinlikId = @EtkinlikId;
            """, islem);
        ParametreEkle(sayim, Kimlik("@EtkinlikId", etkinlikId));
        int satilanBilet = Convert.ToInt32(sayim.ExecuteScalar(), CultureInfo.InvariantCulture);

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

        using var ekle = KomutOlustur(baglanti, """
            INSERT INTO dbo.Biletler
                (BiletNo, EtkinlikId, KatilimciId, Kategori, KoltukNo, Fiyat, SatisTarihi)
            VALUES (@BiletNo, @EtkinlikId, @KatilimciId, @Kategori, @KoltukNo, @Fiyat, @SatisTarihi);
            """, islem);
        ParametreEkle(ekle,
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
            "Sinema" => new Sinema(),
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

    private DbConnection BaglantiAc()
    {
        DbConnection baglanti = sqliteYolu is null
            ? new SqlConnection(BaglantiCumlesi)
            : new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = sqliteYolu,
                ForeignKeys = true
            }.ToString());
        try
        {
            baglanti.Open();
            return baglanti;
        }
        catch
        {
            baglanti.Dispose();
            throw;
        }
    }

    private static DbTransaction IslemBaslat(DbConnection baglanti)
    {
        return baglanti is SqliteConnection sqlite
            ? sqlite.BeginTransaction(deferred: false)
            : baglanti.BeginTransaction();
    }

    private DbCommand KomutOlustur(DbConnection baglanti, string sorgu, DbTransaction islem = null)
    {
        var komut = baglanti.CreateCommand();
        komut.CommandText = sqliteYolu is null ? sorgu
            : sorgu.Replace("dbo.", "").Replace(" WITH (UPDLOCK, HOLDLOCK)", "");
        komut.Transaction = islem;
        return komut;
    }

    private static SqlParameter Kimlik(string ad, int deger)
    {
        return new SqlParameter(ad, SqlDbType.Int) { Value = deger };
    }

    private static void ParametreEkle(DbCommand komut, params SqlParameter[] parametreler)
    {
        foreach (var parametre in parametreler)
        {
            if (komut is SqlCommand sql)
                sql.Parameters.Add(parametre);
            else if (komut is SqliteCommand sqlite)
                sqlite.Parameters.AddWithValue(parametre.ParameterName, parametre.Value is DateTime zaman
                    ? zaman.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                    : parametre.Value);
        }
    }

    private static DataTable KomutuOku(DbCommand komut)
    {
        using var okuyucu = komut.ExecuteReader();
        var tablo = new DataTable();
        for (int i = 0; i < okuyucu.FieldCount; i++)
        {
            string ad = okuyucu.GetName(i);
            Type tip = ad switch
            {
                "EtkinlikId" or "KatilimciId" or "MekanId" or "Kapasite" or "Satilan" or "Girisler" => typeof(int),
                "Tarih" or "SatisTarihi" or "GirisZamani" => typeof(DateTime),
                "TemelFiyat" or "Fiyat" or "Tutar" => typeof(decimal),
                "GirisYapildi" => typeof(bool),
                _ => typeof(string)
            };
            tablo.Columns.Add(ad, tip);
        }

        while (okuyucu.Read())
        {
            DataRow satir = tablo.NewRow();
            for (int i = 0; i < okuyucu.FieldCount; i++)
            {
                if (!okuyucu.IsDBNull(i))
                    satir[i] = Convert.ChangeType(okuyucu.GetValue(i), tablo.Columns[i].DataType, CultureInfo.InvariantCulture);
            }

            tablo.Rows.Add(satir);
        }

        return tablo;
    }

    private DataTable TabloGetir(string sorgu, params SqlParameter[] parametreler)
    {
        using var baglanti = BaglantiAc();
        using var komut = KomutOlustur(baglanti, sorgu);
        ParametreEkle(komut, parametreler);
        return KomutuOku(komut);
    }

    private int KomutCalistir(string sorgu, params SqlParameter[] parametreler)
    {
        using var baglanti = BaglantiAc();
        using var komut = KomutOlustur(baglanti, sorgu);
        ParametreEkle(komut, parametreler);
        return komut.ExecuteNonQuery();
    }

    private int KomutCalistir(string sorgu, List<SqlParameter> parametreler)
    {
        return KomutCalistir(sorgu, parametreler.ToArray());
    }

    public static bool IliskiEngeli(DbException hata)
    {
        return hata is SqlException { Number: 547 } or SqliteException { SqliteExtendedErrorCode: 787 };
    }

    public static bool KoltukSatilmis(DbException hata)
    {
        return hata switch
        {
            SqlException { Number: 2601 or 2627 } => hata.Message.Contains("UX_Biletler_EtkinlikKoltuk"),
            SqliteException { SqliteExtendedErrorCode: 2067 } => hata.Message.Contains("Biletler.KoltukNo"),
            _ => false
        };
    }
}
