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
            lblAltBaslik.Text = "Konser · Tiyatro · Seminer";
            //
            // btnEtkinlikler
            //
            btnEtkinlikler.Enabled = false;
            btnEtkinlikler.Location = new Point(30, 110);
            btnEtkinlikler.Name = "btnEtkinlikler";
            btnEtkinlikler.Size = new Size(190, 50);
            btnEtkinlikler.TabIndex = 2;
            btnEtkinlikler.Text = "Etkinlikler (Hafta 2)";
            btnEtkinlikler.UseVisualStyleBackColor = true;
            //
            // btnMekanlar
            //
            btnMekanlar.Enabled = false;
            btnMekanlar.Location = new Point(240, 110);
            btnMekanlar.Name = "btnMekanlar";
            btnMekanlar.Size = new Size(190, 50);
            btnMekanlar.TabIndex = 3;
            btnMekanlar.Text = "Mekanlar (Hafta 2)";
            btnMekanlar.UseVisualStyleBackColor = true;
            //
            // btnBiletSatis
            //
            btnBiletSatis.Enabled = false;
            btnBiletSatis.Location = new Point(30, 175);
            btnBiletSatis.Name = "btnBiletSatis";
            btnBiletSatis.Size = new Size(190, 50);
            btnBiletSatis.TabIndex = 4;
            btnBiletSatis.Text = "Bilet Satış (Hafta 3)";
            btnBiletSatis.UseVisualStyleBackColor = true;
            //
            // btnGirisKontrol
            //
            btnGirisKontrol.Enabled = false;
            btnGirisKontrol.Location = new Point(240, 175);
            btnGirisKontrol.Name = "btnGirisKontrol";
            btnGirisKontrol.Size = new Size(190, 50);
            btnGirisKontrol.TabIndex = 5;
            btnGirisKontrol.Text = "Giriş Kontrol (Hafta 4)";
            btnGirisKontrol.UseVisualStyleBackColor = true;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 260);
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
    }
}
