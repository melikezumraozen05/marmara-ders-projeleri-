using EtkinlikBiletYonetimi.Hizmetler;

namespace EtkinlikBiletYonetimi.Formlar;

internal sealed class TelefonEslesmeForm : Form
{
    public TelefonEslesmeForm(HesapHizmeti hesap, string kurtarma = null)
    {
        string kod = hesap.EslesmeOlustur();
        Text = "Android telefonu eşleştir";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(475, kurtarma is null ? 206 : 281);
        BackColor = GiseTema.Zemin;
        var govde = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Padding = new Padding(22), AutoScroll = true
        };
        var yonerge = GiseTema.Etiket("Etkinlik Gişe → Hesap kodu ekranından bu kodu gir.", 10);
        yonerge.MaximumSize = new Size(400, 0);
        var eslesme = new TextBox { Text = kod, Font = new Font("Consolas", 22, FontStyle.Bold), ReadOnly = true, Width = 230 };
        var durum = GiseTema.Etiket("Telefon bekleniyor. Eşleştirme kodu 3 dakika geçerli.", 9, renk: GiseTema.Ikincil);
        govde.Controls.AddRange([yonerge, eslesme, durum]);
        if (kurtarma is not null)
        {
            var bilgi = GiseTema.Etiket("Telefonu değiştirmen gerekirse bu kurtarma kodunu kullan. Şimdi güvenli bir yere kaydet.", 9, true);
            bilgi.MaximumSize = new Size(400, 0);
            bilgi.Margin = new Padding(3, 12, 3, 4);
            govde.Controls.Add(bilgi);
            govde.Controls.Add(new TextBox { Text = kurtarma, Width = 285, ReadOnly = true });
        }
        var kapat = new Button { Text = "Pencereyi kapat", AutoSize = true };
        GiseTema.Dugme(kapat);
        kapat.Click += (_, _) => Close();
        govde.Controls.Add(kapat);
        Controls.Add(govde);
        var zamanlayici = new System.Windows.Forms.Timer { Interval = 350 };
        zamanlayici.Tick += (_, _) =>
        {
            if (!hesap.EslesmeTamamlandi(kod))
                return;
            zamanlayici.Stop();
            durum.Text = "Telefon eşleşti.";
            kapat.Text = "Girişe devam et";
            if (kurtarma is null)
                DialogResult = DialogResult.OK;
        };
        FormClosed += (_, _) =>
        {
            zamanlayici.Dispose();
            hesap.EslesmeyiIptalEt(kod);
        };
        zamanlayici.Start();
    }
}
