namespace TeknikServisTakip.Models
{
    public sealed class Musteri : Kisi
    {
        public string Eposta { get; }
        public string Adres { get; }

        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = (eposta ?? "").Trim();
            Adres = (adres ?? "").Trim();
        }
    }
}
