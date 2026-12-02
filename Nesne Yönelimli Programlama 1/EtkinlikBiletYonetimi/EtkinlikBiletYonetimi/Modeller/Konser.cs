namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Konser etkinliği. VIP ve standart bilet satılır.
    /// </summary>
    public class Konser : Etkinlik
    {
        public string Sanatci { get; set; }

        // Hafta 3: BiletFiyatiHesapla() override edilecek (VIP = temel fiyat x 2).
    }
}
