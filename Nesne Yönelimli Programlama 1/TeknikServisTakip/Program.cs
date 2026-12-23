using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;
using TeknikServisTakip.Models;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#if DEBUG
            _ = new FinalizerOrnegi();
#endif
            Veritabani veritabani;
            try
            {
                string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TeknikServisTakip");
                veritabani = new Veritabani(Path.Combine(klasor, "teknik_servis.sqlite"));
                veritabani.Baslat();
            }
            catch (Exception hata)
            {
                Debug.WriteLine(hata);
                MessageBox.Show("Veritabanı başlatılamadı. Uygulama veri klasörüne erişimi kontrol edin.\n\n" + hata.Message,
                    "Teknik Servis Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmAna(veritabani));
        }
    }
}
