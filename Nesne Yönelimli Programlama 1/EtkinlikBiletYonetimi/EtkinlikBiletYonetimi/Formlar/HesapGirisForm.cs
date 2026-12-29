using System.IO;
using EtkinlikBiletYonetimi.Hizmetler;

namespace EtkinlikBiletYonetimi.Formlar;

internal sealed partial class HesapGirisForm : Form
{
    private readonly HesapHizmeti hesap;
    private bool kodBekleniyor;

    public HesapGirisForm()
    {
        InitializeComponent();
    }

    public HesapGirisForm(HesapHizmeti hesap) : this()
    {
        this.hesap = hesap;
        ad.Text = hesap.KullaniciAdi;
        FormClosing += (_, e) => { if (!ileri.Enabled) e.Cancel = true; };
        FormClosed += (_, _) => hesap.KoduIptalEt();
        ParolaEkrani();
    }

    private async void IleriTiklandi(object sender, EventArgs e) => await IlerleAsync();

    private async void TelefonuDegistirTiklandi(object sender, EventArgs e) => await TelefonDegistirAsync();

    private void GeriTiklandi(object sender, EventArgs e) => ParolaEkrani();

    private void AlanlariGoster(bool telefonKodu, bool yeniHesap)
    {
        girisAlanlari.SuspendLayout();
        adEtiketi.Visible = ad.Visible = !telefonKodu;
        sifreEtiketi.Visible = sifre.Visible = !telefonKodu;
        tekrarEtiketi.Visible = tekrar.Visible = yeniHesap;
        kodEtiketi.Visible = kod.Visible = telefonKodu;
        girisAlanlari.ResumeLayout(true);
    }

    private void ParolaEkrani()
    {
        hesap.KoduIptalEt();
        kodBekleniyor = false;
        kod.Clear();
        sifre.Clear();
        tekrar.Clear();
        bool ilk = !hesap.HesapVar;
        AlanlariGoster(telefonKodu: false, yeniHesap: ilk);
        baslik.Text = ilk ? "Gişe hesabını oluştur" : "Gişeye giriş";
        aciklama.Text = ilk ? "Bir kullanıcı adı seç ve en az 8 karakterli şifre belirle."
            : "Kullanıcı adın ve şifrenle başla. Giriş kodu eşleşmiş Android cihazında açılır.";
        ileri.Text = ilk ? "Hesabı oluştur" : "Telefona kod gönder";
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
            AlanlariGoster(telefonKodu: true, yeniHesap: false);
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
