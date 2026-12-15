using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar
{
    /// <summary>
    /// Uygulamanın açılış ekranı. Diğer formlara buradan geçilecek.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly VeriTabani veriTabani = new();

        public AnaForm()
        {
            InitializeComponent();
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
    }
}
