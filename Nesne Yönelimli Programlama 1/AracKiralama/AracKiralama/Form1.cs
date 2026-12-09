using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class Form1 : Form
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
        private readonly Veritabani veritabani = new Veritabani();
        private int? secilenAracId;
        private bool listelerYenileniyor;
        private bool kurulumHazir;

        public Form1()
        {
            InitializeComponent();

            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });
            VarsayilanAracDegerleri();
            KiralamaAlanlariniTemizle();
            TablolariHazirla();

            Shown += (sender, e) => Calistir(TamListeYenile);
            btnYenile.Click += (sender, e) => Calistir(TamListeYenile);
            btnAra.Click += (sender, e) => Calistir(AracFiltrele);
            chkSadeceMusait.CheckedChanged += (sender, e) => Calistir(AracFiltrele);
            txtArama.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    Calistir(AracFiltrele);
                }
            };
            dgvAraclar.SelectionChanged += SecilenAracDegisti;
            dgvAraclar.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    KiralamayaGec();
            };
            dgvKiralamalar.CellClick += GecmisSatiriTiklandi;
            dgvKiralamalar.KeyUp += (sender, e) =>
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                    GecmistenAracSec(dgvKiralamalar.CurrentRow);
            };
            btnKiralamayaGec.Click += (sender, e) => KiralamayaGec();
            btnAracEkle.Click += (sender, e) => Calistir(AracEkle);
            btnHesapla.Click += (sender, e) => Calistir(UcretiGoster);
            btnKirala.Click += (sender, e) => Calistir(Kirala);
            btnTeslimAl.Click += (sender, e) => Calistir(TeslimAl);
            nudGunSayisi.ValueChanged += (sender, e) => lblToplamUcret.Text = "—";

            lblDurum.Text = "Veritabanı hazırlanıyor…";
        }

        private void TamListeYenile()
        {
            KurulumuHazirla();
            ListeleriYenile(secilenAracId);
            lblDurum.Text = "Araç listesi ve kiralama geçmişi güncellendi.";
        }

        private void KurulumuHazirla()
        {
            if (kurulumHazir)
                return;

            veritabani.KurulumuHazirla();
            kurulumHazir = true;
        }

        private void AracFiltrele()
        {
            KurulumuHazirla();
            ListeleriYenile(null, false);
            lblDurum.Text = dgvAraclar.Rows.Count + " araç gösteriliyor.";
        }

        private void AracEkle()
        {
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string renk = txtRenk.Text.Trim();
            int yil;
            decimal ucret;

            if (marka.Length == 0 || model.Length == 0 || renk.Length == 0)
                throw new InvalidOperationException("Marka, model ve renk alanlarını doldurun.");
            if (!int.TryParse(txtUretimYili.Text.Trim(), out yil) || yil < 1886 || yil > DateTime.Today.Year + 1)
                throw new InvalidOperationException("1886 ile gelecek yıl arasında geçerli bir üretim yılı girin.");

            const NumberStyles ucretBicimi = NumberStyles.AllowDecimalPoint;
            string girilenUcret = txtGunlukUcret.Text.Trim();
            bool sayi = decimal.TryParse(girilenUcret, ucretBicimi, Turkce, out ucret)
                || decimal.TryParse(girilenUcret, ucretBicimi, CultureInfo.InvariantCulture, out ucret);
            if (!sayi || ucret <= 0 || ucret > 99999999.99m || decimal.Round(ucret, 2) != ucret)
                throw new InvalidOperationException("Günlük ücreti sıfırdan büyük ve en çok iki ondalık basamakla girin.");

            var arac = new Otomobil(marka, model, renk, yil, ucret, (int)nudKapiSayisi.Value,
                (string)cmbYakitTuru.SelectedItem, (string)cmbVitesTuru.SelectedItem);
            KurulumuHazirla();
            int id = veritabani.AracEkle(arac);
            VarsayilanAracDegerleri();
            lblDurum.Text = "#" + id + " " + arac.marka + " " + arac.model + " kaydedildi.";
            ListeleriYenile(id, false);
        }

        private void UcretiGoster()
        {
            int id = SecilenAracId();
            int gun = KiralamaGunu();
            KurulumuHazirla();
            lblToplamUcret.Text = ParaBicimi(veritabani.UcretHesapla(id, gun));
            lblDurum.Text = "Kiralama ücreti hesaplandı.";
        }

        private void Kirala()
        {
            int id = SecilenAracId();
            int gun = KiralamaGunu();
            string musteri = txtMusteri.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            if (musteri.Length == 0)
                throw new InvalidOperationException("Müşteri adını ve soyadını girin.");
            if (telefon.Length == 0)
                throw new InvalidOperationException("Müşterinin telefon numarasını girin.");

            KurulumuHazirla();
            decimal toplam = veritabani.Kirala(id, musteri, telefon, dtpBaslangic.Value, gun);
            KiralamaAlanlariniTemizle();
            lblDurum.Text = "#" + id + " numaralı araç kiralandı. " + ParaBicimi(toplam);
            ListeleriYenile(id);
            lblToplamUcret.Text = ParaBicimi(toplam);
            MessageBox.Show(this, "Kiralama kaydedildi. Toplam ücret " + ParaBicimi(toplam) + ".",
                "Kiralama tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TeslimAl()
        {
            int id = SecilenAracId();
            KurulumuHazirla();
            veritabani.TeslimAl(id);
            KiralamaAlanlariniTemizle();
            lblDurum.Text = "#" + id + " numaralı araç teslim alındı ve müsait.";
            ListeleriYenile(id);
        }

        private void KiralamayaGec()
        {
            Calistir(() =>
            {
                SecilenAracId();
                tabIslemler.SelectedTab = tabKiralamalar;
            });
        }

        private int SecilenAracId()
        {
            if (!secilenAracId.HasValue)
                throw new InvalidOperationException("Araçlar sekmesinden bir araç seçin.");

            return secilenAracId.Value;
        }

        private int KiralamaGunu()
        {
            int gun = (int)nudGunSayisi.Value;
            if (gun < 1)
                throw new InvalidOperationException("Gün sayısı en az 1 olmalıdır.");
            return gun;
        }

        private void VarsayilanAracDegerleri()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            txtUretimYili.Clear();
            txtGunlukUcret.Clear();
            nudKapiSayisi.Value = 4;
            cmbYakitTuru.SelectedIndex = 0;
            cmbVitesTuru.SelectedIndex = 0;
        }

        private void KiralamaAlanlariniTemizle()
        {
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Today;
            nudGunSayisi.Value = 1;
            lblToplamUcret.Text = "—";
        }

        private void ListeleriYenile(int? secim, bool gecmisiYenile = true)
        {
            DataTable araclar = veritabani.AraclariListele(txtArama.Text.Trim(), chkSadeceMusait.Checked);
            DataTable kiralamalar = gecmisiYenile ? veritabani.KiralamalariListele() : null;
            listelerYenileniyor = true;
            try
            {
                dgvAraclar.DataSource = araclar;
                dgvAraclar.ClearSelection();
                dgvAraclar.CurrentCell = null;
                if (gecmisiYenile)
                {
                    dgvKiralamalar.DataSource = kiralamalar;
                    dgvKiralamalar.ClearSelection();
                    dgvKiralamalar.CurrentCell = null;
                }

                DataRowView secilen = null;
                if (secim.HasValue)
                {
                    foreach (DataGridViewRow satir in dgvAraclar.Rows)
                    {
                        var kayit = (DataRowView)satir.DataBoundItem;
                        if ((int)kayit["AracId"] != secim.Value)
                            continue;

                        dgvAraclar.CurrentCell = satir.Cells[0];
                        satir.Selected = true;
                        secilen = kayit;
                        break;
                    }

                    // Filtre seçili aracı gizlese de kiralama bölümünde o aracın durumu görülebilir.
                    if (secilen == null)
                    {
                        using (DataTable kayitlar = veritabani.AraciGetir(secim.Value))
                        {
                            AracSec(kayitlar.Rows.Count == 0 ? null : kayitlar.DefaultView[0]);
                            return;
                        }
                    }
                }
                AracSec(secilen);
            }
            finally
            {
                listelerYenileniyor = false;
            }
        }

        private void SecilenAracDegisti(object sender, EventArgs e)
        {
            if (listelerYenileniyor)
                return;

            DataGridViewRow satir = dgvAraclar.SelectedRows.Count == 0 ? null : dgvAraclar.SelectedRows[0];
            AracSec(satir == null ? null : satir.DataBoundItem as DataRowView);
        }

        private void GecmisSatiriTiklandi(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                GecmistenAracSec(dgvKiralamalar.Rows[e.RowIndex]);
        }

        private void GecmistenAracSec(DataGridViewRow satir)
        {
            if (listelerYenileniyor || satir == null)
                return;

            var kiralama = (DataRowView)satir.DataBoundItem;
            if ((string)kiralama["TeslimDurumu"] != Veritabani.Kirada)
            {
                AracSec(null);
                lblDurum.Text = "Bu kiralama daha önce teslim edilmiş.";
                return;
            }

            Calistir(() => ListeleriYenile((int)kiralama["AracId"], false));
        }

        private void AracSec(DataRowView kayit)
        {
            lblToplamUcret.Text = "—";
            secilenAracId = null;
            lblSecilenArac.Text = "Araç seçilmedi.\nAraçlar sekmesinden bir kayıt seçin.";
            if (kayit == null)
                return;

            secilenAracId = (int)kayit["AracId"];
            var arac = new Otomobil((string)kayit["Marka"], (string)kayit["Model"], (string)kayit["Renk"],
                (int)kayit["UretimYili"], (decimal)kayit["GunlukUcret"], (int)kayit["KapiSayisi"],
                (string)kayit["YakitTuru"], (string)kayit["VitesTuru"]);
            lblSecilenArac.Text = "#" + secilenAracId + "  •  " + (string)kayit["Durum"] + "\n" + arac.AracBilgiGetir();
        }

        private void Calistir(Action islem)
        {
            try
            {
                islem();
            }
            catch (SqlException hata)
            {
                lblDurum.Text = "Veritabanı işlemi tamamlanamadı.";
                MessageBox.Show(this, "SQL Server işlemi tamamlanamadı. Sunucunun açık olduğunu ve App.config "
                    + "bağlantı ayarını kontrol edin.\n\nSQL " + hata.Number + " - " + hata.Message,
                    "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ConfigurationErrorsException hata)
            {
                UyariGoster(hata.Message);
            }
            catch (ArgumentException)
            {
                UyariGoster("Bağlantı veya giriş değeri geçersiz. App.config ayarını ve form alanlarını kontrol edin.");
            }
            catch (InvalidOperationException hata)
            {
                UyariGoster(hata.Message);
            }
        }

        private void UyariGoster(string metin)
        {
            lblDurum.Text = metin;
            MessageBox.Show(this, metin, "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string ParaBicimi(decimal ucret)
        {
            return ucret.ToString("N2", Turkce) + " TL";
        }

        private void TablolariHazirla()
        {
            TabloyuHazirla(dgvAraclar);
            SutunEkle(dgvAraclar, "AracId", "ID", 39);
            SutunEkle(dgvAraclar, "Marka", "Marka", 90);
            SutunEkle(dgvAraclar, "Model", "Model", 95);
            SutunEkle(dgvAraclar, "Renk", "Renk", 65);
            SutunEkle(dgvAraclar, "UretimYili", "Yıl", 52);
            SutunEkle(dgvAraclar, "GunlukUcret", "Günlük (TL)", 87, "N2");
            SutunEkle(dgvAraclar, "KapiSayisi", "Kapı", 49);
            SutunEkle(dgvAraclar, "YakitTuru", "Yakıt", 70);
            SutunEkle(dgvAraclar, "VitesTuru", "Vites", 79);
            SutunEkle(dgvAraclar, "Durum", "Durum", 71);

            TabloyuHazirla(dgvKiralamalar);
            SutunEkle(dgvKiralamalar, "KiralamaId", "No", 37);
            SutunEkle(dgvKiralamalar, "Marka", "Marka", 78);
            SutunEkle(dgvKiralamalar, "Model", "Model", 82);
            SutunEkle(dgvKiralamalar, "MusteriAdSoyad", "Müşteri", 120);
            SutunEkle(dgvKiralamalar, "BaslangicTarihi", "Başlangıç", 95, "dd.MM.yyyy");
            SutunEkle(dgvKiralamalar, "GunSayisi", "Gün", 46);
            SutunEkle(dgvKiralamalar, "ToplamUcret", "Toplam (TL)", 96, "N2");
            SutunEkle(dgvKiralamalar, "TeslimDurumu", "Durum", 110);
        }

        private static void TabloyuHazirla(DataGridView tablo)
        {
            tablo.AutoGenerateColumns = false;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.AllowUserToResizeRows = false;
            tablo.MultiSelect = false;
            tablo.ReadOnly = true;
            tablo.RowHeadersVisible = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void SutunEkle(DataGridView tablo, string alan, string baslik, int genislik, string bicim = null)
        {
            var sutun = new DataGridViewTextBoxColumn
            {
                DataPropertyName = alan,
                Name = alan,
                HeaderText = baslik,
                FillWeight = genislik,
                MinimumWidth = Math.Min(genislik, 42),
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (bicim != null)
            {
                sutun.DefaultCellStyle.Format = bicim;
                sutun.DefaultCellStyle.FormatProvider = Turkce;
            }
            tablo.Columns.Add(sutun);
        }
    }
}
