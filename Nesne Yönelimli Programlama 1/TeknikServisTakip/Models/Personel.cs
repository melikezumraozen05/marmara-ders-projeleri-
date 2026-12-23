namespace TeknikServisTakip.Models
{
    public sealed class Personel : Kisi
    {
        public string PersonelNo { get; }
        public string Uzmanlik { get; }
        public string SecimAdi { get { return AdSoyad + " • " + Uzmanlik; } }

        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }
    }
}
