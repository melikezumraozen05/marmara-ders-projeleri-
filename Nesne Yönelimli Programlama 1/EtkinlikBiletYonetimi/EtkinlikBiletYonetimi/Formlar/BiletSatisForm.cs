using System.Data;
using System.Globalization;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;
using System.Data.Common;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class BiletSatisForm : Form
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private readonly VeriTabani veriTabani;
    private readonly ComboBox etkinlik = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox katilimci = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox kategori = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label koltukEtiketi = new() { Text = "Koltuk", AutoSize = true };
    private readonly TextBox koltuk = new() { MaxLength = 10, PlaceholderText = "A-01" };
    private readonly Label fiyat = new() { AutoSize = true };
    private readonly Label sonuc = new() { AutoSize = true, Dock = DockStyle.Fill };
    private readonly Button sat = new() { Text = "Bilet sat", AutoSize = true, Enabled = false };

    private readonly Button cikti = new() { Text = "Son biletin çıktısı", AutoSize = true, Enabled = false };
    private string sonBiletNo;

    public BiletSatisForm(VeriTabani veriTabani)
    {
        this.veriTabani = veriTabani;
        Text = "Bilet Satışı";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(535, 310);
        ClientSize = new Size(590, 305);
        AutoScaleMode = AutoScaleMode.Font;

        var duzen = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Padding = new Padding(18)
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Satir(duzen, new Label { Text = "Etkinlik", AutoSize = true }, etkinlik);
        Satir(duzen, new Label { Text = "Katılımcı", AutoSize = true }, katilimci);
        Satir(duzen, new Label { Text = "Bilet türü", AutoSize = true }, kategori);
        Satir(duzen, koltukEtiketi, koltuk);
        Satir(duzen, new Label { Text = "Tutar", AutoSize = true }, fiyat);
        var islemler = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        islemler.Controls.AddRange([sat, cikti]);
        duzen.Controls.Add(islemler, 1, duzen.RowCount++);
        cikti.Click += (_, _) =>
        {
            using var form = new BiletCiktiForm(veriTabani, sonBiletNo);
            form.ShowDialog(this);
        };
        duzen.Controls.Add(sonuc, 0, duzen.RowCount++);
        duzen.SetColumnSpan(sonuc, 2);
        Controls.Add(duzen);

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
        AcceptButton = sat;
        sat.Click += (_, _) => SatisYap();
        Shown += (_, _) => Yukle();
    }

    private static void Satir(TableLayoutPanel duzen, Label etiket, Control alan)
    {
        int satir = duzen.RowCount++;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        etiket.Anchor = AnchorStyles.Left;
        alan.Dock = DockStyle.Top;
        duzen.Controls.Add(etiket, 0, satir);
        duzen.Controls.Add(alan, 1, satir);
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
