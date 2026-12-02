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

        // Hafta 2: Katilimci(ad, eposta) ve Katilimci(ad, eposta, telefon, yas) kurucuları eklenecek.
    }
}
