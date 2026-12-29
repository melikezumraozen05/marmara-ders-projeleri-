using System.Data;
using System.Data.Common;
using System.Globalization;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar;

public partial class AnaForm : Form
{
    private readonly VeriTabani veriTabani;
    private DataTable gosterilenEtkinlikler;
    internal bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        InitializeComponent();
    }

    public AnaForm(VeriTabani veri, string kullanici) : this()
    {
        veriTabani = veri;
        hesapEtiket.Text = kullanici;
        Shown += (_, _) => PaneliYenile();
        FormClosed += (_, _) => gosterilenEtkinlikler?.Dispose();
    }

    private void GirisKontrolunuAc(object sender, EventArgs e) =>
        FormAc(new GirisKontrolForm(veriTabani), temayiUygula: false);

    private void RaporlariAc(object sender, EventArgs e) => FormAc(new RaporForm(veriTabani));

    private void KatilimcilariAc(object sender, EventArgs e) => FormAc(new KatilimciForm(veriTabani));

    private void BiletCiktisiniAc(object sender, EventArgs e) => FormAc(new BiletCiktiForm(veriTabani));

    private void EtkinlikleriAc(object sender, EventArgs e) => FormAc(new EtkinlikForm(veriTabani));

    private void BiletSatisiniAc(object sender, EventArgs e) =>
        FormAc(new BiletSatisForm(veriTabani), temayiUygula: false);

    private void MekanlariAc(object sender, EventArgs e) => FormAc(new MekanForm(veriTabani));

    private void YedekAlTiklandi(object sender, EventArgs e) => YedekAl();

    private void OturumuKapat(object sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }

    private void PaneliYenile()
    {
        try
        {
            DateTime bugun = DateTime.Today;
            using var biletler = veriTabani.SatisRaporu(bugun, bugun.AddDays(1));
            var planlanan = veriTabani.SatisEtkinlikleriniListele()
                .Where(e => e.Tarih > DateTime.Now).ToArray();
            satisAdet.Text = biletler.Rows.Count.ToString(CultureInfo.CurrentCulture);
            satisGelir.Text = biletler.Rows.Cast<DataRow>().Sum(s => s.Field<decimal>("Fiyat"))
                .ToString("C0", CultureInfo.GetCultureInfo("tr-TR"));
            etkinlikAdet.Text = planlanan.Length.ToString(CultureInfo.CurrentCulture);

            var tablo = new DataTable();
            tablo.Columns.Add("Etkinlik", typeof(string));
            tablo.Columns.Add("Tür", typeof(string));
            tablo.Columns.Add("Tarih ve saat", typeof(DateTime));
            tablo.Columns.Add("Kapasite", typeof(int));
            foreach (var etkinlik in planlanan.Take(12))
                tablo.Rows.Add(etkinlik.Ad, etkinlik.Tur, etkinlik.Tarih, etkinlik.Kapasite);
            etkinlikTablosu.DataSource = tablo;
            etkinlikTablosu.Columns["Tarih ve saat"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            etkinlikTablosu.Columns["Etkinlik"].FillWeight = 200;
            etkinlikTablosu.ClearSelection();
            gosterilenEtkinlikler?.Dispose();
            gosterilenEtkinlikler = tablo;
            gostergeNotu.Text = planlanan.Length == 0 ? "Yaklaşan etkinlik bulunamadı."
                : planlanan.Length > 12 ? "En yakın 12 etkinlik gösteriliyor." : "";
        }
        catch (DbException hata)
        {
            gostergeNotu.Text = $"Panel verileri okunamadı. {hata.Message}";
        }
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

    private void FormAc(Form form, bool temayiUygula = true)
    {
        using (form)
        {
            if (temayiUygula)
                GiseTema.FormuBicimlendir(form);
            form.ShowDialog(this);
        }
        PaneliYenile();
    }
}
