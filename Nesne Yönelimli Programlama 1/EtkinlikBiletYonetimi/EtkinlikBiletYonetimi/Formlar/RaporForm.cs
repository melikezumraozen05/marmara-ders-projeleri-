using System.Data;
using System.Data.Common;
using System.Globalization;
using EtkinlikBiletYonetimi.Hizmetler;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class RaporForm : Form
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private readonly VeriTabani veri;
    private readonly ComboBox rapor = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox tur = new() { Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox mekan = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox kisi = new() { Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox filtre = new() { Width = 140, PlaceholderText = "Etkinlik adı ara" };
    private readonly DateTimePicker baslangic = new() { Format = DateTimePickerFormat.Short, Width = 105 };
    private readonly DateTimePicker bitis = new() { Format = DateTimePickerFormat.Short, Width = 105 };
    private readonly Label ozet = new() { Dock = DockStyle.Fill, Padding = new Padding(10, 4, 4, 4) };
    private readonly Button pdf = new() { Text = "PDF", AutoSize = true, Enabled = false };
    private readonly Button excel = new() { Text = "Excel", AutoSize = true, Enabled = false };
    private readonly Button biletCiktisi = new() { Text = "Seçili biletin çıktısı", AutoSize = true, Enabled = false };
    private readonly Button karsilastir = new() { Text = "Seçili iki etkinliği karşılaştır", AutoSize = true, Enabled = false };
    private readonly DataGridView liste = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true
    };
    private DataTable tablo;
    private GiseRaporu topluRapor;
    private string sonBaslik;
    private string sonDonem;
    private bool TopluRaporSecili => rapor.SelectedIndex == 4;

    public RaporForm(VeriTabani veri)
    {
        this.veri = veri;
        Text = "Satış ve doluluk raporları";
        ClientSize = new Size(1040, 570);
        StartPosition = FormStartPosition.CenterParent;
        baslangic.Value = DateTime.Today;
        bitis.Value = DateTime.Today;
        rapor.Items.AddRange(["Satışlar", "Sinema satışları", "Etkinlik ve doluluk", "Katılımcı bilet geçmişi", "Toplu rapor"]);
        tur.Items.AddRange(["Tüm türler", "Konser", "Tiyatro", "Seminer", "Sinema"]);
        tur.SelectedIndex = 0;
        kisi.DisplayMember = "Katilimci";
        kisi.ValueMember = "KatilimciId";

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        var kontroller = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(7) };
        var getir = new Button { Text = "Raporu getir", AutoSize = true };
        var bugun = new Button { Text = "Bugün", AutoSize = true };
        kontroller.Controls.AddRange([rapor, baslangic, bitis, tur, mekan, filtre, kisi, getir, bugun, pdf, excel, biletCiktisi, karsilastir]);
        duzen.Controls.Add(kontroller, 0, 0);
        duzen.Controls.Add(liste, 0, 1);
        duzen.Controls.Add(ozet, 0, 2);
        Controls.Add(duzen);

        rapor.SelectedIndexChanged += (_, _) => RaporTuruDegisti();
        rapor.SelectedIndex = 0;
        getir.Click += (_, _) => Yenile();
        bugun.Click += (_, _) =>
        {
            baslangic.Value = bitis.Value = DateTime.Today;
            Yenile();
        };
        karsilastir.Click += (_, _) => GelirKarsilastir();
        liste.SelectionChanged += (_, _) => SecimDurumu();
        biletCiktisi.Click += (_, _) =>
        {
            if (SeciliBiletNo() is not string biletNo)
                return;
            using var form = new BiletCiktiForm(veri, biletNo);
            GiseTema.FormuBicimlendir(form);
            form.ShowDialog(this);
        };
        pdf.Click += (_, _) => DisaAktar(true);
        excel.Click += (_, _) => DisaAktar(false);
        Shown += (_, _) =>
        {
            try
            {
                using var mekanlar = veri.MekanlariListele();
                mekan.Items.Add(new MekanSecimi(null, "Tüm mekânlar"));
                foreach (DataRow satir in mekanlar.Rows)
                    mekan.Items.Add(new MekanSecimi(satir.Field<int>("MekanId"), satir.Field<string>("Ad")));
                mekan.SelectedIndex = 0;
                kisi.DataSource = veri.KatilimcilariListele();
                Yenile();
            }
            catch (DbException hata) { ozet.Text = hata.Message; }
        };
        FormClosed += (_, _) =>
        {
            tablo?.Dispose();
            topluRapor?.Dispose();
        };
    }

    private sealed record MekanSecimi(int? Id, string Ad)
    {
        public override string ToString() => Ad;
    }

    private void RaporTuruDegisti()
    {
        bool gecmis = rapor.SelectedIndex == 3;
        baslangic.Enabled = bitis.Enabled = !gecmis;
        bitis.Visible = tur.Visible = !TopluRaporSecili;
        kisi.Visible = gecmis;
        tur.Enabled = rapor.SelectedIndex is 0 or 2;
        mekan.Visible = filtre.Visible = karsilastir.Visible = rapor.SelectedIndex == 2;
        biletCiktisi.Visible = rapor.SelectedIndex != 2 && !TopluRaporSecili;
        karsilastir.Enabled = biletCiktisi.Enabled = false;
        if (rapor.SelectedIndex == 2)
            bitis.Value = baslangic.Value.AddDays(30);
        pdf.Enabled = excel.Enabled = false;
        liste.DataSource = null;
        ozet.Text = TopluRaporSecili
            ? "Bir gün seçip Raporu getir’e bas. Doluluk bölümü seçili gün dahil 30 günü gösterir."
            : "";
    }

    private void Yenile()
    {
        pdf.Enabled = excel.Enabled = false;
        try
        {
            DateTime ilk = baslangic.Value.Date;
            if (TopluRaporSecili)
            {
                TopluRaporuYenile(ilk);
                return;
            }
            DateTime son = bitis.Value.Date.AddDays(1);
            if (rapor.SelectedIndex != 3 && son <= ilk)
                throw new InvalidOperationException("Bitiş tarihi başlangıçtan önce olamaz.");
            string seciliTur = tur.SelectedIndex > 0 ? tur.SelectedItem?.ToString() : null;
            DataTable yeni;
            switch (rapor.SelectedIndex)
            {
                case 1:
                    yeni = veri.SatisRaporu(ilk, son, "Sinema");
                    break;
                case 2:
                    yeni = veri.DolulukRaporu(ilk, son, seciliTur, (mekan.SelectedItem as MekanSecimi)?.Id);
                    string aranan = filtre.Text.Trim();
                    if (aranan.Length != 0)
                        foreach (DataRow satir in yeni.Rows.Cast<DataRow>().ToList())
                            if (Turkce.CompareInfo.IndexOf(satir.Field<string>("Etkinlik"), aranan,
                                CompareOptions.IgnoreCase) < 0)
                                yeni.Rows.Remove(satir);
                    GiseRaporu.DolulukOraniniEkle(yeni);
                    break;
                case 3:
                    if (kisi.SelectedValue is not int katilimciId)
                        throw new InvalidOperationException("Bir katılımcı seçin.");
                    yeni = veri.KatilimciBiletGecmisi(katilimciId);
                    break;
                default:
                    yeni = veri.SatisRaporu(ilk, son, seciliTur);
                    break;
            }

            string gelirSutunu = yeni.Columns.Contains("Tutar") ? "Tutar" : "Fiyat";
            var toplam = new Gelir(0);
            foreach (DataRow satir in yeni.Rows)
                toplam += new Gelir(satir.Field<decimal>(gelirSutunu));
            int adet = yeni.Columns.Contains("Satilan")
                ? yeni.Rows.Cast<DataRow>().Sum(satir => satir.Field<int>("Satilan")) : yeni.Rows.Count;
            string ekstra = rapor.SelectedIndex == 0 ? "\n" + SatisTahmini.BugunIcin(veri, DateTime.Today) : "";
            GiseRaporu.SutunlariAdlandir(yeni);
            TabloyuGoster(yeni);
            sonDonem = rapor.SelectedIndex == 3 ? kisi.Text : $"{ilk:dd.MM.yyyy} – {son.AddDays(-1):dd.MM.yyyy}";
            sonDonem += $" | {adet} bilet · {toplam.Tutar.ToString("C2", Turkce)}";
            ozet.Text = sonDonem + ekstra;
            pdf.Enabled = excel.Enabled = true;
        }
        catch (Exception hata) when (hata is DbException or InvalidOperationException)
        {
            ozet.Text = hata.Message;
        }
    }

    private void TopluRaporuYenile(DateTime gun)
    {
        GiseRaporu raporHesabi = GiseRaporu.Hazirla(veri, gun);
        DataTable onizleme = raporHesabi.Onizleme();
        TabloyuGoster(onizleme);
        topluRapor = raporHesabi;
        ozet.Text = "Üç bölüm hazır. PDF veya Excel ile tamamını tek dosyaya kaydet.";
        pdf.Enabled = excel.Enabled = true;
    }

    private void TabloyuGoster(DataTable yeni)
    {
        karsilastir.Enabled = biletCiktisi.Enabled = false;
        liste.DataSource = yeni;
        if (liste.Columns.Contains("Doluluk"))
            liste.Columns["Doluluk"].DefaultCellStyle.Format = "P1";
        tablo?.Dispose();
        topluRapor?.Dispose();
        topluRapor = null;
        tablo = yeni;
        sonBaslik = rapor.Text;
        SecimDurumu();
    }

    private string SeciliBiletNo()
    {
        if (rapor.Text != sonBaslik || liste.SelectedRows.Count != 1
            || liste.SelectedRows[0].DataBoundItem is not DataRowView secim
            || !secim.Row.Table.Columns.Contains("Bilet no"))
            return null;
        return secim.Row.Field<string>("Bilet no");
    }

    private void SecimDurumu()
    {
        biletCiktisi.Enabled = SeciliBiletNo() is not null;
        karsilastir.Enabled = rapor.SelectedIndex == 2 && sonBaslik == rapor.Text && tablo?.Columns.Contains("Tutar") == true
            && Equals(tablo, liste.DataSource) && liste.SelectedRows.Count == 2;
    }

    private void GelirKarsilastir()
    {
        if (!karsilastir.Enabled)
            return;
        var secili = liste.SelectedRows.Cast<DataGridViewRow>().OrderBy(r => r.Index).ToArray();
        var ilk = ((DataRowView)secili[0].DataBoundItem).Row;
        var ikinci = ((DataRowView)secili[1].DataBoundItem).Row;
        var a = new Gelir(ilk.Field<decimal>("Tutar"));
        var b = new Gelir(ikinci.Field<decimal>("Tutar"));
        string isaret = a > b ? ">" : a < b ? "<" : "=";
        string fark = (a < b ? b - a : a - b).Tutar.ToString("C2", Turkce);
        MessageBox.Show(this, $"{ilk["Etkinlik"]} ({a.Tutar.ToString("C2", Turkce)}) {isaret} "
            + $"{ikinci["Etkinlik"]} ({b.Tutar.ToString("C2", Turkce)})\nFark {fark}.",
            "Etkinlik gelir karşılaştırması");
    }

    private void DisaAktar(bool pdfMi)
    {
        if (tablo is null)
            return;
        string ad = topluRapor is null ? "EtkinlikRaporu" : $"Toplu_Rapor_{topluRapor.Gun:yyyy-MM-dd}";
        using var sec = new SaveFileDialog
        {
            Filter = pdfMi ? "PDF|*.pdf" : "Excel çalışma kitabı|*.xlsx",
            FileName = ad + (pdfMi ? ".pdf" : ".xlsx")
        };
        if (sec.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            if (topluRapor is not null)
            {
                if (pdfMi)
                    DisariAktar.RaporPdf(topluRapor.Bolumler, sec.FileName);
                else
                    DisariAktar.RaporExcel(topluRapor.Bolumler, sec.FileName);
            }
            else if (pdfMi)
                DisariAktar.RaporPdf(sonBaslik, sonDonem, tablo, sec.FileName);
            else
                DisariAktar.RaporExcel(sonBaslik, tablo, sec.FileName);
            ozet.Text = $"Rapor kaydedildi. {sec.FileName}";
        }
        catch (Exception hata) when (hata is not (OutOfMemoryException or StackOverflowException))
        {
            ozet.Text = $"Rapor kaydedilemedi. {hata.Message}";
        }
    }
}
