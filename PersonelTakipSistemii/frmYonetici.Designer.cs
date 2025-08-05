namespace PersonelTakipSistemii
{
    partial class frmYonetici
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
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.btnIzinOnay = new System.Windows.Forms.Button();
            this.btnMaasGuncelle = new System.Windows.Forms.Button();
            this.btnRaporAl = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(320, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(162, 31);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yönetici Paneli";
            // 
            // dgvPersoneller
            // 
            this.dgvPersoneller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersoneller.Location = new System.Drawing.Point(180, 96);
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.RowHeadersWidth = 51;
            this.dgvPersoneller.RowTemplate.Height = 24;
            this.dgvPersoneller.Size = new System.Drawing.Size(585, 327);
            this.dgvPersoneller.TabIndex = 1;
            this.dgvPersoneller.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPersoneller_CellContentClick);
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.Location = new System.Drawing.Point(12, 50);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(148, 42);
            this.btnPersonelEkle.TabIndex = 2;
            this.btnPersonelEkle.Text = "Personel Ekle";
            this.btnPersonelEkle.UseVisualStyleBackColor = true;
            // 
            // btnIzinOnay
            // 
            this.btnIzinOnay.Location = new System.Drawing.Point(12, 185);
            this.btnIzinOnay.Name = "btnIzinOnay";
            this.btnIzinOnay.Size = new System.Drawing.Size(148, 42);
            this.btnIzinOnay.TabIndex = 3;
            this.btnIzinOnay.Text = "İzin Taleplerini Onayla";
            this.btnIzinOnay.UseVisualStyleBackColor = true;
            // 
            // btnMaasGuncelle
            // 
            this.btnMaasGuncelle.Location = new System.Drawing.Point(12, 252);
            this.btnMaasGuncelle.Name = "btnMaasGuncelle";
            this.btnMaasGuncelle.Size = new System.Drawing.Size(148, 42);
            this.btnMaasGuncelle.TabIndex = 4;
            this.btnMaasGuncelle.Text = "Maaş Güncelle";
            this.btnMaasGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnRaporAl
            // 
            this.btnRaporAl.Location = new System.Drawing.Point(12, 111);
            this.btnRaporAl.Name = "btnRaporAl";
            this.btnRaporAl.Size = new System.Drawing.Size(148, 42);
            this.btnRaporAl.TabIndex = 5;
            this.btnRaporAl.Text = "Rapor Oluştur";
            this.btnRaporAl.UseVisualStyleBackColor = true;
            this.btnRaporAl.Click += new System.EventHandler(this.btnRaporAl_Click);
            // 
            // frmYonetici
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRaporAl);
            this.Controls.Add(this.btnMaasGuncelle);
            this.Controls.Add(this.btnIzinOnay);
            this.Controls.Add(this.btnPersonelEkle);
            this.Controls.Add(this.dgvPersoneller);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmYonetici";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmYonetici";
            this.Load += new System.EventHandler(this.frmYonetici_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.DataGridView dgvPersoneller;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.Button btnIzinOnay;
        private System.Windows.Forms.Button btnMaasGuncelle;
        private System.Windows.Forms.Button btnRaporAl;

    }
}