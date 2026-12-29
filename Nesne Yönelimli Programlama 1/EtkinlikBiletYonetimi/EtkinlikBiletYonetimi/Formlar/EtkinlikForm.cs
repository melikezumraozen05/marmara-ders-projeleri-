using System.Data;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;
using System.Data.Common;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class EtkinlikForm : Form
{
    private readonly VeriTabani veriTabani;
    private readonly DataGridView liste = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false
    };
    private readonly TextBox ad = new() { MaxLength = 150 };
    private readonly ComboBox tur = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox mekan = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker tarih = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy HH:mm",
        MinDate = new DateTime(1753, 1, 1)
    };
    private readonly NumericUpDown kapasite = new() { Minimum = 1, Maximum = int.MaxValue };
    private readonly NumericUpDown fiyat = new()
    {
        DecimalPlaces = 2, Maximum = 99999999.99M, ThousandsSeparator = true
    };
    private readonly Label kisiEtiketi = new() { AutoSize = true };
    private readonly TextBox kisi = new() { MaxLength = 100 };
    private readonly TextBox aciklama = new() { MaxLength = 500, Multiline = true, Height = 64 };
    private readonly Label bilgi = new() { AutoSize = true, Dock = DockStyle.Fill };
    private readonly Button ekle = new() { Text = "Ekle", AutoSize = true, Enabled = false };
    private readonly Button guncelle = new() { Text = "Güncelle", AutoSize = true, Enabled = false };
    private readonly Button sil = new() { Text = "Sil", AutoSize = true, Enabled = false };
    private int? seciliEtkinlikId;

    public EtkinlikForm(VeriTabani veriTabani)
    {
        this.veriTabani = veriTabani;
        Text = "Etkinlikler";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1080, 610);
        MinimumSize = new Size(850, 560);
        AutoScaleMode = AutoScaleMode.Font;

        var ekran = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            RowCount = 2
        };
        ekran.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ekran.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
        ekran.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ekran.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var alanlar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(14, 0, 0, 0),
            AutoScroll = true,
            ColumnCount = 2
        };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        SatirEkle(alanlar, new Label { Text = "Ad", AutoSize = true }, ad);
        SatirEkle(alanlar, new Label { Text = "Tür", AutoSize = true }, tur);
        SatirEkle(alanlar, new Label { Text = "Mekân", AutoSize = true }, mekan);
        SatirEkle(alanlar, new Label { Text = "Tarih ve saat", AutoSize = true }, tarih);
        SatirEkle(alanlar, new Label { Text = "Kapasite", AutoSize = true }, kapasite);
        SatirEkle(alanlar, new Label { Text = "Temel fiyat (TL)", AutoSize = true }, fiyat);
        SatirEkle(alanlar, kisiEtiketi, kisi);
        SatirEkle(alanlar, new Label { Text = "Açıklama", AutoSize = true }, aciklama);
        var dugmeler = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        var temizle = new Button { Text = "Temizle", AutoSize = true };
        dugmeler.Controls.AddRange([ekle, guncelle, sil, temizle]);
        alanlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        alanlar.Controls.Add(dugmeler, 0, alanlar.RowCount++);
        alanlar.SetColumnSpan(dugmeler, 2);

        ekran.Controls.Add(liste, 0, 0);
        ekran.Controls.Add(alanlar, 1, 0);
        bilgi.Margin = new Padding(0, 8, 0, 0);
        ekran.Controls.Add(bilgi, 0, 1);
        ekran.SetColumnSpan(bilgi, 2);
        Controls.Add(ekran);

        tur.Items.AddRange(["Konser", "Tiyatro", "Seminer", "Sinema"]);
        tur.SelectedIndexChanged += (_, _) => kisiEtiketi.Text = tur.SelectedIndex switch
        {
            0 => "Sanatçı",
            1 or 3 => "Yönetmen",
            _ => "Konuşmacı"
        };
        tur.SelectedIndex = 0;

        Shown += (_, _) => IslemYap(Yukle);
        liste.SelectionChanged += (_, _) => SecimiGoster();
        temizle.Click += (_, _) => FormuTemizle();
        ekle.Click += (_, _) => IslemYap(() => Kaydet(guncelleme: false));
        guncelle.Click += (_, _) => IslemYap(() => Kaydet(guncelleme: true));
        sil.Click += (_, _) => IslemYap(Sil);
    }

    private static void SatirEkle(TableLayoutPanel panel, Label etiket, Control alan)
    {
        etiket.Anchor = AnchorStyles.Left;
        alan.Dock = DockStyle.Top;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        int satir = panel.RowCount++;
        panel.Controls.Add(etiket, 0, satir);
        panel.Controls.Add(alan, 1, satir);
    }

    private void Yukle()
    {
        mekan.DisplayMember = "Ad";
        mekan.ValueMember = "MekanId";
        mekan.DataSource = veriTabani.MekanlariListele();
        ListeyiYenile();
        ekle.Enabled = mekan.Items.Count > 0;
        if (!ekle.Enabled)
            bilgi.Text = "Etkinlik eklemek için önce ana menüden bir mekân tanımlayın.";
    }

    private void ListeyiYenile()
    {
        liste.DataSource = veriTabani.EtkinlikleriListele();
        foreach (string sutun in new[] { "EtkinlikId", "MekanId", "Aciklama", "Sanatci", "Yonetmen", "Konusmaci" })
            liste.Columns[sutun].Visible = false;

        liste.Columns["MekanAdi"].HeaderText = "Mekân";
        liste.Columns["Tur"].HeaderText = "Tür";
        liste.Columns["TemelFiyat"].HeaderText = "Fiyat (TL)";
        liste.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        liste.Columns["TemelFiyat"].DefaultCellStyle.Format = "N2";
        FormuTemizle();
    }

    private void SecimiGoster()
    {
        if (liste.SelectedRows.Count == 0 ||
            liste.SelectedRows[0].DataBoundItem is not DataRowView satir)
        {
            seciliEtkinlikId = null;
            guncelle.Enabled = sil.Enabled = false;
            return;
        }

        seciliEtkinlikId = (int)satir["EtkinlikId"];
        ad.Text = satir["Ad"].ToString();
        tur.SelectedItem = satir["Tur"].ToString();
        tarih.Value = (DateTime)satir["Tarih"];
        mekan.SelectedValue = (int)satir["MekanId"];
        kapasite.Value = (int)satir["Kapasite"];
        fiyat.Value = (decimal)satir["TemelFiyat"];
        aciklama.Text = satir["Aciklama"].ToString();
        kisi.Text = tur.SelectedIndex switch
        {
            0 => satir["Sanatci"].ToString(),
            1 or 3 => satir["Yonetmen"].ToString(),
            _ => satir["Konusmaci"].ToString()
        };
        guncelle.Enabled = sil.Enabled = true;
    }

    private void FormuTemizle()
    {
        liste.ClearSelection();
        seciliEtkinlikId = null;
        guncelle.Enabled = sil.Enabled = false;
        ad.Clear();
        tur.SelectedIndex = 0;
        mekan.SelectedIndex = mekan.Items.Count > 0 ? 0 : -1;
        tarih.Value = DateTime.Now;
        kapasite.Value = 1;
        fiyat.Value = 0;
        kisi.Clear();
        aciklama.Clear();
    }

    private void Kaydet(bool guncelleme)
    {
        if (guncelleme && !seciliEtkinlikId.HasValue)
            return;

        if (string.IsNullOrWhiteSpace(ad.Text))
        {
            bilgi.Text = "Etkinlik adını girin.";
            ad.Focus();
            return;
        }

        if (mekan.SelectedItem is not DataRowView seciliMekan)
        {
            bilgi.Text = "Bir mekân seçin.";
            return;
        }

        int mekanKapasitesi = (int)seciliMekan["Kapasite"];
        if (kapasite.Value > mekanKapasitesi)
        {
            bilgi.Text = $"Etkinlik kapasitesi, mekânın {mekanKapasitesi} kişilik kapasitesini aşamaz.";
            kapasite.Focus();
            return;
        }

        Etkinlik etkinlik = tur.SelectedIndex switch
        {
            0 => new Konser { Sanatci = kisi.Text },
            1 => new Tiyatro { Yonetmen = kisi.Text },
            3 => new Sinema { Yonetmen = kisi.Text },
            _ => new Seminer { Konusmaci = kisi.Text }
        };
        etkinlik.EtkinlikId = seciliEtkinlikId.GetValueOrDefault();
        etkinlik.Ad = ad.Text;
        etkinlik.Tur = (string)tur.SelectedItem;
        DateTime seciliTarih = tarih.Value;
        etkinlik.Tarih = new DateTime(seciliTarih.Year, seciliTarih.Month, seciliTarih.Day,
                                    seciliTarih.Hour, seciliTarih.Minute, 0);
        etkinlik.MekanId = (int)seciliMekan["MekanId"];
        etkinlik.Kapasite = (int)kapasite.Value;
        etkinlik.TemelFiyat = fiyat.Value;
        etkinlik.Aciklama = aciklama.Text;

        bool kaydedildi = guncelleme
            ? veriTabani.EtkinlikGuncelle(etkinlik)
            : veriTabani.EtkinlikEkle(etkinlik);
        if (!kaydedildi)
        {
            bilgi.Text = "Kayıt, mekân ve etkinlik bilgilerini ya da satılmış bilet sayısını kontrol edin.";
            return;
        }

        ListeyiYenile();
        bilgi.Text = guncelleme ? "Etkinlik güncellendi." : "Etkinlik eklendi.";
    }

    private void Sil()
    {
        if (seciliEtkinlikId is not int id ||
            MessageBox.Show(this, "Seçili etkinlik silinsin mi?", "Etkinlik sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        bool silindi = veriTabani.EtkinlikSil(id);
        ListeyiYenile();
        bilgi.Text = silindi ? "Etkinlik silindi." : "Etkinlik artık listede yok.";
    }

    private void IslemYap(Action islem)
    {
        try
        {
            islem();
        }
        catch (DbException hata) when (VeriTabani.IliskiEngeli(hata))
        {
            bilgi.Text = "İşlem tamamlanamadı. Bileti bulunan etkinlikler silinemez.";
        }
        catch (DbException hata)
        {
            bilgi.Text = $"Veritabanı işlemi başarısız ({hata.ErrorCode}). Veritabanı ayarlarını kontrol edin.";
        }
    }
}
