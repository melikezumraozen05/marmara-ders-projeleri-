using System;

namespace TeknikServisTakip.Models
{
    public abstract class Cihaz
    {
        private string marka;
        private string model;
        private string seriNo;

        public int Id { get; }
        public abstract CihazTuru Tur { get; }
        public string Marka
        {
            get { return marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş bırakılamaz.");
                marka = value.Trim();
            }
        }
        public string Model
        {
            get { return model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş bırakılamaz.");
                model = value.Trim();
            }
        }
        public string SeriNo
        {
            get { return seriNo; }
            private set
            {
                string numara = (value ?? "").Trim();
                if (numara.Length < 4 || numara.Length > 40)
                    throw new ArgumentException("Seri numarası 4–40 karakter olmalıdır.");
                seriNo = numara.ToUpperInvariant();
            }
        }

        protected Cihaz(int id, string marka, string model, string seriNo)
        {
            Id = id;
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
        }

        public virtual string BilgiGetir()
        {
            return Marka + " " + Model;
        }
    }
}
