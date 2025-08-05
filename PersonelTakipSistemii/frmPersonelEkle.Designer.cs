namespace PersonelTakipSistemii
{
    partial class frmPersonelEkle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAdı = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.lblTc = new System.Windows.Forms.Label();
            this.mskTelefon = new System.Windows.Forms.MaskedTextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblMeil = new System.Windows.Forms.Label();
            this.rchAdres = new System.Windows.Forms.RichTextBox();
            this.lblpersonelAdres = new System.Windows.Forms.Label();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.lblbaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(150, 114);
            this.txtAd.MaxLength = 15;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(114, 22);
            this.txtAd.TabIndex = 0;
            // 
            // lblAdı
            // 
            this.lblAdı.AutoSize = true;
            this.lblAdı.BackColor = System.Drawing.Color.Transparent;
            this.lblAdı.ForeColor = System.Drawing.Color.White;
            this.lblAdı.Location = new System.Drawing.Point(28, 120);
            this.lblAdı.Name = "lblAdı";
            this.lblAdı.Size = new System.Drawing.Size(84, 16);
            this.lblAdı.TabIndex = 1;
            this.lblAdı.Text = "Personel Adı";
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.BackColor = System.Drawing.Color.Transparent;
            this.lblSoyad.ForeColor = System.Drawing.Color.White;
            this.lblSoyad.Location = new System.Drawing.Point(28, 160);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(107, 16);
            this.lblSoyad.TabIndex = 2;
            this.lblSoyad.Text = " Personel Soyad";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(150, 160);
            this.txtSoyad.MaxLength = 15;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(114, 22);
            this.txtSoyad.TabIndex = 3;
            // 
            // txtTc
            // 
            this.txtTc.Location = new System.Drawing.Point(150, 207);
            this.txtTc.MaxLength = 11;
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(114, 22);
            this.txtTc.TabIndex = 4;
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.BackColor = System.Drawing.Color.Transparent;
            this.lblTc.ForeColor = System.Drawing.Color.White;
            this.lblTc.Location = new System.Drawing.Point(28, 207);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(82, 16);
            this.lblTc.TabIndex = 5;
            this.lblTc.Text = "Personel TC";
            // 
            // mskTelefon
            // 
            this.mskTelefon.Location = new System.Drawing.Point(150, 258);
            this.mskTelefon.Mask = "(999) 000-0000";
            this.mskTelefon.Name = "mskTelefon";
            this.mskTelefon.Size = new System.Drawing.Size(114, 22);
            this.mskTelefon.TabIndex = 6;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefon.ForeColor = System.Drawing.Color.White;
            this.lblTelefon.Location = new System.Drawing.Point(28, 264);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(110, 16);
            this.lblTelefon.TabIndex = 7;
            this.lblTelefon.Text = "Personel Telefon";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(448, 114);
            this.txtEmail.MaxLength = 30;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(120, 22);
            this.txtEmail.TabIndex = 8;
            // 
            // lblMeil
            // 
            this.lblMeil.AutoSize = true;
            this.lblMeil.BackColor = System.Drawing.Color.Transparent;
            this.lblMeil.ForeColor = System.Drawing.Color.White;
            this.lblMeil.Location = new System.Drawing.Point(297, 114);
            this.lblMeil.Name = "lblMeil";
            this.lblMeil.Size = new System.Drawing.Size(101, 16);
            this.lblMeil.TabIndex = 9;
            this.lblMeil.Text = " Personel Email";
            // 
            // rchAdres
            // 
            this.rchAdres.Location = new System.Drawing.Point(448, 224);
            this.rchAdres.Name = "rchAdres";
            this.rchAdres.Size = new System.Drawing.Size(120, 56);
            this.rchAdres.TabIndex = 10;
            this.rchAdres.Text = "";
            // 
            // lblpersonelAdres
            // 
            this.lblpersonelAdres.AutoSize = true;
            this.lblpersonelAdres.BackColor = System.Drawing.Color.Transparent;
            this.lblpersonelAdres.ForeColor = System.Drawing.Color.White;
            this.lblpersonelAdres.Location = new System.Drawing.Point(297, 224);
            this.lblpersonelAdres.Name = "lblpersonelAdres";
            this.lblpersonelAdres.Size = new System.Drawing.Size(100, 16);
            this.lblpersonelAdres.TabIndex = 11;
            this.lblpersonelAdres.Text = "Personel Adres";
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(297, 166);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(133, 16);
            this.lblKullaniciAdi.TabIndex = 12;
            this.lblKullaniciAdi.Text = "Personel Kulanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(448, 166);
            this.txtKullaniciAdi.MaxLength = 15;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(120, 22);
            this.txtKullaniciAdi.TabIndex = 13;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.White;
            this.btnKaydet.ForeColor = System.Drawing.Color.Black;
            this.btnKaydet.Location = new System.Drawing.Point(90, 342);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(215, 46);
            this.btnKaydet.TabIndex = 14;
            this.btnKaydet.Text = "Personeli Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(330, 342);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(202, 46);
            this.btnIptal.TabIndex = 15;
            this.btnIptal.Text = "Geri Dön";
            this.btnIptal.UseVisualStyleBackColor = false;
            // 
            // lblbaslik
            // 
            this.lblbaslik.AutoSize = true;
            this.lblbaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblbaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblbaslik.Location = new System.Drawing.Point(199, 9);
            this.lblbaslik.Name = "lblbaslik";
            this.lblbaslik.Size = new System.Drawing.Size(199, 41);
            this.lblbaslik.TabIndex = 16;
            this.lblbaslik.Text = "Personel Ekle";
            // 
            // frmPersonelEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.yonetmenformu;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblbaslik);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.lblKullaniciAdi);
            this.Controls.Add(this.lblpersonelAdres);
            this.Controls.Add(this.rchAdres);
            this.Controls.Add(this.lblMeil);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.mskTelefon);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAdı);
            this.Controls.Add(this.txtAd);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmPersonelEkle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPersonelEkle";
            this.Load += new System.EventHandler(this.frmPersonelEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblAdı;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.MaskedTextBox mskTelefon;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblMeil;
        private System.Windows.Forms.RichTextBox rchAdres;
        private System.Windows.Forms.Label lblpersonelAdres;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Label lblbaslik;
    }
}