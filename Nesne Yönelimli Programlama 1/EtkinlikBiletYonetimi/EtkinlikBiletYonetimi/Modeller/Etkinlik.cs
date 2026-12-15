namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Tüm etkinliklerin (Konser, Tiyatro, Seminer) taban sınıfı.
    /// Veritabanında Etkinlikler tablosuna karşılık gelir.
    /// </summary>
    public class Etkinlik
    {
        public int EtkinlikId { get; set; }
        public string Ad { get; set; }
        public string Tur { get; set; }          // "Konser", "Tiyatro" veya "Seminer"
        public DateTime Tarih { get; set; }
        public int MekanId { get; set; }
        public int Kapasite { get; set; }
        public decimal TemelFiyat { get; set; }
        public string Aciklama { get; set; }

        public virtual decimal BiletFiyatiHesapla(string kategori)
        {
            if (kategori != "Standart")
                throw new ArgumentException("Bu etkinlikte yalnızca standart bilet satılır.");

            return TemelFiyat;
        }

        public virtual bool KapasiteKontrol(int satilanBilet, string koltukNo = null)
        {
            return satilanBilet < Kapasite;
        }
    }
}
