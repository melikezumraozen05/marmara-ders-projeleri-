using System;

namespace TeknikServisTakip.Models
{
    public sealed class Bilgisayar : Cihaz, IBakimYapilabilir
    {
        public override CihazTuru Tur { get { return CihazTuru.Bilgisayar; } }
        public string Ram { get; }
        public string Islemci { get; }

        public Bilgisayar(int id, string marka, string model, string seriNo, string ram, string islemci)
            : base(id, marka, model, seriNo)
        {
            if (string.IsNullOrWhiteSpace(ram))
                throw new ArgumentException("Bilgisayar için RAM bilgisi zorunludur.");
            Ram = ram.Trim();
            Islemci = (islemci ?? "").Trim();
        }

        public override string BilgiGetir()
        {
            string bilgi = base.BilgiGetir() + " • RAM " + Ram;
            return Islemci.Length == 0 ? bilgi : bilgi + " • " + Islemci;
        }

        public string BakimKontroluGetir()
        {
            return "RAM, depolama ve soğutmayı kontrol et.";
        }
    }
}
