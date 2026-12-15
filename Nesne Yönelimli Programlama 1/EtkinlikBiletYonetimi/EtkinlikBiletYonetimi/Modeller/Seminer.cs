namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Seminer etkinliği. Öğrencilere indirim uygulanır.
    /// </summary>
    public class Seminer : Etkinlik
    {
        public string Konusmaci { get; set; }

        public override decimal BiletFiyatiHesapla(string kategori)
        {
            return kategori == "Ogrenci"
                ? Math.Round(TemelFiyat / 2, 2, MidpointRounding.AwayFromZero)
                : base.BiletFiyatiHesapla(kategori);
        }
    }
}
