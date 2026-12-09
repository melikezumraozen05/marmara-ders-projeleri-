namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Bilet satın alan kişi. Veritabanında Katilimcilar tablosuna karşılık gelir.
    /// </summary>
    public class Katilimci
    {
        public int KatilimciId { get; set; }
        public string AdSoyad { get; set; }
        public string Eposta { get; set; }
        public string Telefon { get; set; }   // zorunlu değil
        public int? Yas { get; set; }         // zorunlu değil (? = boş olabilir)

        public Katilimci()
        {
        }

        public Katilimci(string ad, string eposta)
        {
            AdSoyad = ad;
            Eposta = eposta;
        }

        public Katilimci(string ad, string eposta, string telefon, int? yas)
            : this(ad, eposta)
        {
            Telefon = telefon;
            Yas = yas;
        }
    }
}
