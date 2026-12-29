using System.IO;
using EtkinlikBiletYonetimi.Hizmetler;

namespace EtkinlikBiletYonetimi.Formlar;

internal sealed class HesapGirisForm : Form
{
    private readonly HesapHizmeti hesap;
    private readonly TextBox ad = new() { MaxLength = 32 };
    private readonly TextBox sifre = new() { UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly TextBox tekrar = new() { UseSystemPasswordChar = true, MaxLength = 128 };
    private readonly TextBox kod = new() { MaxLength = 6 };
    private readonly Label baslik = GiseTema.Etiket("", 22, true);
    private readonly Label aciklama = GiseTema.Etiket("", 10, renk: GiseTema.Ikincil);
    private readonly Label durum = GiseTema.Etiket("", 10, renk: GiseTema.Vurgu);
    private readonly Button ileri = new() { Height = 42, Dock = DockStyle.Top };
    private readonly Button degistir = new() { Text = "Telefonu değiştir", AutoSize = true };
    private readonly Button geri = new() { Text = "Şifre ekranına dön", AutoSize = true };
    private readonly TableLayoutPanel girisAlanlari = new() { ColumnCount = 1, Dock = DockStyle.Top, AutoSize = true };
    private bool kodBekleniyor;

    public HesapGirisForm(HesapHizmeti hesap)
    {
        this.hesap = hesap;
        Text = "Etkinlik Bilet Yönetimi · Gişe girişi";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(740, 550);
        ClientSize = new Size(850, 555);
        Font = new Font("Segoe UI", 11);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = GiseTema.Zemin;

        var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        var marka = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Dock = DockStyle.Fill,
            BackColor = GiseTema.Gece, Padding = new Padding(26, 54, 24, 20), Margin = Padding.Empty
        };
        var markaBaslik = GiseTema.Etiket("Etkinlik ve\nBilet Yönetimi", 26, true, Color.White);
        marka.Controls.Add(markaBaslik);
        var markaIcerik = GiseTema.Etiket("Satış, giriş kontrolü ve raporlar", 11, renk: Color.FromArgb(230, 216, 231));
        markaIcerik.MaximumSize = new Size(218, 0);
        markaIcerik.Margin = new Padding(4, 16, 0, 0);
        marka.Controls.Add(markaIcerik);
        sayfa.Controls.Add(marka, 0, 0);

        var ana = new TableLayoutPanel
        {
            ColumnCount = 1, RowCount = 6, Dock = DockStyle.Fill,
            Padding = new Padding(44, 40, 44, 18), Margin = Padding.Empty, AutoScroll = true
        };
        ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 6; i++)
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        aciklama.MaximumSize = durum.MaximumSize = new Size(405, 0);
        aciklama.Margin = new Padding(3, 8, 3, 10);
        durum.Margin = new Padding(3, 12, 3, 0);
        girisAlanlari.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ana.Controls.Add(baslik, 0, 0);
        ana.Controls.Add(aciklama, 0, 1);
        ana.Controls.Add(girisAlanlari, 0, 2);
        ana.Controls.Add(ileri, 0, 3);
        var yardim = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
        yardim.Controls.AddRange([degistir, geri]);
        ana.Controls.Add(yardim, 0, 4);
        ana.Controls.Add(durum, 0, 5);
        sayfa.Controls.Add(ana, 1, 0);
        Controls.Add(sayfa);

        GiseTema.Dugme(ileri, true);
        GiseTema.Dugme(degistir);
        GiseTema.Dugme(geri);
        ileri.Click += async (_, _) => await IlerleAsync();
        degistir.Click += async (_, _) => await TelefonDegistirAsync();
        geri.Click += (_, _) => ParolaEkrani();
        AcceptButton = ileri;
        ad.Text = hesap.KullaniciAdi;
        ParolaEkrani();
        FormClosing += (_, e) => { if (!ileri.Enabled) e.Cancel = true; };
        FormClosed += (_, _) => hesap.KoduIptalEt();
        Disposed += (_, _) =>
        {
            foreach (var alan in new[] { ad, sifre, tekrar, kod })
                if (!alan.IsDisposed)
                    alan.Dispose();
        };
    }

    private void AlanlariTemizle()
    {
        foreach (var kontrol in girisAlanlari.Controls.Cast<Control>().ToArray())
        {
            girisAlanlari.Controls.Remove(kontrol);
            if (kontrol is Label)
                kontrol.Dispose();
        }
        girisAlanlari.RowStyles.Clear();
        girisAlanlari.RowCount = 0;
    }

    private void AlanEkle(string metin, TextBox alan)
    {
        var etiket = GiseTema.Etiket(metin, 10, true);
        etiket.Margin = new Padding(3, 8, 3, 1);
        alan.Dock = DockStyle.Top;
        alan.Margin = new Padding(3, 3, 3, 8);
        girisAlanlari.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        girisAlanlari.Controls.Add(etiket, 0, girisAlanlari.RowCount++);
        girisAlanlari.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        girisAlanlari.Controls.Add(alan, 0, girisAlanlari.RowCount++);
    }

    private void ParolaEkrani()
    {
        hesap.KoduIptalEt();
        kodBekleniyor = false;
        kod.Clear();
        sifre.Clear();
        tekrar.Clear();
        AlanlariTemizle();
        bool ilk = !hesap.HesapVar;
        baslik.Text = ilk ? "Gişe hesabını oluştur" : "Gişeye giriş";
        aciklama.Text = ilk ? "Bir kullanıcı adı seç ve en az 8 karakterli şifre belirle."
            : "Kullanıcı adın ve şifrenle başla. Giriş kodu eşleşmiş Android cihazında açılır.";
        ileri.Text = ilk ? "Hesabı oluştur" : "Telefona kod gönder";
        AlanEkle("Kullanıcı adı", ad);
        AlanEkle("Şifre", sifre);
        if (ilk)
            AlanEkle("Şifreyi tekrar yaz", tekrar);
        degistir.Visible = hesap.TelefonVar;
        geri.Visible = false;
        durum.Text = "";
        ad.Focus();
    }

    private async Task IlerleAsync()
    {
        durum.Text = "";
        if (kodBekleniyor)
        {
            var sonuc = hesap.KodDogrula(kod.Text.Trim());
            if (sonuc == HesapHizmeti.OnaySonucu.Basarili)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            if (sonuc == HesapHizmeti.OnaySonucu.Yanlis)
            {
                durum.Text = "Kod eşleşmedi. Telefondaki altı haneyi kontrol et.";
                kod.SelectAll();
                return;
            }

            ParolaEkrani();
            durum.Text = "Kod sona erdi. Şifrenle yeni bir kod iste.";
            return;
        }

        ileri.Enabled = degistir.Enabled = false;
        string kullanici = ad.Text;
        string parola = sifre.Text;
        try
        {
            if (!hesap.HesapVar)
            {
                if (parola != tekrar.Text)
                {
                    durum.Text = "İki şifre aynı olmalı.";
                    return;
                }
                string kurtarma = await Task.Run(() => hesap.HesapOlustur(kullanici, parola));
                using var belge = new TelefonEslesmeForm(hesap, kurtarma);
                belge.ShowDialog(this);
            }
            else if (!await Task.Run(() => hesap.SifreDogrula(kullanici, parola)))
            {
                durum.Text = "Kullanıcı adı veya şifre geçersiz. Birkaç yanlış denemeden sonra 30 saniye bekle.";
                return;
            }
            else if (!hesap.TelefonVar)
            {
                using var eslesme = new TelefonEslesmeForm(hesap);
                eslesme.ShowDialog(this);
            }

            if (!hesap.TelefonVar)
            {
                ParolaEkrani();
                durum.Text = "Devam etmek için Android uygulamasından telefonu eşleştir.";
                return;
            }

            hesap.KodGonder();
            kodBekleniyor = true;
            sifre.Clear();
            tekrar.Clear();
            AlanlariTemizle();
            AlanEkle("Telefondaki altı haneli kod", kod);
            baslik.Text = "Giriş kodunu yaz";
            aciklama.Text = "Emülatörde Etkinlik Gişe uygulamasının Hesap kodu ekranını açık tut. Kod iki dakika geçerli.";
            ileri.Text = "Doğrula ve aç";
            degistir.Visible = false;
            geri.Visible = true;
            kod.Focus();
        }
        catch (Exception hata) when (hata is ArgumentException or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            durum.Text = hata.Message;
        }
        finally { ileri.Enabled = degistir.Enabled = true; }
    }

    private async Task TelefonDegistirAsync()
    {
        ileri.Enabled = degistir.Enabled = false;
        try
        {
            string kullanici = ad.Text;
            string parola = sifre.Text;
            if (!await Task.Run(() => hesap.SifreDogrula(kullanici, parola)))
            {
                durum.Text = "Telefonu değiştirmek için doğru kullanıcı adı ve şifreyi gir.";
                return;
            }

            using var sor = new Form
            {
                Text = "Kurtarma kodu",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(378, 116)
            };
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            var kutu = new TextBox { Width = 330, MaxLength = 24, PlaceholderText = "Sakladığın kurtarma kodu" };
            var onayla = new Button { Text = "Devam et", AutoSize = true, DialogResult = DialogResult.OK };
            panel.Controls.AddRange([kutu, onayla]);
            sor.Controls.Add(panel);
            sor.AcceptButton = onayla;
            GiseTema.FormuBicimlendir(sor);
            if (sor.ShowDialog(this) != DialogResult.OK)
                return;
            if (!hesap.KurtarmaDogrula(kutu.Text.Trim()))
            {
                durum.Text = "Kurtarma kodu eşleşmedi.";
                return;
            }

            using var eslesme = new TelefonEslesmeForm(hesap);
            eslesme.ShowDialog(this);
            ParolaEkrani();
        }
        catch (Exception hata) when (hata is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            durum.Text = hata.Message;
        }
        finally { ileri.Enabled = degistir.Enabled = true; }
    }
}
