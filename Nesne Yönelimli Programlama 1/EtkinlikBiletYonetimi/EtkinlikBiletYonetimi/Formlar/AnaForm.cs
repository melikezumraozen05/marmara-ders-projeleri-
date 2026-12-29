using System.Data.Common;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar
{
    /// <summary>
    /// Uygulamanın açılış ekranı. Diğer formlara buradan geçilecek.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly VeriTabani veriTabani;

        public AnaForm() : this(new VeriTabani())
        {
        }

        public AnaForm(VeriTabani veri)
        {
            veriTabani = veri;
            InitializeComponent();
            btnGirisKontrol.Click += (_, _) => FormAc(new GirisKontrolForm(veriTabani));
            btnRapor.Click += (_, _) => FormAc(new RaporForm(veriTabani));
            btnKatilimci.Click += (_, _) => FormAc(new KatilimciForm(veriTabani));
            btnCikti.Click += (_, _) => FormAc(new BiletCiktiForm(veriTabani));
            btnYedek.Click += (_, _) => YedekAl();
            btnEtkinlikler.Click += (_, _) =>
            {
                using var form = new EtkinlikForm(veriTabani);
                form.ShowDialog(this);
            };
            btnBiletSatis.Click += (_, _) =>
            {
                using var form = new BiletSatisForm(veriTabani);
                form.ShowDialog(this);
            };
            btnMekanlar.Click += (_, _) =>
            {
                using var form = new MekanForm(veriTabani);
                form.ShowDialog(this);
            };
        }

        private void YedekAl()
        {
            using var dosya = new SaveFileDialog
            {
                Filter = veriTabani.SqliteKullaniliyor ? "SQLite yedeği|*.db" : "SQL Server yedeği|*.bak",
                FileName = $"EtkinlikYedek-{DateTime.Today:yyyy-MM-dd}"
            };
            if (dosya.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                veriTabani.YedekAl(dosya.FileName);
                MessageBox.Show(this, "Veritabanı yedeği kaydedildi.");
            }
            catch (Exception hata) when (hata is DbException or ArgumentException or IOException)
            {
                MessageBox.Show(this, $"Yedek alınamadı. {hata.Message}");
            }
        }

        private void FormAc(Form form)
        {
            using (form)
                form.ShowDialog(this);
        }
    }
}
