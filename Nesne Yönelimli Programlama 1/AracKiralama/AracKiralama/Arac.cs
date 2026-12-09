using System.Globalization;

namespace AracKiralama
{
    public class Arac
    {
        public readonly string marka;
        public readonly string model;
        public readonly string renk;
        public readonly int uretimYili;
        public readonly decimal gunlukUcret;

        public Arac(string marka, string model, string renk, int uretimYili, decimal gunlukUcret)
        {
            this.marka = marka;
            this.model = model;
            this.renk = renk;
            this.uretimYili = uretimYili;
            this.gunlukUcret = gunlukUcret;
        }

        public string AracBilgiGetir()
        {
            return marka + " " + model + "\n"
                + renk + " • " + uretimYili + "\n"
                + gunlukUcret.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " TL / gün";
        }
    }
}
