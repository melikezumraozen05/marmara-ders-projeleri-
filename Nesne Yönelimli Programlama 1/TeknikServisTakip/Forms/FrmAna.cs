using System.Drawing;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;

namespace TeknikServisTakip.Forms
{
    public sealed class FrmAna : ServisFormu
    {
        private readonly Panel icerik;
        private readonly FrmMusteri musteri;
        private readonly FrmIsEmri isEmri;
        private readonly FrmTakip takip;
        private readonly Button btnMusteriler;
        private readonly Button btnYeniIsEmri;
        private readonly Button btnTakip;
        private Form etkinEkran;

        public FrmAna(Veritabani veritabani)
        {
            Text = "Teknik Servis Takip";
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 720);
            MinimumSize = new Size(1090, 720);

            var ust = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.FromArgb(20, 38, 67) };
            Etiket(ust, "Teknik Servis Takip", 27, 20, 285, 34, 17F, FontStyle.Bold).ForeColor = Color.White;
            btnMusteriler = Yerlestir(ust, Dugme("btnMusteriler", "Müşteriler"), 327, 17, 165, 38);
            btnYeniIsEmri = Yerlestir(ust, Dugme("btnYeniIsEmri", "Yeni İş Emri"), 504, 17, 165, 38);
            btnTakip = Yerlestir(ust, Dugme("btnTakip", "İş Emri Takip"), 681, 17, 165, 38);

            icerik = new Panel { Dock = DockStyle.Fill };
            Controls.Add(icerik);
            Controls.Add(ust);

            musteri = new FrmMusteri(veritabani);
            isEmri = new FrmIsEmri(veritabani);
            takip = new FrmTakip(veritabani);
            foreach (Form ekran in new Form[] { musteri, isEmri, takip })
            {
                ekran.TopLevel = false;
                ekran.FormBorderStyle = FormBorderStyle.None;
                ekran.Dock = DockStyle.Fill;
                icerik.Controls.Add(ekran);
            }

            btnMusteriler.Click += (sender, e) => { EkranAc(musteri, btnMusteriler); musteri.ListeyiYenile(); };
            btnYeniIsEmri.Click += (sender, e) => { EkranAc(isEmri, btnYeniIsEmri); isEmri.SecimleriYukle(); };
            btnTakip.Click += (sender, e) => { EkranAc(takip, btnTakip); takip.ListeyiYenile(); };
            Shown += (sender, e) => btnMusteriler.PerformClick();
        }

        private void EkranAc(Form ekran, Button etkinDugme)
        {
            if (etkinEkran != ekran)
            {
                if (etkinEkran != null)
                    etkinEkran.Hide();
                etkinEkran = ekran;
                ekran.Show();
                ekran.BringToFront();
            }

            foreach (Button dugme in new[] { btnMusteriler, btnYeniIsEmri, btnTakip })
            {
                bool etkin = dugme == etkinDugme;
                dugme.BackColor = etkin ? Color.White : Color.FromArgb(36, 58, 90);
                dugme.ForeColor = etkin ? Yazi : Color.White;
                dugme.FlatAppearance.BorderColor = etkin ? Color.White : Color.FromArgb(82, 107, 145);
            }
        }
    }
}
