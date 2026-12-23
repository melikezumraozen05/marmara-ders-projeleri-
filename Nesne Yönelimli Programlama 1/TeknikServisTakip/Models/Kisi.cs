using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace TeknikServisTakip.Models
{
    public class Kisi
    {
        private string adSoyad;
        private string telefon;

        public int Id { get; }
        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                string ad = (value ?? "").Trim();
                if (ad.Length < 3 || !Regex.IsMatch(ad, @"\p{L}"))
                    throw new ArgumentException("Ad soyad en az 3 karakter olmalı ve harf içermelidir.");
                adSoyad = ad;
            }
        }
        public string Telefon
        {
            get { return telefon; }
            set
            {
                string numara = (value ?? "").Trim();
                string rakamlar = Regex.Replace(numara, "[^0-9]", "");
                if (!Regex.IsMatch(numara, @"^\+?[0-9 ()-]+$") ||
                    rakamlar.Length < 10 || rakamlar.Length > 15 ||
                    rakamlar.Trim(rakamlar[0]).Length == 0)
                    throw new ArgumentException("Telefon numarasını 10–15 rakamla girin.");
                telefon = numara;
            }
        }

        public Kisi() : this(0, "İsimsiz Kişi", "05550000000") { }

        public Kisi(int id, string adSoyad, string telefon)
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
            Debug.WriteLine("Kisi nesnesi oluşturuldu. Id = " + Id);
        }
    }
}
