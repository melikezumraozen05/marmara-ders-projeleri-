namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Bir katılımcının bir etkinlik için aldığı bilet.
    /// Veritabanında Biletler tablosuna karşılık gelir.
    /// </summary>
    public class Bilet
    {
        public int BiletId { get; set; }
        public string BiletNo { get; set; }        // Örn: "TKT-0001"
        public int EtkinlikId { get; set; }
        public int KatilimciId { get; set; }
        public string Kategori { get; set; }       // "Standart", "VIP" veya "Ogrenci"
        public string KoltukNo { get; set; }       // sadece Tiyatro
        public decimal Fiyat { get; set; }
        public DateTime SatisTarihi { get; set; }
        public bool GirisYapildi { get; set; }     // Hafta 4: giriş kontrolü
        public DateTime? GirisZamani { get; set; }
    }
}
