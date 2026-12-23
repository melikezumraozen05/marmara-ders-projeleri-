using System;
using System.Drawing;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public sealed class FrmMusteri : ServisFormu
    {
        private readonly Veritabani veritabani;
        private readonly TextBox txtAdSoyad;
        private readonly TextBox txtTelefon;
        private readonly TextBox txtEposta;
        private readonly TextBox txtAdres;
        private readonly DataGridView dgvMusteriler;
        private readonly Label lblKayitSayisi;
        private readonly Label lblSonuc;

        public FrmMusteri(Veritabani veritabani)
        {
            this.veritabani = veritabani;
            Name = "FrmMusteri";
            ClientSize = new Size(1100, 648);
            Baslik("Müşteri Yönetimi", "Yeni müşteri ekleyin ve kayıtlı iletişim bilgilerini görüntüleyin.");

            var form = Yerlestir(this, new Panel { BackColor = Color.White }, 28, 102, 370, 510);
            Etiket(form, "Yeni müşteri", 22, 19, 320, 30, 14F, FontStyle.Bold);
            Etiket(form, "Ad soyad *", 22, 69, 300, 23);
            txtAdSoyad = Yerlestir(form, MetinKutusu("txtAdSoyad", 100), 22, 94, 326, 28);
            Etiket(form, "Telefon *", 22, 144, 300, 23);
            txtTelefon = Yerlestir(form, MetinKutusu("txtTelefon", 32), 22, 169, 326, 28);
            Etiket(form, "E-posta", 22, 219, 300, 23);
            txtEposta = Yerlestir(form, MetinKutusu("txtEposta", 120), 22, 244, 326, 28);
            Etiket(form, "Adres", 22, 294, 300, 23);
            txtAdres = Yerlestir(form, MetinKutusu("txtAdres", 300, true), 22, 319, 326, 59);
            Button btnKaydet = Yerlestir(form, Dugme("btnKaydet", "Müşteriyi Kaydet"), 22, 404, 173, 37);
            btnKaydet.Click += (sender, e) => IslemYap(MusteriKaydet);
            AcceptButton = btnKaydet;
            lblSonuc = Etiket(form, "", 22, 457, 326, 35);
            lblSonuc.ForeColor = Color.FromArgb(14, 115, 73);

            Etiket(this, "Kayıtlı müşteriler", 421, 102, 400, 30, 14F, FontStyle.Bold);
            lblKayitSayisi = Etiket(this, "", 422, 138, 500, 26);
            lblKayitSayisi.ForeColor = Ikincil;
            dgvMusteriler = Yerlestir(this, Tablo("dgvMusteriler"), 422, 177, 650, 435);
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            SutunEkle(dgvMusteriler, nameof(Musteri.Id), "No", 34);
            SutunEkle(dgvMusteriler, nameof(Musteri.AdSoyad), "Ad Soyad", 115);
            SutunEkle(dgvMusteriler, nameof(Musteri.Telefon), "Telefon", 100);
            SutunEkle(dgvMusteriler, nameof(Musteri.Eposta), "E-posta", 130);
            SutunEkle(dgvMusteriler, nameof(Musteri.Adres), "Adres", 120);
        }

        public void ListeyiYenile()
        {
            IslemYap(MusterileriYukle);
        }

        private void MusterileriYukle()
        {
            var musteriler = veritabani.MusterileriGetir();
            dgvMusteriler.DataSource = musteriler;
            dgvMusteriler.ClearSelection();
            lblKayitSayisi.Text = musteriler.Count + " müşteri";
        }

        private void MusteriKaydet()
        {
            var musteri = new Musteri(0, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
            veritabani.MusteriEkle(musteri);
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            lblSonuc.Text = "Müşteri kaydedildi.";
            txtAdSoyad.Focus();
            MusterileriYukle();
        }
    }
}
