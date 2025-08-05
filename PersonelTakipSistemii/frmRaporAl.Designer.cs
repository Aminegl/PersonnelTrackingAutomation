namespace PersonelTakipSistemii
{
    partial class frmRaporAl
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
            this.dgvPersonelRapor = new System.Windows.Forms.DataGridView();
            this.btnExcelAktar = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnGeri = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonelRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPersonelRapor
            // 
            this.dgvPersonelRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonelRapor.Location = new System.Drawing.Point(24, 31);
            this.dgvPersonelRapor.Name = "dgvPersonelRapor";
            this.dgvPersonelRapor.RowHeadersWidth = 51;
            this.dgvPersonelRapor.RowTemplate.Height = 24;
            this.dgvPersonelRapor.Size = new System.Drawing.Size(551, 239);
            this.dgvPersonelRapor.TabIndex = 0;
            // 
            // btnExcelAktar
            // 
            this.btnExcelAktar.BackColor = System.Drawing.Color.White;
            this.btnExcelAktar.Image = global::PersonelTakipSistemii.Properties.Resources.indirdim;
            this.btnExcelAktar.Location = new System.Drawing.Point(449, 276);
            this.btnExcelAktar.Name = "btnExcelAktar";
            this.btnExcelAktar.Size = new System.Drawing.Size(126, 50);
            this.btnExcelAktar.TabIndex = 1;
            this.btnExcelAktar.UseVisualStyleBackColor = false;
            this.btnExcelAktar.Click += new System.EventHandler(this.btnExcelAktar_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.BackColor = System.Drawing.Color.Transparent;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBilgi.ForeColor = System.Drawing.Color.White;
            this.lblBilgi.Location = new System.Drawing.Point(36, 288);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(382, 23);
            this.lblBilgi.TabIndex = 2;
            this.lblBilgi.Text = "Personel Raporunu İndirmek için Butona Tıklayın";
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(449, 341);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(126, 47);
            this.btnGeri.TabIndex = 3;
            this.btnGeri.Text = "Geri Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // frmRaporAl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.yonetmenformu;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnExcelAktar);
            this.Controls.Add(this.dgvPersonelRapor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRaporAl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRaporAl";
            this.Load += new System.EventHandler(this.frmRaporAl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonelRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPersonelRapor;
        private System.Windows.Forms.Button btnExcelAktar;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnGeri;
    }
}