namespace EtkinlikBiletYonetimi.Formlar;

partial class AnaForm
{
    private Button btnEtkinlikler;
    private Button btnMekanlar;
    private Button btnBiletSatis;
    private Button btnGirisKontrol;
    private Button btnRapor;
    private Button btnKatilimci;
    private Button btnCikti;
    private Button btnYedek;
    private Button btnCikis;
    private Label satisAdet;
    private Label satisGelir;
    private Label etkinlikAdet;
    private Label hesapEtiket;
    private Label gostergeNotu;
    private DataGridView etkinlikTablosu;

    private void InitializeComponent()
    {
        Text = "Etkinlik ve Bilet Yönetimi";
        ClientSize = new Size(1090, 690);
        MinimumSize = new Size(870, 584);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        BackColor = GiseTema.Zemin;
        var iskelet = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
        iskelet.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 223));
        iskelet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        iskelet.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var yan = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            BackColor = GiseTema.Gece, Padding = new Padding(16, 22, 15, 10), Margin = Padding.Empty,
            AutoScroll = true
        };
        var ad = GiseTema.Etiket("Etkinlik ve\nBilet Yönetimi", 15, true, Color.White);
        ad.Margin = new Padding(6, 0, 0, 20);
        yan.Controls.Add(ad);

        btnBiletSatis = YanDugme("Bilet satışı", true);
        btnGirisKontrol = YanDugme("Giriş kontrolü");
        btnCikti = YanDugme("Bilet çıktısı");
        btnEtkinlikler = YanDugme("Etkinlikler");
        btnMekanlar = YanDugme("Mekânlar");
        btnKatilimci = YanDugme("Katılımcılar");
        btnRapor = YanDugme("Raporlar");
        btnYedek = YanDugme("Veritabanını yedekle");
        btnCikis = YanDugme("Oturumu kapat");
        btnCikis.Margin = new Padding(0, 13, 0, 3);
        yan.Controls.AddRange([
            btnBiletSatis, btnGirisKontrol, btnCikti, btnEtkinlikler,
            btnMekanlar, btnKatilimci, btnRapor, btnYedek, btnCikis
        ]);
        iskelet.Controls.Add(yan, 0, 0);

        var icerik = new TableLayoutPanel
        {
            ColumnCount = 1, RowCount = 5, Dock = DockStyle.Fill,
            Padding = new Padding(25, 18, 25, 12), Margin = Padding.Empty
        };
        icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 113));
        icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

        var ust = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ust.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var baslik = GiseTema.Etiket("Gişe paneli", 25, true);
        baslik.Anchor = AnchorStyles.Left;
        hesapEtiket = GiseTema.Etiket("", 10, true, GiseTema.Ikincil);
        hesapEtiket.Anchor = AnchorStyles.Right;
        hesapEtiket.MaximumSize = new Size(260, 0);
        ust.Controls.Add(baslik, 0, 0);
        ust.Controls.Add(hesapEtiket, 1, 0);
        icerik.Controls.Add(ust, 0, 0);

        var ozet = new TableLayoutPanel { ColumnCount = 3, RowCount = 1, Dock = DockStyle.Fill };
        for (int i = 0; i < 3; i++)
            ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        ozet.Controls.Add(Kart("Bugünkü bilet adedi", out satisAdet), 0, 0);
        ozet.Controls.Add(Kart("Bugünkü gelir", out satisGelir), 1, 0);
        ozet.Controls.Add(Kart("Yaklaşan etkinlikler", out etkinlikAdet), 2, 0);
        icerik.Controls.Add(ozet, 0, 1);
        var icerikBaslik = GiseTema.Etiket("Yaklaşan etkinlikler", 14, true);
        icerikBaslik.Anchor = AnchorStyles.Left;
        icerik.Controls.Add(icerikBaslik, 0, 2);

        etkinlikTablosu = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, AllowUserToResizeRows = false, AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        GiseTema.Tablo(etkinlikTablosu);
        icerik.Controls.Add(etkinlikTablosu, 0, 3);
        gostergeNotu = GiseTema.Etiket("", 9, renk: GiseTema.Ikincil);
        gostergeNotu.Anchor = AnchorStyles.Left;
        icerik.Controls.Add(gostergeNotu, 0, 4);
        iskelet.Controls.Add(icerik, 1, 0);
        Controls.Add(iskelet);
    }

    private static Button YanDugme(string ad, bool birincil = false)
    {
        var dugme = new Button
        {
            Text = ad, Size = new Size(178, 39), FlatStyle = FlatStyle.Flat,
            BackColor = birincil ? GiseTema.Vurgu : GiseTema.Gece,
            ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0),
            Cursor = Cursors.Hand, UseVisualStyleBackColor = false, Margin = new Padding(0, 0, 0, 4)
        };
        dugme.FlatAppearance.BorderSize = 0;
        dugme.FlatAppearance.MouseOverBackColor = birincil ? Color.FromArgb(124, 42, 63) : GiseTema.GeceAcik;
        return dugme;
    }

    private static Control Kart(string ad, out Label deger)
    {
        var kart = new FlowLayoutPanel
        {
            BackColor = GiseTema.Yuzey, Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Padding = new Padding(13, 12, 13, 9), Margin = new Padding(0, 0, 10, 10)
        };
        kart.Controls.Add(GiseTema.Etiket(ad, 9, true, GiseTema.Ikincil));
        deger = GiseTema.Etiket("—", 20, true);
        deger.Margin = new Padding(3, 6, 0, 0);
        kart.Controls.Add(deger);
        return kart;
    }
}
