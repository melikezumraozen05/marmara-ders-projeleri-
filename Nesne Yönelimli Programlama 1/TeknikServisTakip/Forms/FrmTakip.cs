using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public sealed class FrmTakip : ServisFormu
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
        private readonly Veritabani veritabani;
        private readonly Label[] sayaclar = new Label[5];
        private readonly ComboBox cmbFiltre;
        private readonly TextBox txtArama;
        private readonly Label lblListeOzeti;
        private readonly DataGridView dgvIsEmirleri;
        private readonly ComboBox cmbYeniDurum;
        private readonly TextBox txtYapilanIslem;
        private readonly Button btnGuncelle;
        private readonly Label lblSecim;
        private readonly Label lblAriza;
        private readonly Label lblBakim;
        private readonly Label lblSonuc;
        private List<IsEmri> kayitlar = new List<IsEmri>();
        private IsEmri secilenEmir;
        private bool listeYukleniyor;

        public FrmTakip(Veritabani veritabani)
        {
            this.veritabani = veritabani;
            Name = "FrmTakip";
            ClientSize = new Size(1100, 648);
            Baslik("İş Emri Takip", "Kayıtları filtreleyin. Durumu değiştirmek için tablodan bir iş emri seçin.");

            var durumlar = Enum.GetValues(typeof(IsEmriDurumu)).Cast<IsEmriDurumu>();
            string[] basliklar = new[] { "Toplam" }.Concat(durumlar.Select(DurumMetni.Getir)).ToArray();
            for (int i = 0; i < basliklar.Length; i++)
            {
                var kart = Yerlestir(this, new Panel { BackColor = Color.White }, 28 + i * 192, 93, 178, 66);
                sayaclar[i] = Etiket(kart, "0", 13, 2, 146, 41, 18F, FontStyle.Bold);
                sayaclar[i].ForeColor = Mavi;
                Etiket(kart, basliklar[i], 14, 41, 150, 23, 9F).ForeColor = Ikincil;
            }

            Etiket(this, "Durum", 28, 176, 165, 23);
            cmbFiltre = Yerlestir(this, SecimKutusu("cmbFiltre"), 28, 201, 192, 28);
            DurumlariDoldur(cmbFiltre, true);
            Etiket(this, "Müşteri adı veya seri numarası", 239, 176, 328, 23);
            txtArama = Yerlestir(this, MetinKutusu("txtArama", 100), 239, 201, 327, 28);
            Button btnYenile = Yerlestir(this, Dugme("btnYenile", "Yenile", false), 584, 196, 99, 34);
            btnYenile.Click += (sender, e) => { lblSonuc.Text = ""; ListeyiYenile(); };
            lblListeOzeti = Etiket(this, "", 712, 201, 290, 26);
            lblListeOzeti.ForeColor = Ikincil;

            dgvIsEmirleri = Yerlestir(this, Tablo("dgvIsEmirleri"), 28, 244, 1044, 209);
            dgvIsEmirleri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.No), "No", 32);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Musteri), "Müşteri", 106);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Cihaz), "Cihaz bilgisi", 211);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.SeriNo), "Seri No", 93);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Personel), "Personel", 103);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Durum), "Durum", 110);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Teslim), "Teslim tarihi", 88);
            SutunEkle(dgvIsEmirleri, nameof(TakipSatiri.Ucret), "Tahmini ücret", 100);

            var alt = Yerlestir(this, new Panel { BackColor = Color.White }, 28, 466, 1044, 155);
            alt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSecim = Etiket(alt, "", 14, 10, 365, 24, 11F, FontStyle.Bold);
            lblAriza = Etiket(alt, "", 14, 42, 350, 58, 9F);
            lblBakim = Etiket(alt, "", 14, 106, 350, 43, 9F);
            lblBakim.ForeColor = Ikincil;
            Etiket(alt, "Yeni durum", 377, 11, 161, 23);
            cmbYeniDurum = Yerlestir(alt, SecimKutusu("cmbYeniDurum"), 377, 41, 163, 28);
            DurumlariDoldur(cmbYeniDurum);
            Etiket(alt, "Yapılan işlem", 556, 11, 278, 23);
            txtYapilanIslem = Yerlestir(alt, MetinKutusu("txtYapilanIslem", 1000, true), 556, 41, 296, 59);
            btnGuncelle = Yerlestir(alt, Dugme("btnGuncelle", "Güncelle"), 874, 41, 112, 38);
            lblSonuc = Etiket(alt, "", 377, 112, 580, 28);
            lblSonuc.ForeColor = Color.FromArgb(14, 115, 73);

            btnGuncelle.Click += (sender, e) => IslemYap(DurumGuncelle);
            cmbFiltre.SelectedIndexChanged += (sender, e) => TabloyuDoldur();
            txtArama.TextChanged += (sender, e) => TabloyuDoldur();
            dgvIsEmirleri.SelectionChanged += (sender, e) => SecimiGoster();
            dgvIsEmirleri.CellClick += (sender, e) => SecimiGoster();
            EditoruAyarla(null);
        }

        public void ListeyiYenile()
        {
            IslemYap(() =>
            {
                kayitlar = veritabani.IsEmirleriniGetir();
                sayaclar[0].Text = kayitlar.Count.ToString();
                foreach (IsEmriDurumu durum in Enum.GetValues(typeof(IsEmriDurumu)))
                    sayaclar[(int)durum].Text = kayitlar.Count(emir => emir.Durum == durum).ToString();
                TabloyuDoldur();
            });
        }

        private void TabloyuDoldur()
        {
            var filtre = cmbFiltre.SelectedItem as DurumSecenegi;
            string aranan = txtArama.Text.Trim();
            var sonuclar = kayitlar.Where(emir =>
                (filtre == null || !filtre.Durum.HasValue || emir.Durum == filtre.Durum.Value) &&
                (Turkce.CompareInfo.IndexOf(emir.Musteri.AdSoyad, aranan, CompareOptions.IgnoreCase) >= 0 ||
                 emir.Cihaz.SeriNo.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            List<Cihaz> cihazlar = sonuclar.Select(emir => emir.Cihaz).ToList();
            var satirlar = new List<TakipSatiri>();
            for (int i = 0; i < sonuclar.Count; i++)
            {
                IsEmri emir = sonuclar[i];
                satirlar.Add(new TakipSatiri
                {
                    Emir = emir, No = emir.Id, Musteri = emir.Musteri.AdSoyad,
                    Cihaz = cihazlar[i].BilgiGetir(), SeriNo = emir.Cihaz.SeriNo,
                    Personel = emir.Personel.AdSoyad, Durum = DurumMetni.Getir(emir.Durum),
                    Teslim = emir.TeslimTarihi.ToString("dd.MM.yyyy"),
                    Ucret = emir.TahminiUcret.ToString("N2", Turkce) + " TL"
                });
            }

            listeYukleniyor = true;
            try
            {
                dgvIsEmirleri.DataSource = satirlar;
                dgvIsEmirleri.ClearSelection();
            }
            finally
            {
                listeYukleniyor = false;
            }
            lblListeOzeti.Text = sonuclar.Count + " / " + kayitlar.Count + " iş emri gösteriliyor";
            EditoruAyarla(null);
        }

        private void SecimiGoster()
        {
            if (listeYukleniyor)
                return;
            var satir = dgvIsEmirleri.SelectedRows.Count == 0
                ? null : dgvIsEmirleri.SelectedRows[0].DataBoundItem as TakipSatiri;
            if (satir != null && satir.Emir == secilenEmir)
                return;
            lblSonuc.Text = "";
            EditoruAyarla(satir == null ? null : satir.Emir);
        }

        private void EditoruAyarla(IsEmri emir)
        {
            secilenEmir = emir;
            bool secili = emir != null;
            cmbYeniDurum.Enabled = secili;
            txtYapilanIslem.Enabled = secili;
            btnGuncelle.Enabled = secili;
            btnGuncelle.BackColor = secili ? Mavi : Color.FromArgb(222, 232, 248);
            cmbYeniDurum.SelectedIndex = secili ? (int)emir.Durum - 1 : -1;
            txtYapilanIslem.Text = secili ? emir.YapilanIslem : "";
            lblSecim.Text = secili ? "İş emri #" + emir.Id + " • " + emir.Musteri.AdSoyad : "Bir iş emri seçin";
            lblAriza.Text = secili ? "Arıza: " + emir.ArizaAciklamasi : "";
            var bakim = secili ? emir.Cihaz as IBakimYapilabilir : null;
            lblBakim.Text = bakim == null ? "" : "Bakım önerisi: " + bakim.BakimKontroluGetir();
            lblAriza.AutoEllipsis = true;
        }

        private void DurumGuncelle()
        {
            if (secilenEmir == null)
                return;
            var secenek = (DurumSecenegi)cmbYeniDurum.SelectedItem;
            veritabani.DurumGuncelle(secilenEmir, secenek.Durum.Value, txtYapilanIslem.Text);
            ListeyiYenile();
            lblSonuc.Text = "İş emri güncellendi.";
        }

        public sealed class TakipSatiri
        {
            internal IsEmri Emir { get; set; }
            public int No { get; set; }
            public string Musteri { get; set; }
            public string Cihaz { get; set; }
            public string SeriNo { get; set; }
            public string Personel { get; set; }
            public string Durum { get; set; }
            public string Teslim { get; set; }
            public string Ucret { get; set; }
        }
    }
}
