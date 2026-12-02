namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Etkinliğin yapıldığı yer. Veritabanında Mekanlar tablosuna karşılık gelir.
    /// </summary>
    public class Mekan
    {
        public int MekanId { get; set; }
        public string Ad { get; set; }
        public string Adres { get; set; }
        public string Sehir { get; set; }
        public int Kapasite { get; set; }
    }
}
