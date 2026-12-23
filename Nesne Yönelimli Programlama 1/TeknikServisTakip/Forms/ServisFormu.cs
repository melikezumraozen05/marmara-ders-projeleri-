using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public class ServisFormu : Form
    {
        protected static readonly Color Zemin = Color.FromArgb(239, 244, 251);
        protected static readonly Color Yazi = Color.FromArgb(24, 40, 63);
        protected static readonly Color Ikincil = Color.FromArgb(66, 86, 109);
        protected static readonly Color Mavi = Color.FromArgb(29, 78, 184);

        protected ServisFormu()
        {
            BackColor = Zemin;
            ForeColor = Yazi;
            Font = new Font("Segoe UI", 10F);
        }

        protected void Baslik(string baslik, string aciklama)
        {
            Etiket(this, baslik, 28, 17, 700, 36, 20F, FontStyle.Bold);
            Etiket(this, aciklama, 29, 55, 850, 25).ForeColor = Ikincil;
        }

        protected static Label Etiket(Control hedef, string metin, int x, int y, int en, int boy,
                                     float punto = 10F, FontStyle stil = FontStyle.Regular)
        {
            var etiket = new Label { Text = metin, Font = new Font("Segoe UI", punto, stil) };
            etiket.SetBounds(x, y, en, boy);
            hedef.Controls.Add(etiket);
            return etiket;
        }

        protected static T Yerlestir<T>(Control hedef, T kontrol, int x, int y, int en, int boy) where T : Control
        {
            kontrol.SetBounds(x, y, en, boy);
            hedef.Controls.Add(kontrol);
            return kontrol;
        }

        protected static TextBox MetinKutusu(string ad, int maxUzunluk, bool cokSatir = false)
        {
            return new TextBox
            {
                Name = ad, MaxLength = maxUzunluk, Multiline = cokSatir, BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = cokSatir ? ScrollBars.Vertical : ScrollBars.None
            };
        }

        protected static Button Dugme(string ad, string metin, bool anaDugme = true)
        {
            var dugme = new Button
            {
                Name = ad, Text = metin, FlatStyle = FlatStyle.Flat,
                BackColor = anaDugme ? Mavi : Color.White, ForeColor = anaDugme ? Color.White : Mavi,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), UseVisualStyleBackColor = false
            };
            dugme.FlatAppearance.BorderColor = Mavi;
            return dugme;
        }

        protected static ComboBox SecimKutusu(string ad)
        {
            return new ComboBox { Name = ad, DropDownStyle = ComboBoxStyle.DropDownList };
        }

        protected static void DurumlariDoldur(ComboBox kutu, bool tumuEkle = false)
        {
            var secenekler = Enum.GetValues(typeof(IsEmriDurumu)).Cast<IsEmriDurumu>()
                .Select(durum => new DurumSecenegi { Durum = durum, Metin = DurumMetni.Getir(durum) }).ToList();
            if (tumuEkle)
                secenekler.Insert(0, new DurumSecenegi { Metin = "Tüm durumlar" });
            kutu.DisplayMember = nameof(DurumSecenegi.Metin);
            kutu.ValueMember = nameof(DurumSecenegi.Durum);
            kutu.DataSource = secenekler;
        }

        protected sealed class DurumSecenegi
        {
            public IsEmriDurumu? Durum { get; set; }
            public string Metin { get; set; }
        }

        protected static DataGridView Tablo(string ad)
        {
            var tablo = new DataGridView
            {
                Name = ad, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, MultiSelect = false, RowHeadersVisible = false,
                AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38, GridColor = Color.FromArgb(220, 229, 241)
            };
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(223, 234, 249);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Yazi;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tablo.DefaultCellStyle.ForeColor = Yazi;
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(208, 225, 252);
            tablo.DefaultCellStyle.SelectionForeColor = Yazi;
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
            tablo.RowTemplate.Height = 34;
            return tablo;
        }

        protected static void SutunEkle(DataGridView tablo, string ozellik, string baslik, float agirlik)
        {
            tablo.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "col" + ozellik, DataPropertyName = ozellik, HeaderText = baslik,
                FillWeight = agirlik, SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        protected void IslemYap(Action islem)
        {
            try
            {
                islem();
            }
            catch (ArgumentException hata) { Uyari(hata.Message); }
            catch (InvalidOperationException hata) { Uyari(hata.Message); }
            catch (DbException hata)
            {
                Debug.WriteLine(hata);
                Uyari("Veritabanı işlemi tamamlanamadı. Uygulamayı yeniden açıp tekrar deneyin.");
            }
            catch (IOException hata)
            {
                Debug.WriteLine(hata);
                Uyari("Veritabanı dosyasına erişilemedi.");
            }
        }

        protected void Uyari(string mesaj)
        {
            MessageBox.Show(this, mesaj, "Teknik Servis Takip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
