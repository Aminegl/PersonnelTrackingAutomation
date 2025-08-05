namespace PersonelTakipSistemii
{
    partial class frmGiris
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
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.pbCikis = new System.Windows.Forms.PictureBox();
            this.pbKullaniciGoster = new System.Windows.Forms.PictureBox();
            this.pbSifreGoster = new System.Windows.Forms.PictureBox();
            this.lblbaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbCikis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbKullaniciGoster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSifreGoster)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(519, 216);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(171, 22);
            this.txtKullaniciAdi.TabIndex = 2;
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.BackColor = System.Drawing.Color.Transparent;
            this.lblRol.Location = new System.Drawing.Point(437, 299);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(31, 16);
            this.lblRol.TabIndex = 3;
            this.lblRol.Text = "Rol:";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(519, 253);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(171, 22);
            this.txtSifre.TabIndex = 4;
            // 
            // cmbRol
            // 
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Items.AddRange(new object[] {
            "Personel",
            "Yönetici"});
            this.cmbRol.Location = new System.Drawing.Point(519, 296);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(171, 24);
            this.cmbRol.TabIndex = 5;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.White;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGiris.ForeColor = System.Drawing.Color.Black;
            this.btnGiris.Location = new System.Drawing.Point(519, 398);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(147, 50);
            this.btnGiris.TabIndex = 6;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // btnKayitOl
            // 
            this.btnKayitOl.BackColor = System.Drawing.Color.White;
            this.btnKayitOl.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKayitOl.ForeColor = System.Drawing.Color.Black;
            this.btnKayitOl.Location = new System.Drawing.Point(124, 398);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(146, 50);
            this.btnKayitOl.TabIndex = 7;
            this.btnKayitOl.Text = "Kayıt Ol";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click_1);
            // 
            // pbCikis
            // 
            this.pbCikis.BackColor = System.Drawing.Color.Transparent;
            this.pbCikis.Image = global::PersonelTakipSistemii.Properties.Resources.cikis;
            this.pbCikis.Location = new System.Drawing.Point(738, 12);
            this.pbCikis.Name = "pbCikis";
            this.pbCikis.Size = new System.Drawing.Size(27, 33);
            this.pbCikis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCikis.TabIndex = 0;
            this.pbCikis.TabStop = false;
            this.pbCikis.Click += new System.EventHandler(this.pbCikis_Click_1);
            // 
            // pbKullaniciGoster
            // 
            this.pbKullaniciGoster.BackColor = System.Drawing.Color.Transparent;
            this.pbKullaniciGoster.Image = global::PersonelTakipSistemii.Properties.Resources.user;
            this.pbKullaniciGoster.Location = new System.Drawing.Point(438, 214);
            this.pbKullaniciGoster.Name = "pbKullaniciGoster";
            this.pbKullaniciGoster.Size = new System.Drawing.Size(30, 33);
            this.pbKullaniciGoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbKullaniciGoster.TabIndex = 9;
            this.pbKullaniciGoster.TabStop = false;
            // 
            // pbSifreGoster
            // 
            this.pbSifreGoster.BackColor = System.Drawing.Color.Transparent;
            this.pbSifreGoster.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbSifreGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbSifreGoster.Image = global::PersonelTakipSistemii.Properties.Resources.eye_off;
            this.pbSifreGoster.Location = new System.Drawing.Point(436, 253);
            this.pbSifreGoster.Name = "pbSifreGoster";
            this.pbSifreGoster.Size = new System.Drawing.Size(30, 31);
            this.pbSifreGoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbSifreGoster.TabIndex = 8;
            this.pbSifreGoster.TabStop = false;
            this.pbSifreGoster.Click += new System.EventHandler(this.pbSifreGoster_Click);
            // 
            // lblbaslik
            // 
            this.lblbaslik.AutoSize = true;
            this.lblbaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblbaslik.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblbaslik.ForeColor = System.Drawing.Color.White;
            this.lblbaslik.Location = new System.Drawing.Point(398, 79);
            this.lblbaslik.Name = "lblbaslik";
            this.lblbaslik.Size = new System.Drawing.Size(364, 45);
            this.lblbaslik.TabIndex = 10;
            this.lblbaslik.Text = "Personel Takip Sistemi";
            // 
            // frmGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.girisformu;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(777, 482);
            this.Controls.Add(this.lblbaslik);
            this.Controls.Add(this.pbCikis);
            this.Controls.Add(this.pbKullaniciGoster);
            this.Controls.Add(this.pbSifreGoster);
            this.Controls.Add(this.btnKayitOl);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.cmbRol);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.txtKullaniciAdi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Personel Takip Sistemi - Giriş";
            this.Load += new System.EventHandler(this.frmGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbCikis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbKullaniciGoster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSifreGoster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.PictureBox pbSifreGoster;
        private System.Windows.Forms.PictureBox pbKullaniciGoster;
        private System.Windows.Forms.PictureBox pbCikis;
        private System.Windows.Forms.Label lblbaslik;
    }
}

