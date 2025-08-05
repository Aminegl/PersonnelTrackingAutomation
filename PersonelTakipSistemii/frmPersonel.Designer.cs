namespace PersonelTakipSistemii
{
    partial class frmPersonel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPersonel));
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblDepartman = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtDepartman = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnSifreDegistir = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnTaleplerim = new System.Windows.Forms.Button();
            this.btnIzinTalebi = new System.Windows.Forms.Button();
            this.btnBilgiGuncelle = new System.Windows.Forms.Button();
            this.txtTCKimlikNo = new System.Windows.Forms.TextBox();
            this.lblTc = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.lblMaas = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.dtpIseGirisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDogum = new System.Windows.Forms.Label();
            this.lblIs = new System.Windows.Forms.Label();
            this.btnMenuToggle = new System.Windows.Forms.Button();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblBaslik.Location = new System.Drawing.Point(339, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(254, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Personel Paneli";
            // 
            // lblDepartman
            // 
            this.lblDepartman.AutoSize = true;
            this.lblDepartman.BackColor = System.Drawing.Color.Transparent;
            this.lblDepartman.ForeColor = System.Drawing.Color.Black;
            this.lblDepartman.Location = new System.Drawing.Point(259, 197);
            this.lblDepartman.Name = "lblDepartman";
            this.lblDepartman.Size = new System.Drawing.Size(77, 16);
            this.lblDepartman.TabIndex = 1;
            this.lblDepartman.Text = "Departman:";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.BackColor = System.Drawing.Color.Transparent;
            this.lblAdSoyad.ForeColor = System.Drawing.Color.Black;
            this.lblAdSoyad.Location = new System.Drawing.Point(259, 133);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(70, 16);
            this.lblAdSoyad.TabIndex = 2;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // txtDepartman
            // 
            this.txtDepartman.Location = new System.Drawing.Point(375, 197);
            this.txtDepartman.Name = "txtDepartman";
            this.txtDepartman.ReadOnly = true;
            this.txtDepartman.Size = new System.Drawing.Size(133, 22);
            this.txtDepartman.TabIndex = 3;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(375, 133);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.ReadOnly = true;
            this.txtAdSoyad.Size = new System.Drawing.Size(133, 22);
            this.txtAdSoyad.TabIndex = 8;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.BackColor = System.Drawing.Color.Transparent;
            this.lblHosgeldin.Font = new System.Drawing.Font("Adobe Heiti Std R", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblHosgeldin.ForeColor = System.Drawing.Color.Black;
            this.lblHosgeldin.Location = new System.Drawing.Point(359, 59);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(24, 21);
            this.lblHosgeldin.TabIndex = 9;
            this.lblHosgeldin.Text = "\"\"";
            this.lblHosgeldin.Click += new System.EventHandler(this.lblHosgeldin_Click);
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnlMenu.Controls.Add(this.btnSifreDegistir);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnTaleplerim);
            this.pnlMenu.Controls.Add(this.btnIzinTalebi);
            this.pnlMenu.Controls.Add(this.btnBilgiGuncelle);
            this.pnlMenu.Location = new System.Drawing.Point(0, 40);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(236, 420);
            this.pnlMenu.TabIndex = 10;
            this.pnlMenu.Visible = false;
            // 
            // btnSifreDegistir
            // 
            this.btnSifreDegistir.BackColor = System.Drawing.Color.White;
            this.btnSifreDegistir.ForeColor = System.Drawing.Color.Black;
            this.btnSifreDegistir.Image = global::PersonelTakipSistemii.Properties.Resources.guncelle;
            this.btnSifreDegistir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSifreDegistir.Location = new System.Drawing.Point(10, 124);
            this.btnSifreDegistir.Margin = new System.Windows.Forms.Padding(10);
            this.btnSifreDegistir.Name = "btnSifreDegistir";
            this.btnSifreDegistir.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnSifreDegistir.Size = new System.Drawing.Size(215, 55);
            this.btnSifreDegistir.TabIndex = 12;
            this.btnSifreDegistir.Text = "Şifre Değiştir";
            this.btnSifreDegistir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSifreDegistir.UseVisualStyleBackColor = false;
            this.btnSifreDegistir.Click += new System.EventHandler(this.btnSifreDegistir_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.White;
            this.btnCikis.ForeColor = System.Drawing.Color.Black;
            this.btnCikis.Image = ((System.Drawing.Image)(resources.GetObject("btnCikis.Image")));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Location = new System.Drawing.Point(10, 325);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(10);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnCikis.Size = new System.Drawing.Size(215, 55);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnTaleplerim
            // 
            this.btnTaleplerim.BackColor = System.Drawing.Color.White;
            this.btnTaleplerim.ForeColor = System.Drawing.Color.Black;
            this.btnTaleplerim.Image = global::PersonelTakipSistemii.Properties.Resources.talepGoruntule__2_;
            this.btnTaleplerim.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTaleplerim.Location = new System.Drawing.Point(10, 258);
            this.btnTaleplerim.Margin = new System.Windows.Forms.Padding(10);
            this.btnTaleplerim.Name = "btnTaleplerim";
            this.btnTaleplerim.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnTaleplerim.Size = new System.Drawing.Size(215, 55);
            this.btnTaleplerim.TabIndex = 6;
            this.btnTaleplerim.Text = "Taleplerimi Görüntüle";
            this.btnTaleplerim.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTaleplerim.UseVisualStyleBackColor = false;
            this.btnTaleplerim.Click += new System.EventHandler(this.btnTaleplerim_Click);
            // 
            // btnIzinTalebi
            // 
            this.btnIzinTalebi.BackColor = System.Drawing.Color.White;
            this.btnIzinTalebi.ForeColor = System.Drawing.Color.Black;
            this.btnIzinTalebi.Image = global::PersonelTakipSistemii.Properties.Resources.talep;
            this.btnIzinTalebi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIzinTalebi.Location = new System.Drawing.Point(10, 191);
            this.btnIzinTalebi.Margin = new System.Windows.Forms.Padding(10);
            this.btnIzinTalebi.Name = "btnIzinTalebi";
            this.btnIzinTalebi.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnIzinTalebi.Size = new System.Drawing.Size(215, 55);
            this.btnIzinTalebi.TabIndex = 5;
            this.btnIzinTalebi.Text = "İzin Talebi Oluştur";
            this.btnIzinTalebi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnIzinTalebi.UseVisualStyleBackColor = false;
            this.btnIzinTalebi.Click += new System.EventHandler(this.btnIzinTalebi_Click);
            // 
            // btnBilgiGuncelle
            // 
            this.btnBilgiGuncelle.BackColor = System.Drawing.Color.White;
            this.btnBilgiGuncelle.ForeColor = System.Drawing.Color.Black;
            this.btnBilgiGuncelle.Image = global::PersonelTakipSistemii.Properties.Resources.Bilgi;
            this.btnBilgiGuncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBilgiGuncelle.Location = new System.Drawing.Point(10, 49);
            this.btnBilgiGuncelle.Margin = new System.Windows.Forms.Padding(10);
            this.btnBilgiGuncelle.Name = "btnBilgiGuncelle";
            this.btnBilgiGuncelle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnBilgiGuncelle.Size = new System.Drawing.Size(215, 55);
            this.btnBilgiGuncelle.TabIndex = 4;
            this.btnBilgiGuncelle.Text = "Bilgilerimi Güncelle";
            this.btnBilgiGuncelle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBilgiGuncelle.UseVisualStyleBackColor = false;
            this.btnBilgiGuncelle.Click += new System.EventHandler(this.btnBilgiGuncelle_Click);
            // 
            // txtTCKimlikNo
            // 
            this.txtTCKimlikNo.Location = new System.Drawing.Point(375, 264);
            this.txtTCKimlikNo.MaxLength = 11;
            this.txtTCKimlikNo.Name = "txtTCKimlikNo";
            this.txtTCKimlikNo.ReadOnly = true;
            this.txtTCKimlikNo.Size = new System.Drawing.Size(133, 22);
            this.txtTCKimlikNo.TabIndex = 11;
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.BackColor = System.Drawing.Color.Transparent;
            this.lblTc.ForeColor = System.Drawing.Color.Black;
            this.lblTc.Location = new System.Drawing.Point(259, 264);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(84, 16);
            this.lblTc.TabIndex = 12;
            this.lblTc.Text = "TC Kimlik No";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(375, 314);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.ReadOnly = true;
            this.txtTelefon.Size = new System.Drawing.Size(133, 22);
            this.txtTelefon.TabIndex = 13;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(642, 314);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(133, 22);
            this.txtEmail.TabIndex = 14;
            // 
            // lblTel
            // 
            this.lblTel.AutoSize = true;
            this.lblTel.BackColor = System.Drawing.Color.Transparent;
            this.lblTel.ForeColor = System.Drawing.Color.Black;
            this.lblTel.Location = new System.Drawing.Point(259, 314);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(53, 16);
            this.lblTel.TabIndex = 15;
            this.lblTel.Text = "Telefon";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.ForeColor = System.Drawing.Color.Black;
            this.lblEmail.Location = new System.Drawing.Point(526, 320);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 16);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email";
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(638, 116);
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.ReadOnly = true;
            this.txtAdres.Size = new System.Drawing.Size(133, 39);
            this.txtAdres.TabIndex = 17;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.BackColor = System.Drawing.Color.Transparent;
            this.lblAdres.ForeColor = System.Drawing.Color.Black;
            this.lblAdres.Location = new System.Drawing.Point(522, 128);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(43, 16);
            this.lblAdres.TabIndex = 18;
            this.lblAdres.Text = "Adres";
            // 
            // txtMaas
            // 
            this.txtMaas.Location = new System.Drawing.Point(642, 177);
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.ReadOnly = true;
            this.txtMaas.Size = new System.Drawing.Size(133, 22);
            this.txtMaas.TabIndex = 19;
            // 
            // lblMaas
            // 
            this.lblMaas.AutoSize = true;
            this.lblMaas.BackColor = System.Drawing.Color.Transparent;
            this.lblMaas.ForeColor = System.Drawing.Color.Black;
            this.lblMaas.Location = new System.Drawing.Point(526, 177);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(41, 16);
            this.lblMaas.TabIndex = 20;
            this.lblMaas.Text = "Maaş";
            // 
            // dtpDogumTarihi
            // 
            this.dtpDogumTarihi.Enabled = false;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(642, 227);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(129, 22);
            this.dtpDogumTarihi.TabIndex = 21;
            // 
            // dtpIseGirisTarihi
            // 
            this.dtpIseGirisTarihi.Enabled = false;
            this.dtpIseGirisTarihi.Location = new System.Drawing.Point(642, 275);
            this.dtpIseGirisTarihi.Name = "dtpIseGirisTarihi";
            this.dtpIseGirisTarihi.Size = new System.Drawing.Size(133, 22);
            this.dtpIseGirisTarihi.TabIndex = 22;
            // 
            // lblDogum
            // 
            this.lblDogum.AutoSize = true;
            this.lblDogum.BackColor = System.Drawing.Color.Transparent;
            this.lblDogum.ForeColor = System.Drawing.Color.Black;
            this.lblDogum.Location = new System.Drawing.Point(526, 227);
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.Size = new System.Drawing.Size(88, 16);
            this.lblDogum.TabIndex = 23;
            this.lblDogum.Text = "Doğum Tarihi";
            // 
            // lblIs
            // 
            this.lblIs.AutoSize = true;
            this.lblIs.BackColor = System.Drawing.Color.Transparent;
            this.lblIs.ForeColor = System.Drawing.Color.Black;
            this.lblIs.Location = new System.Drawing.Point(526, 275);
            this.lblIs.Name = "lblIs";
            this.lblIs.Size = new System.Drawing.Size(92, 16);
            this.lblIs.TabIndex = 24;
            this.lblIs.Text = "İşe Giriş Tarihi";
            // 
            // btnMenuToggle
            // 
            this.btnMenuToggle.BackColor = System.Drawing.Color.Transparent;
            this.btnMenuToggle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMenuToggle.FlatAppearance.BorderSize = 0;
            this.btnMenuToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuToggle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMenuToggle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnMenuToggle.Image = ((System.Drawing.Image)(resources.GetObject("btnMenuToggle.Image")));
            this.btnMenuToggle.Location = new System.Drawing.Point(0, 1);
            this.btnMenuToggle.Name = "btnMenuToggle";
            this.btnMenuToggle.Size = new System.Drawing.Size(40, 40);
            this.btnMenuToggle.TabIndex = 11;
            this.btnMenuToggle.UseVisualStyleBackColor = false;
            this.btnMenuToggle.Click += new System.EventHandler(this.btnMenuToggle_Click);
            // 
            // frmPersonel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.personell;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblIs);
            this.Controls.Add(this.btnMenuToggle);
            this.Controls.Add(this.lblDogum);
            this.Controls.Add(this.dtpIseGirisTarihi);
            this.Controls.Add(this.dtpDogumTarihi);
            this.Controls.Add(this.lblMaas);
            this.Controls.Add(this.txtMaas);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.txtTCKimlikNo);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.txtDepartman);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.lblDepartman);
            this.Controls.Add(this.lblBaslik);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPersonel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPersonel";
            this.Load += new System.EventHandler(this.frmPersonel_Load);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblDepartman;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtDepartman;
        private System.Windows.Forms.Button btnBilgiGuncelle;
        private System.Windows.Forms.Button btnIzinTalebi;
        private System.Windows.Forms.Button btnTaleplerim;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnMenuToggle;
        private System.Windows.Forms.Button btnSifreDegistir;
        private System.Windows.Forms.TextBox txtTCKimlikNo;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpIseGirisTarihi;
        private System.Windows.Forms.Label lblDogum;
        private System.Windows.Forms.Label lblIs;
    }
}