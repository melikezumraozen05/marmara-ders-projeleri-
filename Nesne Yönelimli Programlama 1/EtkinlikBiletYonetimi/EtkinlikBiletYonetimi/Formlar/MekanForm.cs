using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;
using Microsoft.Data.SqlClient;

namespace EtkinlikBiletYonetimi.Formlar;

public sealed class MekanForm : Form
{
    private readonly VeriTabani veriTabani;
    private readonly TextBox ad = new() { MaxLength = 100 };
    private readonly TextBox adres = new() { MaxLength = 200 };
    private readonly TextBox sehir = new() { MaxLength = 50 };
    private readonly NumericUpDown kapasite = new() { Minimum = 1, Maximum = int.MaxValue };
    private readonly Label bilgi = new() { AutoSize = true, Dock = DockStyle.Fill };
    private readonly Button ekle = new() { Text = "Mekân ekle", AutoSize = true, Enabled = false };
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

    public MekanForm(VeriTabani veriTabani)
    {
        this.veriTabani = veriTabani;
        Text = "Mekânlar";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(840, 490);
        MinimumSize = new Size(600, 390);
        AutoScaleMode = AutoScaleMode.Font;

        var ekran = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            RowCount = 7
        };
        ekran.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ekran.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 5; i++)
            ekran.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        ekran.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ekran.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var alanlar = new (string Baslik, Control Alan)[]
        {
            ("Ad", ad), ("Adres", adres), ("Şehir", sehir), ("Kapasite", kapasite)
        };
        for (int i = 0; i < alanlar.Length; i++)
        {
            var (baslik, alan) = alanlar[i];
            ekran.Controls.Add(new Label { Text = baslik, AutoSize = true, Anchor = AnchorStyles.Left }, 0, i);
            alan.Dock = DockStyle.Top;
            ekran.Controls.Add(alan, 1, i);
        }

        ekran.Controls.Add(ekle, 1, 4);
        ekran.Controls.Add(liste, 0, 5);
        ekran.SetColumnSpan(liste, 2);
        bilgi.Margin = new Padding(0, 8, 0, 0);
        ekran.Controls.Add(bilgi, 0, 6);
        ekran.SetColumnSpan(bilgi, 2);
        Controls.Add(ekran);

        AcceptButton = ekle;
        Shown += (_, _) => IslemYap(ListeyiYenile);
        ekle.Click += (_, _) => IslemYap(Ekle);
    }

    private void Ekle()
    {
        if (string.IsNullOrWhiteSpace(ad.Text) ||
            string.IsNullOrWhiteSpace(adres.Text) ||
            string.IsNullOrWhiteSpace(sehir.Text))
        {
            bilgi.Text = "Mekân adı, adresi ve şehri girin.";
            return;
        }

        veriTabani.MekanEkle(new Mekan
        {
            Ad = ad.Text,
            Adres = adres.Text,
            Sehir = sehir.Text,
            Kapasite = (int)kapasite.Value
        });

        ad.Clear();
        adres.Clear();
        sehir.Clear();
        kapasite.Value = 1;
        ListeyiYenile();
        bilgi.Text = "Mekân eklendi.";
        ad.Focus();
    }

    private void ListeyiYenile()
    {
        liste.DataSource = veriTabani.MekanlariListele();
        liste.Columns["MekanId"].Visible = false;
        liste.Columns["Sehir"].HeaderText = "Şehir";
        ekle.Enabled = true;
    }

    private void IslemYap(Action islem)
    {
        try
        {
            islem();
        }
        catch (SqlException hata)
        {
            bilgi.Text = $"Veritabanı işlemi başarısız ({hata.Number}). LocalDB kurulumunu ve bağlantıyı kontrol edin.";
        }
    }
}
