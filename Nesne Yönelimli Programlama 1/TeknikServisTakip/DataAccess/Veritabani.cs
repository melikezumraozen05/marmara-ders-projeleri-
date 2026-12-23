using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Globalization;
using System.IO;
using TeknikServisTakip.Models;
#if MONO
using Mono.Data.Sqlite;
using SQLiteConnection = Mono.Data.Sqlite.SqliteConnection;
using SQLiteConnectionStringBuilder = Mono.Data.Sqlite.SqliteConnectionStringBuilder;
#else
using System.Data.SQLite;
#endif

namespace TeknikServisTakip.DataAccess
{
    public sealed class Veritabani
    {
        private const string TarihBicimi = "yyyy-MM-dd";
        private readonly string baglantiMetni;

        public Veritabani(string dosyaYolu)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosyaYolu)));
            baglantiMetni = new SQLiteConnectionStringBuilder { DataSource = dosyaYolu }.ConnectionString;
        }

        public void Baslat()
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbTransaction islem = baglanti.BeginTransaction())
            using (Stream akis = typeof(Veritabani).Assembly.GetManifestResourceStream("TeknikServisTakip.Veritabani.sql"))
            using (var okuyucu = new StreamReader(akis))
            using (DbCommand komut = KomutOlustur(baglanti, okuyucu.ReadToEnd(), islem))
            {
                komut.ExecuteNonQuery();
                islem.Commit();
            }
        }

        public List<Musteri> MusterileriGetir()
        {
            var liste = new List<Musteri>();
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbCommand komut = KomutOlustur(baglanti,
                "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY AdSoyad, Id"))
            using (DbDataReader satir = komut.ExecuteReader())
                while (satir.Read())
                    liste.Add(MusteriyiOku(satir, 0));
            return liste;
        }

        public void MusteriEkle(Musteri musteri)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbCommand komut = KomutOlustur(baglanti, @"
                INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres)
                VALUES (@ad, @telefon, @eposta, @adres)"))
            {
                ParametreEkle(komut, "@ad", musteri.AdSoyad);
                ParametreEkle(komut, "@telefon", musteri.Telefon);
                ParametreEkle(komut, "@eposta", musteri.Eposta);
                ParametreEkle(komut, "@adres", musteri.Adres);
                komut.ExecuteNonQuery();
            }
        }

        public List<Personel> PersonelleriGetir()
        {
            var liste = new List<Personel>();
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbCommand komut = KomutOlustur(baglanti,
                "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY AdSoyad"))
            using (DbDataReader satir = komut.ExecuteReader())
                while (satir.Read())
                    liste.Add(PersoneliOku(satir, 0));
            return liste;
        }

        public List<IsEmri> IsEmirleriniGetir()
        {
            var liste = new List<IsEmri>();
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbCommand komut = KomutOlustur(baglanti, @"
                SELECT e.Id, e.ArizaAciklamasi, e.Durum, e.TeslimTarihi, e.TahminiUcret, e.YapilanIslem,
                       m.Id, m.AdSoyad, m.Telefon, m.Eposta, m.Adres,
                       p.Id, p.AdSoyad, p.Telefon, p.PersonelNo, p.Uzmanlik,
                       c.Id, c.CihazTuru, c.Marka, c.Model, c.SeriNo, c.EkBilgi, c.Islemci
                FROM IsEmirleri e
                JOIN Cihazlar c ON c.Id = e.CihazId
                JOIN Musteriler m ON m.Id = c.MusteriId
                JOIN Personeller p ON p.Id = e.PersonelId
                ORDER BY e.Id DESC"))
            using (DbDataReader satir = komut.ExecuteReader())
            {
                while (satir.Read())
                {
                    liste.Add(new IsEmri(satir.GetInt32(0), MusteriyiOku(satir, 6),
                        CihaziOku(satir, 16), PersoneliOku(satir, 11), satir.GetString(1),
                        (IsEmriDurumu)satir.GetInt32(2),
                        DateTime.ParseExact(satir.GetString(3), TarihBicimi, CultureInfo.InvariantCulture),
                        satir.GetDecimal(4), satir.GetString(5)));
                }
            }
            return liste;
        }

        public void IsEmriEkle(IsEmri emir)
        {
            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbTransaction islem = baglanti.BeginTransaction())
            {
                long cihazId = CihazEkle(baglanti, islem, emir.Musteri.Id, emir.Cihaz);
                using (DbCommand komut = KomutOlustur(baglanti, @"
                    INSERT INTO IsEmirleri
                        (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                    VALUES (@cihaz, @personel, @ariza, @durum, @tarih, @ucret, @islem)", islem))
                {
                    ParametreEkle(komut, "@cihaz", cihazId);
                    ParametreEkle(komut, "@personel", emir.Personel.Id);
                    ParametreEkle(komut, "@ariza", emir.ArizaAciklamasi);
                    ParametreEkle(komut, "@durum", (int)emir.Durum);
                    ParametreEkle(komut, "@tarih", emir.TeslimTarihi.ToString(TarihBicimi, CultureInfo.InvariantCulture));
                    ParametreEkle(komut, "@ucret", emir.TahminiUcret);
                    ParametreEkle(komut, "@islem", emir.YapilanIslem);
                    komut.ExecuteNonQuery();
                }
                islem.Commit();
            }
        }

        public void DurumGuncelle(IsEmri mevcut, IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            var yeni = new IsEmri(mevcut.Id, mevcut.Musteri, mevcut.Cihaz, mevcut.Personel, mevcut.ArizaAciklamasi,
                mevcut.Durum, mevcut.TeslimTarihi, mevcut.TahminiUcret, mevcut.YapilanIslem);
            yeni.DurumDegistir(yeniDurum, yapilanIslem);

            using (SQLiteConnection baglanti = BaglantiAc())
            using (DbCommand komut = KomutOlustur(baglanti, @"
                UPDATE IsEmirleri SET Durum = @durum, YapilanIslem = @islem
                WHERE Id = @id AND Durum = @oncekiDurum AND YapilanIslem = @oncekiIslem"))
            {
                ParametreEkle(komut, "@durum", (int)yeni.Durum);
                ParametreEkle(komut, "@islem", yeni.YapilanIslem);
                ParametreEkle(komut, "@id", mevcut.Id);
                ParametreEkle(komut, "@oncekiDurum", (int)mevcut.Durum);
                ParametreEkle(komut, "@oncekiIslem", mevcut.YapilanIslem);
                if (komut.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("İş emri değişmiş. Listeyi yenileyip tekrar deneyin.");
            }
        }

        private static long CihazEkle(SQLiteConnection baglanti, DbTransaction islem, int musteriId, Cihaz cihaz)
        {
            using (DbCommand kontrol = KomutOlustur(baglanti, "SELECT Id FROM Cihazlar WHERE SeriNo = @seri", islem))
            {
                ParametreEkle(kontrol, "@seri", cihaz.SeriNo);
                if (kontrol.ExecuteScalar() != null)
                    throw new InvalidOperationException("Bu seri numarasıyla kayıtlı bir cihaz zaten var.");
            }

            var bilgisayar = cihaz as Bilgisayar;
            string ekBilgi = bilgisayar != null ? bilgisayar.Ram : ((Telefon)cihaz).IsletimSistemi;
            using (DbCommand komut = KomutOlustur(baglanti, @"
                INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi, Islemci)
                VALUES (@musteri, @tur, @marka, @model, @seri, @ekBilgi, @islemci)", islem))
            {
                ParametreEkle(komut, "@musteri", musteriId);
                ParametreEkle(komut, "@tur", (int)cihaz.Tur);
                ParametreEkle(komut, "@marka", cihaz.Marka);
                ParametreEkle(komut, "@model", cihaz.Model);
                ParametreEkle(komut, "@seri", cihaz.SeriNo);
                ParametreEkle(komut, "@ekBilgi", ekBilgi);
                ParametreEkle(komut, "@islemci", bilgisayar != null ? bilgisayar.Islemci : "");
                komut.ExecuteNonQuery();
            }
            using (DbCommand sonId = KomutOlustur(baglanti, "SELECT last_insert_rowid()", islem))
                return Convert.ToInt64(sonId.ExecuteScalar());
        }

        private SQLiteConnection BaglantiAc()
        {
            var baglanti = new SQLiteConnection(baglantiMetni);
            try
            {
                baglanti.Open();
                using (DbCommand komut = KomutOlustur(baglanti, "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;"))
                    komut.ExecuteNonQuery();
                return baglanti;
            }
            catch
            {
                baglanti.Dispose();
                throw;
            }
        }

        private static DbCommand KomutOlustur(SQLiteConnection baglanti, string sql, DbTransaction islem = null)
        {
            DbCommand komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.Transaction = islem;
            return komut;
        }

        private static void ParametreEkle(DbCommand komut, string ad, object deger)
        {
            DbParameter parametre = komut.CreateParameter();
            parametre.ParameterName = ad;
            parametre.Value = deger;
            komut.Parameters.Add(parametre);
        }

        private static Musteri MusteriyiOku(DbDataReader satir, int ilk)
        {
            return new Musteri(satir.GetInt32(ilk), satir.GetString(ilk + 1), satir.GetString(ilk + 2),
                satir.GetString(ilk + 3), satir.GetString(ilk + 4));
        }

        private static Personel PersoneliOku(DbDataReader satir, int ilk)
        {
            return new Personel(satir.GetInt32(ilk), satir.GetString(ilk + 1), satir.GetString(ilk + 2),
                satir.GetString(ilk + 3), satir.GetString(ilk + 4));
        }

        private static Cihaz CihaziOku(DbDataReader satir, int ilk)
        {
            int id = satir.GetInt32(ilk);
            string marka = satir.GetString(ilk + 2);
            string model = satir.GetString(ilk + 3);
            string seri = satir.GetString(ilk + 4);
            string ekBilgi = satir.GetString(ilk + 5);
            return (CihazTuru)satir.GetInt32(ilk + 1) == CihazTuru.Bilgisayar
                ? (Cihaz)new Bilgisayar(id, marka, model, seri, ekBilgi, satir.GetString(ilk + 6))
                : new Telefon(id, marka, model, seri, ekBilgi);
        }
    }
}
