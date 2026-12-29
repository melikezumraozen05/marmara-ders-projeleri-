using System.Data;
using System.Data.Common;
using System.Diagnostics;
using EtkinlikBiletYonetimi.Hizmetler;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class BiletCiktiForm : Form
{
    public BiletCiktiForm(VeriTabani veri, string ilkBilet = "")
    {
        Text = "Bilet çıktısı";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(510, 142);
        var kod = new TextBox { Width = 195, MaxLength = 20, Text = ilkBilet, PlaceholderText = "Bilet numarası" };
        var pdf = new Button { Text = "PDF kaydet ve aç", AutoSize = true };
        var png = new Button { Text = "QR görselini kaydet", AutoSize = true };
        var bilgi = new Label { AutoSize = true, MaximumSize = new Size(480, 0) };
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), AutoScroll = true };
        panel.Controls.AddRange([kod, pdf, png, bilgi]);
        panel.SetFlowBreak(png, true);
        Controls.Add(panel);
        AcceptButton = pdf;

        pdf.Click += (_, _) => Kaydet(true);
        png.Click += (_, _) => Kaydet(false);

        void Kaydet(bool pdfMi)
        {
            try
            {
                string no = BiletKodu.Oku(kod.Text);
                using DataTable bilet = veri.BiletDetayi(no);
                if (bilet.Rows.Count == 0)
                {
                    bilgi.Text = "Bilet bulunamadı.";
                    return;
                }

                using var dosya = new SaveFileDialog
                {
                    Filter = pdfMi ? "PDF|*.pdf" : "PNG|*.png",
                    FileName = no + (pdfMi ? ".pdf" : ".png")
                };
                if (dosya.ShowDialog(this) != DialogResult.OK)
                    return;
                if (pdfMi)
                {
                    DisariAktar.BiletPdf(bilet.Rows[0], dosya.FileName);
                    bilgi.Text = $"PDF kaydedildi. {dosya.FileName}";
                    try { Process.Start(new ProcessStartInfo(dosya.FileName) { UseShellExecute = true }); }
                    catch (System.ComponentModel.Win32Exception) { bilgi.Text += " PDF'yi dosya gezgininden açın."; }
                }
                else
                {
                    File.WriteAllBytes(dosya.FileName, BiletKodu.QrOlustur(no));
                    bilgi.Text = $"QR kaydedildi. {dosya.FileName}";
                }
            }
            catch (Exception hata) when (hata is ArgumentException or DbException or IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                bilgi.Text = hata.Message;
            }
        }
    }
}
