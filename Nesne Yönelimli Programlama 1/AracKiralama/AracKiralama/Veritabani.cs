using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AracKiralama
{
    internal sealed class Veritabani
    {
        public const string Musait = "Müsait";
        public const string Kirada = "Kirada";
        private const string TeslimEdildi = "Teslim Edildi";
        private const decimal EnYuksekToplam = 99999999.99m;
        private const string AracAlanlari =
            "AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum";

        private static string BaglantiDizesi
        {
            get
            {
                string ayar = Environment.GetEnvironmentVariable("ARAC_KIRALAMA_CONNECTION_STRING");
                if (!string.IsNullOrWhiteSpace(ayar))
                    return ayar;

                ConnectionStringSettings yerelAyar = ConfigurationManager.ConnectionStrings["AracKiralamaDB"];
                if (yerelAyar == null)
                    throw new ConfigurationErrorsException("App.config içinde AracKiralamaDB bağlantısı eksik.");

                return yerelAyar.ConnectionString;
            }
        }

        public void KurulumuHazirla()
        {
            var sunucu = new SqlConnectionStringBuilder(BaglantiDizesi) { InitialCatalog = "master" };
            using (var baglanti = new SqlConnection(sunucu.ConnectionString))
            using (Stream akis = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("AracKiralama.AracKiralamaDB.sql"))
            using (var okuyucu = new StreamReader(akis))
            {
                baglanti.Open();
                string[] bolumler = Regex.Split(okuyucu.ReadToEnd(), @"^\s*GO\s*$",
                    RegexOptions.Multiline | RegexOptions.IgnoreCase);
                foreach (string bolum in bolumler)
                {
                    if (string.IsNullOrWhiteSpace(bolum))
                        continue;

                    using (var komut = new SqlCommand(bolum, baglanti))
                    {
                        komut.CommandTimeout = 60;
                        komut.ExecuteNonQuery();
                    }
                }
            }
        }

        public DataTable AraclariListele(string arama, bool sadeceMusait)
        {
            const string filtre = @"
                WHERE (@Arama = N'' OR CHARINDEX(@Arama, Marka) > 0 OR CHARINDEX(@Arama, Model) > 0)
                  AND (@SadeceMusait = 0 OR Durum = @Musait)
                ORDER BY AracId DESC;";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            using (var komut = new SqlCommand("SELECT " + AracAlanlari + " FROM dbo.Araclar " + filtre, baglanti))
            {
                komut.Parameters.Add("@Arama", SqlDbType.NVarChar, 50).Value = arama;
                komut.Parameters.Add("@SadeceMusait", SqlDbType.Bit).Value = sadeceMusait;
                komut.Parameters.Add("@Musait", SqlDbType.NVarChar, 20).Value = Musait;
                return TabloGetir(komut);
            }
        }

        public DataTable AraciGetir(int aracId)
        {
            string sorgu = "SELECT " + AracAlanlari + " FROM dbo.Araclar WHERE AracId = @AracId;";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            using (var komut = new SqlCommand(sorgu, baglanti))
            {
                komut.Parameters.Add("@AracId", SqlDbType.Int).Value = aracId;
                return TabloGetir(komut);
            }
        }

        public DataTable KiralamalariListele()
        {
            const string sorgu = @"
                SELECT k.KiralamaId, k.AracId, a.Marka, a.Model, k.MusteriAdSoyad,
                       k.BaslangicTarihi, k.GunSayisi, k.ToplamUcret, k.TeslimDurumu
                FROM dbo.Kiralamalar AS k
                INNER JOIN dbo.Araclar AS a ON a.AracId = k.AracId
                ORDER BY k.KiralamaId DESC;";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            using (var komut = new SqlCommand(sorgu, baglanti))
                return TabloGetir(komut);
        }

        public int AracEkle(Otomobil arac)
        {
            const string sorgu = @"
                INSERT INTO dbo.Araclar
                    (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru)
                OUTPUT INSERTED.AracId
                VALUES (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru);";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            using (var komut = new SqlCommand(sorgu, baglanti))
            {
                komut.Parameters.Add("@Marka", SqlDbType.NVarChar, 50).Value = arac.marka;
                komut.Parameters.Add("@Model", SqlDbType.NVarChar, 50).Value = arac.model;
                komut.Parameters.Add("@Renk", SqlDbType.NVarChar, 30).Value = arac.renk;
                komut.Parameters.Add("@UretimYili", SqlDbType.Int).Value = arac.uretimYili;
                UcretParametresiEkle(komut, "@GunlukUcret", arac.gunlukUcret);
                komut.Parameters.Add("@KapiSayisi", SqlDbType.Int).Value = arac.kapiSayisi;
                komut.Parameters.Add("@YakitTuru", SqlDbType.NVarChar, 30).Value = arac.yakitTuru;
                komut.Parameters.Add("@VitesTuru", SqlDbType.NVarChar, 30).Value = arac.vitesTuru;
                baglanti.Open();
                return (int)komut.ExecuteScalar();
            }
        }

        public decimal UcretHesapla(int aracId, int gun)
        {
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            {
                baglanti.Open();
                Otomobil arac = MusaitAraciOku(baglanti, null, aracId);
                return ToplamUcretiDogrula(arac.KiralamaUcretiHesapla(gun));
            }
        }

        public decimal Kirala(int aracId, string musteri, string telefon, DateTime baslangic, int gun)
        {
            const string sorgu = @"
                INSERT INTO dbo.Kiralamalar
                    (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret)
                VALUES (@AracId, @Musteri, @Telefon, @Baslangic, @Gun, @Toplam);";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            {
                baglanti.Open();
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    Otomobil arac = MusaitAraciOku(baglanti, islem, aracId);
                    decimal toplam = ToplamUcretiDogrula(arac.KiralamaUcretiHesapla(gun));
                    AracDurumGuncelle(baglanti, islem, aracId, Musait, Kirada);

                    using (var komut = new SqlCommand(sorgu, baglanti, islem))
                    {
                        komut.Parameters.Add("@AracId", SqlDbType.Int).Value = aracId;
                        komut.Parameters.Add("@Musteri", SqlDbType.NVarChar, 100).Value = musteri;
                        komut.Parameters.Add("@Telefon", SqlDbType.NVarChar, 20).Value = telefon;
                        komut.Parameters.Add("@Baslangic", SqlDbType.Date).Value = baslangic.Date;
                        komut.Parameters.Add("@Gun", SqlDbType.Int).Value = gun;
                        UcretParametresiEkle(komut, "@Toplam", toplam);
                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                    return toplam;
                }
            }
        }

        public void TeslimAl(int aracId)
        {
            const string sorgu = @"
                UPDATE dbo.Kiralamalar SET TeslimDurumu = @TeslimEdildi
                WHERE AracId = @AracId AND TeslimDurumu = @Kirada;";
            using (var baglanti = new SqlConnection(BaglantiDizesi))
            {
                baglanti.Open();
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    AracDurumGuncelle(baglanti, islem, aracId, Kirada, Musait);
                    using (var komut = new SqlCommand(sorgu, baglanti, islem))
                    {
                        komut.Parameters.Add("@AracId", SqlDbType.Int).Value = aracId;
                        komut.Parameters.Add("@Kirada", SqlDbType.NVarChar, 20).Value = Kirada;
                        komut.Parameters.Add("@TeslimEdildi", SqlDbType.NVarChar, 20).Value = TeslimEdildi;
                        if (komut.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Bu araca ait aktif kiralama kaydı bulunamadı.");
                    }
                    islem.Commit();
                }
            }
        }

        private static Otomobil MusaitAraciOku(SqlConnection baglanti, SqlTransaction islem, int aracId)
        {
            // İşlem sırasında aynı araç satırında ikinci kiralama tamamlanamaz.
            string kilit = islem == null ? "" : " WITH (UPDLOCK, HOLDLOCK)";
            string sorgu = "SELECT " + AracAlanlari + " FROM dbo.Araclar" + kilit + " WHERE AracId = @AracId;";
            using (var komut = new SqlCommand(sorgu, baglanti, islem))
            {
                komut.Parameters.Add("@AracId", SqlDbType.Int).Value = aracId;
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read() || (string)okuyucu["Durum"] != Musait)
                        throw new InvalidOperationException("Seçilen araç müsait değil.");

                    return new Otomobil((string)okuyucu["Marka"], (string)okuyucu["Model"], (string)okuyucu["Renk"],
                        (int)okuyucu["UretimYili"], (decimal)okuyucu["GunlukUcret"], (int)okuyucu["KapiSayisi"],
                        (string)okuyucu["YakitTuru"], (string)okuyucu["VitesTuru"]);
                }
            }
        }

        private static void AracDurumGuncelle(SqlConnection baglanti, SqlTransaction islem,
            int aracId, string eskiDurum, string yeniDurum)
        {
            const string sorgu = "UPDATE dbo.Araclar SET Durum = @YeniDurum WHERE AracId = @AracId AND Durum = @EskiDurum;";
            using (var komut = new SqlCommand(sorgu, baglanti, islem))
            {
                komut.Parameters.Add("@AracId", SqlDbType.Int).Value = aracId;
                komut.Parameters.Add("@EskiDurum", SqlDbType.NVarChar, 20).Value = eskiDurum;
                komut.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;
                if (komut.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Araç durumu bu işleme uygun değil.");
            }
        }

        private static decimal ToplamUcretiDogrula(decimal toplam)
        {
            if (toplam > EnYuksekToplam)
                throw new InvalidOperationException("Toplam ücret veritabanı sınırını aşıyor. Gün sayısını azaltın.");
            return toplam;
        }

        private static void UcretParametresiEkle(SqlCommand komut, string ad, decimal tutar)
        {
            SqlParameter parametre = komut.Parameters.Add(ad, SqlDbType.Decimal);
            parametre.Precision = 10;
            parametre.Scale = 2;
            parametre.Value = tutar;
        }

        private static DataTable TabloGetir(SqlCommand komut)
        {
            var tablo = new DataTable();
            using (var aktarici = new SqlDataAdapter(komut))
                aktarici.Fill(tablo);
            return tablo;
        }
    }
}
