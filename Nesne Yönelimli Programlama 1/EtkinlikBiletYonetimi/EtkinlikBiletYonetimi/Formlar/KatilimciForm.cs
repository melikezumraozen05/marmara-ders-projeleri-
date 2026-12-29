using System.Data.Common;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class KatilimciForm : Form
{
    public KatilimciForm(VeriTabani veri)
    {
        Text = "Katılımcı ekle";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(415, 220);
        var ad = new TextBox { PlaceholderText = "Ad soyad", Width = 370, MaxLength = 100 };
        var posta = new TextBox { PlaceholderText = "E-posta", Width = 370, MaxLength = 150 };
        var telefon = new TextBox { PlaceholderText = "Telefon (isteğe bağlı)", Width = 370, MaxLength = 20 };
        var yas = new TextBox { PlaceholderText = "Yaş (isteğe bağlı)", Width = 370, MaxLength = 3 };
        var kaydet = new Button { Text = "Katılımcı ekle", AutoSize = true };
        var bilgi = new Label { Width = 365, Height = 40 };
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        panel.Controls.AddRange([ad, posta, telefon, yas, kaydet, bilgi]);
        Controls.Add(panel);
        AcceptButton = kaydet;
        kaydet.Click += (_, _) =>
        {
            if (yas.Text.Length > 0 && !int.TryParse(yas.Text, out _))
            {
                bilgi.Text = "Yaş sayı olarak girilmelidir.";
                return;
            }

            try
            {
                var katilimci = telefon.Text.Length == 0 && yas.Text.Length == 0
                    ? new Katilimci(ad.Text, posta.Text)
                    : new Katilimci(ad.Text, posta.Text, telefon.Text, int.TryParse(yas.Text, out int deger) ? deger : null);
                veri.KatilimciEkle(katilimci);
                bilgi.Text = "Katılımcı eklendi.";
                foreach (var kutu in new[] { ad, posta, telefon, yas })
                    kutu.Clear();
            }
            catch (Exception hata) when (hata is ArgumentException or DbException)
            {
                bilgi.Text = hata is DbException ? "Katılımcı kaydedilemedi. E-posta daha önce kullanılmış olabilir." : hata.Message;
            }
        };
    }
}
