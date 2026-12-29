namespace EtkinlikBiletYonetimi.Formlar
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            btnEtkinlikler = new Button();
            btnMekanlar = new Button();
            btnBiletSatis = new Button();
            btnGirisKontrol = new Button();
            btnRapor = new Button();
            btnKatilimci = new Button();
            btnCikti = new Button();
            btnYedek = new Button();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.Location = new Point(30, 25);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(320, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Etkinlik ve Bilet Yönetimi";
            //
            // lblAltBaslik
            //
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(33, 65);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(300, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Konser · Tiyatro · Seminer · Sinema";
            //
            // btnEtkinlikler
            //
            btnEtkinlikler.Location = new Point(30, 110);
            btnEtkinlikler.Name = "btnEtkinlikler";
            btnEtkinlikler.Size = new Size(190, 50);
            btnEtkinlikler.TabIndex = 2;
            btnEtkinlikler.Text = "Etkinlikler";
            btnEtkinlikler.UseVisualStyleBackColor = true;
            //
            // btnMekanlar
            //
            btnMekanlar.Location = new Point(240, 110);
            btnMekanlar.Name = "btnMekanlar";
            btnMekanlar.Size = new Size(190, 50);
            btnMekanlar.TabIndex = 3;
            btnMekanlar.Text = "Mekânlar";
            btnMekanlar.UseVisualStyleBackColor = true;
            //
            // btnBiletSatis
            //
            btnBiletSatis.Location = new Point(30, 175);
            btnBiletSatis.Name = "btnBiletSatis";
            btnBiletSatis.Size = new Size(190, 50);
            btnBiletSatis.TabIndex = 4;
            btnBiletSatis.Text = "Bilet Satışı";
            btnBiletSatis.UseVisualStyleBackColor = true;
            //
            // btnGirisKontrol
            //
            btnGirisKontrol.Location = new Point(240, 175);
            btnGirisKontrol.Name = "btnGirisKontrol";
            btnGirisKontrol.Size = new Size(190, 50);
            btnGirisKontrol.TabIndex = 5;
            btnGirisKontrol.Text = "Giriş Kontrolü";
            btnGirisKontrol.UseVisualStyleBackColor = true;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 375);
            btnRapor.Text = "Raporlar";
            btnRapor.Location = new Point(30, 240);
            btnRapor.Size = new Size(190, 50);
            btnKatilimci.Text = "Katılımcı Ekle";
            btnKatilimci.Location = new Point(240, 240);
            btnKatilimci.Size = new Size(190, 50);
            btnCikti.Text = "Bilet Çıktısı";
            btnCikti.Location = new Point(30, 305);
            btnCikti.Size = new Size(190, 50);
            Controls.Add(btnRapor);
            Controls.Add(btnKatilimci);
            btnYedek.Text = "Veritabanını Yedekle";
            btnYedek.Location = new Point(240, 305);
            btnYedek.Size = new Size(190, 50);
            Controls.Add(btnYedek);
            Controls.Add(btnCikti);
            Controls.Add(btnGirisKontrol);
            Controls.Add(btnBiletSatis);
            Controls.Add(btnMekanlar);
            Controls.Add(btnEtkinlikler);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Etkinlik ve Bilet Yönetimi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnEtkinlikler;
        private Button btnMekanlar;
        private Button btnBiletSatis;
        private Button btnGirisKontrol;
        private Button btnRapor;
        private Button btnKatilimci;
        private Button btnCikti;
        private Button btnYedek;
    }
}
