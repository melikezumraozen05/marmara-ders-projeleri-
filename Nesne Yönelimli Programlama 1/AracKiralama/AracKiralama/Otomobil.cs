using System;

namespace AracKiralama
{
    public class Otomobil : Arac
    {
        public readonly int kapiSayisi;
        public readonly string yakitTuru;
        public readonly string vitesTuru;

        public Otomobil(string marka, string model, string renk, int uretimYili, decimal gunlukUcret,
            int kapiSayisi, string yakitTuru, string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.kapiSayisi = kapiSayisi;
            this.yakitTuru = yakitTuru;
            this.vitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            if (gun < 1)
                throw new ArgumentOutOfRangeException(nameof(gun), "Gün sayısı en az 1 olmalıdır.");

            decimal toplam = gunlukUcret * gun;
            if (yakitTuru == "Elektrik")
                toplam *= 0.95m;
            if (gun >= 7)
                toplam *= 0.90m;

            return Math.Round(toplam, 2, MidpointRounding.AwayFromZero);
        }
    }
}
