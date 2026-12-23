using System;

namespace TeknikServisTakip.Models
{
    public sealed class IsEmri
    {
        private string arizaAciklamasi;
        private decimal tahminiUcret;

        public int Id { get; }
        public Musteri Musteri { get; }
        public Cihaz Cihaz { get; }
        public Personel Personel { get; }
        public DateTime TeslimTarihi { get; }
        public IsEmriDurumu Durum { get; private set; }
        public string YapilanIslem { get; private set; }

        public string ArizaAciklamasi
        {
            get { return arizaAciklamasi; }
            set
            {
                string aciklama = (value ?? "").Trim();
                if (aciklama.Length < 10)
                    throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
                arizaAciklamasi = aciklama;
            }
        }

        public decimal TahminiUcret
        {
            get { return tahminiUcret; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Tahmini ücret 0'dan küçük olamaz.");
                if (value > 99999999.99m || decimal.Round(value, 2) != value)
                    throw new ArgumentException("Tahmini ücreti en çok iki ondalık basamakla girin.");
                tahminiUcret = value;
            }
        }

        public IsEmri(int id, Musteri musteri, Cihaz cihaz, Personel personel, string arizaAciklamasi,
                     IsEmriDurumu durum, DateTime teslimTarihi, decimal tahminiUcret, string yapilanIslem)
        {
            Id = id;
            Musteri = musteri ?? throw new ArgumentException("Bir müşteri seçin.");
            Cihaz = cihaz ?? throw new ArgumentException("Bir cihaz seçin.");
            Personel = personel ?? throw new ArgumentException("Bir personel seçin.");
            if (Musteri.Id <= 0 || Personel.Id <= 0)
                throw new ArgumentException("Kayıtlı bir müşteri ve personel seçin.");
            ArizaAciklamasi = arizaAciklamasi;
            TahminiUcret = tahminiUcret;
            TeslimTarihi = teslimTarihi.Date;
            DurumDegistir(durum, yapilanIslem);
        }

        public void DurumDegistir(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            if (!Enum.IsDefined(typeof(IsEmriDurumu), yeniDurum))
                throw new ArgumentException("Geçerli bir durum seçin.");
            if (Durum == IsEmriDurumu.Tamamlandi && yeniDurum == IsEmriDurumu.Bekliyor)
                throw new InvalidOperationException("Tamamlanan iş emri tekrar Bekliyor durumuna alınamaz.");
            string islem = (yapilanIslem ?? "").Trim();
            if (yeniDurum == IsEmriDurumu.Tamamlandi && islem.Length == 0)
                throw new ArgumentException("İş emrini tamamlamadan önce yapılan işlemi yazın.");
            Durum = yeniDurum;
            YapilanIslem = islem;
        }
    }
}
