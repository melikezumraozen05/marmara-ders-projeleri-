namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Tiyatro etkinliği. Biletler koltuk numarasıyla satılır.
    /// </summary>
    public class Tiyatro : Etkinlik
    {
        public string Yonetmen { get; set; }

        // Hafta 3: BiletFiyatiHesapla() ve KapasiteKontrol() override edilecek (koltuk yerleşimi).
    }
}
