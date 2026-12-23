using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public sealed class FrmIsEmri : ServisFormu
    {
        private readonly Veritabani veritabani;
        private readonly ComboBox cmbMusteri;
        private readonly ComboBox cmbPersonel;
        private readonly ComboBox cmbCihazTuru;
        private readonly ComboBox cmbDurum;
        private readonly TextBox txtMarka;
        private readonly TextBox txtModel;
        private readonly TextBox txtSeriNo;
        private readonly TextBox txtEkBilgi;
        private readonly TextBox txtIslemci;
        private readonly TextBox txtAriza;
        private readonly TextBox txtUcret;
        private readonly TextBox txtYapilanIslem;
        private readonly DateTimePicker dtpTeslimTarihi;
        private readonly Label lblEkBilgi;
        private readonly Label lblIslemci;
        private readonly Label lblSonuc;

        public FrmIsEmri(Veritabani veritabani)
        {
            this.veritabani = veritabani;
            Name = "FrmIsEmri";
            ClientSize = new Size(1100, 648);
            Baslik("Yeni İş Emri", "Cihazı teslim alın, arızayı kaydedin ve sorumlu personeli seçin.");

            var sol = Yerlestir(this, new Panel { BackColor = Color.White }, 28, 102, 500, 488);
            Etiket(sol, "Müşteri ve cihaz", 22, 18, 420, 31, 14F, FontStyle.Bold);
            Etiket(sol, "Müşteri *", 22, 63, 210, 24);
            cmbMusteri = Yerlestir(sol, SecimKutusu("cmbMusteri"), 22, 89, 456, 28);
            cmbMusteri.DisplayMember = nameof(Musteri.AdSoyad);
            cmbMusteri.ValueMember = nameof(Musteri.Id);

            Etiket(sol, "Cihaz türü *", 22, 131, 210, 24);
            cmbCihazTuru = Yerlestir(sol, SecimKutusu("cmbCihazTuru"), 22, 157, 456, 28);
            cmbCihazTuru.DataSource = Enum.GetValues(typeof(CihazTuru));
            Etiket(sol, "Marka *", 22, 199, 210, 24);
            Etiket(sol, "Model *", 255, 199, 210, 24);
            txtMarka = Yerlestir(sol, MetinKutusu("txtMarka", 60), 22, 225, 223, 28);
            txtModel = Yerlestir(sol, MetinKutusu("txtModel", 60), 255, 225, 223, 28);
            Etiket(sol, "Seri numarası *", 22, 267, 210, 24);
            txtSeriNo = Yerlestir(sol, MetinKutusu("txtSeriNo", 40), 22, 293, 456, 28);
            lblEkBilgi = Etiket(sol, "", 22, 335, 225, 24);
            lblIslemci = Etiket(sol, "İşlemci", 255, 335, 210, 24);
            txtEkBilgi = Yerlestir(sol, MetinKutusu("txtEkBilgi", 80), 22, 361, 223, 28);
            txtIslemci = Yerlestir(sol, MetinKutusu("txtIslemci", 80), 255, 361, 223, 28);
            Etiket(sol, "* Zorunlu alan", 22, 438, 300, 26).ForeColor = Ikincil;

            var sag = Yerlestir(this, new Panel { BackColor = Color.White }, 550, 102, 522, 488);
            sag.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Etiket(sag, "Servis bilgileri", 22, 18, 420, 31, 14F, FontStyle.Bold);
            Etiket(sag, "Sorumlu personel *", 22, 63, 228, 24);
            cmbPersonel = Yerlestir(sag, SecimKutusu("cmbPersonel"), 22, 89, 290, 28);
            cmbPersonel.DisplayMember = nameof(Personel.SecimAdi);
            cmbPersonel.ValueMember = nameof(Personel.Id);

            Etiket(sag, "Teslim tarihi *", 327, 63, 125, 24);
            dtpTeslimTarihi = Yerlestir(sag, new DateTimePicker
            {
                Name = "dtpTeslimTarihi", Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy"
            }, 327, 89, 128, 28);
            Etiket(sag, "Durum *", 22, 131, 260, 24);
            cmbDurum = Yerlestir(sag, SecimKutusu("cmbDurum"), 22, 157, 290, 28);
            DurumlariDoldur(cmbDurum);
            Etiket(sag, "Tahmini ücret (TL) *", 327, 131, 145, 24);
            txtUcret = Yerlestir(sag, MetinKutusu("txtUcret", 18), 327, 157, 128, 28);
            Etiket(sag, "Arıza açıklaması *", 22, 199, 405, 24);
            txtAriza = Yerlestir(sag, MetinKutusu("txtAriza", 1000, true), 22, 225, 433, 59);
            Etiket(sag, "Yapılan işlem (Tamamlandı durumunda zorunlu)", 22, 300, 440, 24);
            txtYapilanIslem = Yerlestir(sag, MetinKutusu("txtYapilanIslem", 1000, true), 22, 326, 433, 59);

            Button btnKaydet = Yerlestir(sag, Dugme("btnKaydet", "İş Emrini Kaydet"), 22, 405, 182, 37);
            btnKaydet.Click += (sender, e) => IslemYap(IsEmriKaydet);
            lblSonuc = Etiket(sag, "", 22, 450, 430, 31);
            cmbCihazTuru.SelectedIndexChanged += (sender, e) => CihazAlanlariniAyarla();
            AlanlariTemizle();
        }

        public void SecimleriYukle()
        {
            IslemYap(() =>
            {
                var oncekiMusteri = cmbMusteri.SelectedItem as Musteri;
                var oncekiPersonel = cmbPersonel.SelectedItem as Personel;
                cmbMusteri.DataSource = veritabani.MusterileriGetir();
                cmbPersonel.DataSource = veritabani.PersonelleriGetir();
                cmbMusteri.SelectedIndex = -1;
                cmbPersonel.SelectedIndex = -1;
                if (oncekiMusteri != null)
                    cmbMusteri.SelectedValue = oncekiMusteri.Id;
                if (oncekiPersonel != null)
                    cmbPersonel.SelectedValue = oncekiPersonel.Id;
                if (cmbMusteri.Items.Count == 0)
                {
                    lblSonuc.ForeColor = Ikincil;
                    lblSonuc.Text = "İş emri açmak için Müşteriler ekranından kayıt ekleyin.";
                }
                else if (lblSonuc.ForeColor == Ikincil)
                    lblSonuc.Text = "";
            });
        }

        private void IsEmriKaydet()
        {
            var musteri = cmbMusteri.SelectedItem as Musteri;
            var personel = cmbPersonel.SelectedItem as Personel;
            if (musteri == null || personel == null)
                throw new ArgumentException("Bir müşteri ve bir personel seçin.");
            if (!(cmbCihazTuru.SelectedItem is CihazTuru))
                throw new ArgumentException("Bir cihaz türü seçin.");

            const NumberStyles bicim = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            string ucretMetni = txtUcret.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(ucretMetni, bicim, CultureInfo.InvariantCulture, out decimal ucret))
                throw new ArgumentException("Tahmini ücret için 850 veya 850,50 gibi bir tutar girin.");

            Cihaz cihaz = (CihazTuru)cmbCihazTuru.SelectedItem == CihazTuru.Bilgisayar
                ? (Cihaz)new Bilgisayar(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtEkBilgi.Text, txtIslemci.Text)
                : new Telefon(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtEkBilgi.Text);
            var secenek = (DurumSecenegi)cmbDurum.SelectedItem;
            var emir = new IsEmri(0, musteri, cihaz, personel, txtAriza.Text, secenek.Durum.Value,
                dtpTeslimTarihi.Value, ucret, txtYapilanIslem.Text);

            veritabani.IsEmriEkle(emir);
            AlanlariTemizle();
            lblSonuc.ForeColor = Color.FromArgb(14, 115, 73);
            lblSonuc.Text = "İş emri kaydedildi. İş Emri Takip ekranından görüntüleyin.";
        }

        private void AlanlariTemizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            cmbCihazTuru.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            dtpTeslimTarihi.Value = DateTime.Today;
            foreach (TextBox alan in new[] { txtMarka, txtModel, txtSeriNo, txtEkBilgi, txtIslemci, txtAriza, txtUcret, txtYapilanIslem })
                alan.Clear();
            CihazAlanlariniAyarla();
        }

        private void CihazAlanlariniAyarla()
        {
            bool bilgisayar = Equals(cmbCihazTuru.SelectedItem, CihazTuru.Bilgisayar);
            lblEkBilgi.Text = bilgisayar ? "RAM *" : "İşletim sistemi *";
            txtEkBilgi.Clear();
            txtEkBilgi.Width = bilgisayar ? 223 : 456;
            lblIslemci.Visible = bilgisayar;
            txtIslemci.Visible = bilgisayar;
            txtIslemci.Clear();
        }
    }
}
