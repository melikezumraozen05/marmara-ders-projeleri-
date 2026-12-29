using System.Data.Common;
using System.IO.Ports;
using System.Text;
using EtkinlikBiletYonetimi.Hizmetler;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class GirisKontrolForm : Form
{
    private readonly GirisHizmeti servis;
    private readonly ComboBox etkinlik = new() { Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox bilet = new() { Width = 220, MaxLength = 20 };
    private readonly Label durum = new() { Width = 560, Height = 45 };
    private readonly Label eslesme = new() { Width = 560, Height = 38 };
    private readonly Button android = new() { Text = "Android bağlantısını başlat", AutoSize = true };
    private readonly Button bluetooth = new() { Text = "COM dinle", AutoSize = true, Enabled = false };
    private readonly ComboBox portlar = new() { Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly System.Windows.Forms.Timer zamanlayici = new() { Interval = 250 };
    private readonly StringBuilder gelen = new();
    private AndroidGirisKoprusu kopru;
    private SerialPort seriPort;
    private bool kapanisBekliyor;
    private bool baglantiDegisiyor;

    public GirisKontrolForm(VeriTabani veri)
    {
        servis = new GirisHizmeti(veri);
        Text = "Giriş Kontrolü";
        ClientSize = new Size(600, 300);
        StartPosition = FormStartPosition.CenterParent;
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), AutoScroll = true };
        var islet = new Button { Text = "Girişi onayla", AutoSize = true };
        var qr = new Button { Text = "QR / barkod görseli aç", AutoSize = true };
        panel.Controls.AddRange([
            new Label { Text = "Etkinlik", AutoSize = true }, etkinlik,
            new Label { Text = "Bilet no", AutoSize = true }, bilet, islet, qr, durum,
            android, portlar, bluetooth, eslesme]);
        foreach (Control c in new Control[] { etkinlik, qr, durum, bluetooth, eslesme })
            panel.SetFlowBreak(c, true);
        Controls.Add(panel);

        etkinlik.DisplayMember = nameof(Etkinlik.Ad);
        Shown += (_, _) =>
        {
            try { etkinlik.DataSource = veri.SatisEtkinlikleriniListele(); }
            catch (DbException hata) { durum.Text = hata.Message; }
        };

        AcceptButton = islet;
        islet.Click += (_, _) => YerelOnay();
        qr.Click += (_, _) => GorselOku();
        android.Click += async (_, _) => await AndroidDegistirAsync();
        bluetooth.Click += (_, _) => ComBaslat();
        zamanlayici.Tick += (_, _) => SeriOku();
        portlar.Items.AddRange(SerialPort.GetPortNames());
        if (portlar.Items.Count > 0)
            portlar.SelectedIndex = 0;

        FormClosing += FormKapanirken;
    }

    private void YerelOnay()
    {
        if (etkinlik.SelectedItem is not Etkinlik secili)
            return;
        try { durum.Text = servis.Onayla(secili.EtkinlikId, bilet.Text, "Gişe"); }
        catch (Exception hata) when (hata is ArgumentException or DbException) { durum.Text = hata.Message; }
    }

    private void GorselOku()
    {
        using var sec = new OpenFileDialog { Filter = "Görseller|*.png;*.jpg;*.jpeg;*.bmp" };
        if (sec.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            using var gorsel = new Bitmap(sec.FileName);
            var okuyucu = new ZXing.Windows.Compatibility.BarcodeReader { AutoRotate = true };
            var kod = okuyucu.Decode(gorsel);
            durum.Text = kod is null ? "Görselde okunabilir kod bulunamadı." : "Kod okundu. Girişi onaylayın.";
            bilet.Text = kod?.Text ?? "";
        }
        catch (Exception hata) when (hata is ArgumentException or IOException)
        {
            durum.Text = "Görsel açılamadı.";
        }
    }

    private async Task AndroidDegistirAsync()
    {
        if (etkinlik.SelectedItem is not Etkinlik secili)
            return;

        baglantiDegisiyor = true;
        android.Enabled = false;
        try
        {
            if (kopru is not null)
            {
                SeriKapat();
                await kopru.DisposeAsync();
                kopru = null;
                etkinlik.Enabled = true;
                bluetooth.Enabled = false;
                android.Text = "Android bağlantısını başlat";
                eslesme.Text = "";
                return;
            }

            kopru = new AndroidGirisKoprusu(servis, secili.EtkinlikId,
                new Progress<string>(mesaj => { if (!IsDisposed) durum.Text = mesaj; }));
            await kopru.BaslatAsync();
            etkinlik.Enabled = false;
            bluetooth.Enabled = portlar.Items.Count > 0;
            android.Text = "Android bağlantısını kapat";
            eslesme.Text = $"Gişe kodu {kopru.EslesmeKodu} · Emülatör adresi http://10.0.2.2:{AndroidGirisKoprusu.Port}/giris";
        }
        catch (Exception hata) when (hata is IOException or InvalidOperationException)
        {
            durum.Text = hata.Message;
            if (kopru is not null)
                await kopru.DisposeAsync();
            kopru = null;
        }
        finally
        {
            baglantiDegisiyor = false;
            android.Enabled = true;
        }
    }

    private void ComBaslat()
    {
        if (portlar.SelectedItem is not string port || kopru is null)
            return;
        SeriKapat();
        try
        {
            seriPort = new SerialPort(port, 9600) { WriteTimeout = 1000 };
            seriPort.Open();
            zamanlayici.Start();
            durum.Text = $"{port} Bluetooth seri girişi dinleniyor.";
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            SeriKapat();
            durum.Text = hata.Message;
        }
    }

    private void SeriOku()
    {
        try
        {
            foreach (char c in seriPort.ReadExisting())
            {
                if (c == '\n')
                {
                    if (gelen.Length is > 0 and <= 96)
                    {
                        durum.Text = kopru.GirisMesajiIsle(gelen.ToString(), "Bluetooth");
                        byte[] cevap = Encoding.UTF8.GetBytes(durum.Text + "\n");
                        seriPort.Write(cevap, 0, cevap.Length);
                    }
                    gelen.Clear();
                }
                else if (gelen.Length < 97)
                    gelen.Append(c);
            }
        }
        catch (Exception hata) when (hata is IOException or InvalidOperationException or TimeoutException)
        {
            SeriKapat();
            durum.Text = hata.Message;
        }
    }

    private void SeriKapat()
    {
        zamanlayici.Stop();
        seriPort?.Dispose();
        seriPort = null;
        gelen.Clear();
    }

    private async void FormKapanirken(object sender, FormClosingEventArgs e)
    {
        if (kapanisBekliyor || baglantiDegisiyor)
        {
            e.Cancel = true;
            return;
        }

        SeriKapat();
        if (kopru is not null)
        {
            e.Cancel = true;
            kapanisBekliyor = true;
            await kopru.DisposeAsync();
            kopru = null;
            kapanisBekliyor = false;
            Close();
            return;
        }
        zamanlayici.Dispose();
        if (etkinlik.SelectedItem is Etkinlik secili)
            servis.OturumKapandi(secili.EtkinlikId);
    }
}
