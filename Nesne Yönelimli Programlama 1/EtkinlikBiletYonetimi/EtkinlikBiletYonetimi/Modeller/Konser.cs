namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Konser etkinliği. VIP ve standart bilet satılır.
    /// </summary>
    public class Konser : Etkinlik
    {
        public string Sanatci { get; set; }

        public override decimal BiletFiyatiHesapla(string kategori)
        {
            return kategori == "VIP" ? TemelFiyat * 2 : base.BiletFiyatiHesapla(kategori);
        }
    }
}
