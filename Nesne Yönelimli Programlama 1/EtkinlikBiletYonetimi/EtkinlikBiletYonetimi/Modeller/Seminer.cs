namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Seminer etkinliği. Öğrencilere indirim uygulanır.
    /// </summary>
    public class Seminer : Etkinlik
    {
        public string Konusmaci { get; set; }

        // Hafta 3: BiletFiyatiHesapla() override edilecek (öğrenci %50 indirim).
    }
}
