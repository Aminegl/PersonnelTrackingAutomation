namespace PersonelTakipSistemii
{
    partial class frmYoneticiPaneli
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.btnIzinOnay = new System.Windows.Forms.Button();
            this.btnMaasGuncelle = new System.Windows.Forms.Button();
            this.btnRaporAl = new System.Windows.Forms.Button();
            this.btnGrafik = new System.Windows.Forms.Button();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(300, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(199, 38);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yönetici Paneli";
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.BackColor = System.Drawing.Color.White;
            this.btnPersonelEkle.Image = global::PersonelTakipSistemii.Properties.Resources.personelekle;
            this.btnPersonelEkle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPersonelEkle.Location = new System.Drawing.Point(109, 385);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(179, 49);
            this.btnPersonelEkle.TabIndex = 1;
            this.btnPersonelEkle.Text = "Yeni Personel";
            this.btnPersonelEkle.UseVisualStyleBackColor = false;
            this.btnPersonelEkle.Click += new System.EventHandler(this.btnPersonelEkle_Click);
            // 
            // btnIzinOnay
            // 
            this.btnIzinOnay.BackColor = System.Drawing.Color.White;
            this.btnIzinOnay.Image = global::PersonelTakipSistemii.Properties.Resources.onaylıyorum;
            this.btnIzinOnay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIzinOnay.Location = new System.Drawing.Point(294, 385);
            this.btnIzinOnay.Name = "btnIzinOnay";
            this.btnIzinOnay.Size = new System.Drawing.Size(179, 49);
            this.btnIzinOnay.TabIndex = 2;
            this.btnIzinOnay.Text = "İzin Onay";
            this.btnIzinOnay.UseVisualStyleBackColor = false;
            this.btnIzinOnay.Click += new System.EventHandler(this.btnIzinOnay_Click);
            // 
            // btnMaasGuncelle
            // 
            this.btnMaasGuncelle.BackColor = System.Drawing.Color.White;
            this.btnMaasGuncelle.Image = global::PersonelTakipSistemii.Properties.Resources.para;
            this.btnMaasGuncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMaasGuncelle.Location = new System.Drawing.Point(492, 385);
            this.btnMaasGuncelle.Name = "btnMaasGuncelle";
            this.btnMaasGuncelle.Size = new System.Drawing.Size(179, 49);
            this.btnMaasGuncelle.TabIndex = 3;
            this.btnMaasGuncelle.Text = "Maaş Güncelle";
            this.btnMaasGuncelle.UseVisualStyleBackColor = false;
            this.btnMaasGuncelle.Click += new System.EventHandler(this.btnMaasGuncelle_Click);
            // 
            // btnRaporAl
            // 
            this.btnRaporAl.BackColor = System.Drawing.Color.White;
            this.btnRaporAl.Image = global::PersonelTakipSistemii.Properties.Resources.exel;
            this.btnRaporAl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporAl.Location = new System.Drawing.Point(294, 451);
            this.btnRaporAl.Name = "btnRaporAl";
            this.btnRaporAl.Size = new System.Drawing.Size(179, 49);
            this.btnRaporAl.TabIndex = 4;
            this.btnRaporAl.Text = "Excel Raporu";
            this.btnRaporAl.UseVisualStyleBackColor = false;
            this.btnRaporAl.Click += new System.EventHandler(this.btnRaporAl_Click);
            // 
            // btnGrafik
            // 
            this.btnGrafik.BackColor = System.Drawing.Color.White;
            this.btnGrafik.Image = global::PersonelTakipSistemii.Properties.Resources.grafikler;
            this.btnGrafik.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGrafik.Location = new System.Drawing.Point(109, 451);
            this.btnGrafik.Name = "btnGrafik";
            this.btnGrafik.Size = new System.Drawing.Size(179, 49);
            this.btnGrafik.TabIndex = 5;
            this.btnGrafik.Text = "Grafikler";
            this.btnGrafik.UseVisualStyleBackColor = false;
            this.btnGrafik.Click += new System.EventHandler(this.btnGrafik_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.BackColor = System.Drawing.Color.White;
            this.btnCikisYap.Image = global::PersonelTakipSistemii.Properties.Resources.gerile;
            this.btnCikisYap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikisYap.Location = new System.Drawing.Point(492, 452);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(179, 49);
            this.btnCikisYap.TabIndex = 8;
            this.btnCikisYap.Text = "Çıkış";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // dgvPersoneller
            // 
            this.dgvPersoneller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPersoneller.BackgroundColor = System.Drawing.Color.White;
            this.dgvPersoneller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersoneller.Location = new System.Drawing.Point(60, 68);
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.ReadOnly = true;
            this.dgvPersoneller.RowHeadersWidth = 51;
            this.dgvPersoneller.RowTemplate.Height = 24;
            this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersoneller.Size = new System.Drawing.Size(678, 278);
            this.dgvPersoneller.TabIndex = 9;
            this.dgvPersoneller.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPersoneller_CellContentClick);
            // 
            // frmYoneticiPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.yonetmen;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 514);
            this.Controls.Add(this.dgvPersoneller);
            this.Controls.Add(this.btnCikisYap);
            this.Controls.Add(this.btnGrafik);
            this.Controls.Add(this.btnRaporAl);
            this.Controls.Add(this.btnMaasGuncelle);
            this.Controls.Add(this.btnIzinOnay);
            this.Controls.Add(this.btnPersonelEkle);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmYoneticiPaneli";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmYoneticiPaneli";
            this.Load += new System.EventHandler(this.frmYoneticiPaneli_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.Button btnIzinOnay;
        private System.Windows.Forms.Button btnMaasGuncelle;
        private System.Windows.Forms.Button btnRaporAl;
        private System.Windows.Forms.Button btnGrafik;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.DataGridView dgvPersoneller;
    }
}