using System;

namespace TeknikServisTakip.Models
{
    public sealed class Telefon : Cihaz, IBakimYapilabilir
    {
        public override CihazTuru Tur { get { return CihazTuru.Telefon; } }
        public string IsletimSistemi { get; }

        public Telefon(int id, string marka, string model, string seriNo, string isletimSistemi)
            : base(id, marka, model, seriNo)
        {
            if (string.IsNullOrWhiteSpace(isletimSistemi))
                throw new ArgumentException("Telefon için işletim sistemi zorunludur.");
            IsletimSistemi = isletimSistemi.Trim();
        }

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + " • " + IsletimSistemi;
        }

        public string BakimKontroluGetir()
        {
            return "Pil, şarj girişi ve işletim sistemini kontrol et.";
        }
    }
}
