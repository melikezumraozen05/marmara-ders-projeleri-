using System.Data;
using System.Globalization;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;
using System.Data.Common;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed partial class BiletSatisForm : Form
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private readonly VeriTabani veriTabani;
    private string sonBiletNo;

    public BiletSatisForm()
    {
        InitializeComponent();
    }

    public BiletSatisForm(VeriTabani veriTabani) : this()
    {
        this.veriTabani = veriTabani;
        koltuk.Visible = koltukEtiketi.Visible = false;
        etkinlik.DisplayMember = nameof(Etkinlik.Ad);
        etkinlik.FormattingEnabled = true;
        etkinlik.Format += (_, e) =>
        {
            if (e.ListItem is Etkinlik kayit)
                e.Value = $"{kayit.Ad} · {kayit.Tarih:dd.MM.yyyy}";
        };
        katilimci.DisplayMember = "Katilimci";
        etkinlik.SelectedIndexChanged += (_, _) => EtkinlikDegisti();
        kategori.SelectedIndexChanged += (_, _) => FiyatiGoster();
        Shown += (_, _) => Yukle();
    }

    private void BiletSatTiklandi(object sender, EventArgs e) => SatisYap();

    private void SonBiletCiktisiniAc(object sender, EventArgs e)
    {
        using var form = new BiletCiktiForm(veriTabani, sonBiletNo);
        form.ShowDialog(this);
    }

    private void Yukle()
    {
        try
        {
            List<Etkinlik> etkinlikler = veriTabani.SatisEtkinlikleriniListele();
            katilimci.DataSource = veriTabani.KatilimcilariListele();
            etkinlikler = etkinlikler.Where(e => e.Tarih > DateTime.Now).ToList();
            etkinlik.DataSource = etkinlikler;
            sat.Enabled = etkinlikler.Count > 0 && katilimci.Items.Count > 0;

            if (!sat.Enabled)
                sonuc.Text = "Satış için veritabanında etkinlik ve katılımcı kaydı bulunmalıdır.";
        }
        catch (DbException hata)
        {
            sonuc.Text = $"Veritabanı okunamadı ({hata.ErrorCode}). veritabanı ayarlarını kontrol edin.";
        }
    }

    private void EtkinlikDegisti()
    {
        kategori.Items.Clear();
        kategori.Items.Add("Standart");
        if (etkinlik.SelectedItem is Konser)
            kategori.Items.Add("VIP");
        if (etkinlik.SelectedItem is Seminer)
            kategori.Items.Add("Öğrenci");
        koltuk.Clear();
        koltuk.Visible = koltukEtiketi.Visible = etkinlik.SelectedItem is Tiyatro;
        kategori.SelectedIndex = 0;
    }

    private string SeciliKategori => kategori.SelectedItem is string secim && secim == "Öğrenci"
        ? "Ogrenci"
        : (string)kategori.SelectedItem;

    private void FiyatiGoster()
    {
        if (etkinlik.SelectedItem is Etkinlik secili && kategori.SelectedItem is string)
            fiyat.Text = secili.BiletFiyatiHesapla(SeciliKategori).ToString("C2", Turkce);
    }

    private void SatisYap()
    {
        if (etkinlik.SelectedItem is not Etkinlik secili || katilimci.SelectedItem is not DataRowView kisi)
            return;

        try
        {
            Bilet bilet = veriTabani.BiletSat(secili.EtkinlikId, (int)kisi["KatilimciId"], SeciliKategori, koltuk.Text);
            sonBiletNo = bilet.BiletNo;
            cikti.Enabled = true;
            sonuc.Text = $"Bilet satıldı. {bilet.BiletNo} · {bilet.Fiyat.ToString("C2", Turkce)}";
            koltuk.Clear();
        }
        catch (KapasiteDoluException hata)
        {
            sonuc.Text = hata.Message;
        }
        catch (ArgumentException hata)
        {
            sonuc.Text = hata.Message;
        }
        catch (InvalidOperationException hata)
        {
            sonuc.Text = hata.Message;
        }
        catch (DbException hata) when (VeriTabani.KoltukSatilmis(hata))
        {
            sonuc.Text = "Bu koltuk daha önce satılmış. Başka bir koltuk girin.";
        }
        catch (DbException hata)
        {
            sonuc.Text = $"Bilet kaydedilemedi ({hata.ErrorCode}). Kayıtları ve veritabanı bağlantısını kontrol edin.";
        }
    }
}
