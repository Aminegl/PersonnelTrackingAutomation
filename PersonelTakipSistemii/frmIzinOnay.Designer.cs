namespace PersonelTakipSistemii
{
    partial class frmIzinOnay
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
            this.dgvIzinTalepleri = new System.Windows.Forms.DataGridView();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnReddet = new System.Windows.Forms.Button();
            this.btnGeri = new System.Windows.Forms.Button();
            this.lblYoneticiNotu = new System.Windows.Forms.Label();
            this.txtYoneticiNotu = new System.Windows.Forms.TextBox();
            this.btnNotuKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIzinTalepleri)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(276, 31);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(228, 31);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "İzin Taleplerini Yönet";
            // 
            // dgvIzinTalepleri
            // 
            this.dgvIzinTalepleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIzinTalepleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvIzinTalepleri.Location = new System.Drawing.Point(0, 0);
            this.dgvIzinTalepleri.Name = "dgvIzinTalepleri";
            this.dgvIzinTalepleri.ReadOnly = true;
            this.dgvIzinTalepleri.RowHeadersWidth = 51;
            this.dgvIzinTalepleri.RowTemplate.Height = 24;
            this.dgvIzinTalepleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIzinTalepleri.Size = new System.Drawing.Size(600, 242);
            this.dgvIzinTalepleri.TabIndex = 1;
            this.dgvIzinTalepleri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIzinTalepleri_CellContentClick);
            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.ForestGreen;
            this.btnOnayla.Location = new System.Drawing.Point(101, 317);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(166, 37);
            this.btnOnayla.TabIndex = 2;
            this.btnOnayla.Text = "✅ Onayla";
            this.btnOnayla.UseVisualStyleBackColor = false;
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);
            // 
            // btnReddet
            // 
            this.btnReddet.BackColor = System.Drawing.Color.Red;
            this.btnReddet.Location = new System.Drawing.Point(101, 360);
            this.btnReddet.Name = "btnReddet";
            this.btnReddet.Size = new System.Drawing.Size(166, 34);
            this.btnReddet.TabIndex = 3;
            this.btnReddet.Text = "❌ Reddet";
            this.btnReddet.UseVisualStyleBackColor = false;
            this.btnReddet.Click += new System.EventHandler(this.btnReddet_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(304, 360);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(163, 34);
            this.btnGeri.TabIndex = 4;
            this.btnGeri.Text = "← Geri Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // lblYoneticiNotu
            // 
            this.lblYoneticiNotu.AutoSize = true;
            this.lblYoneticiNotu.BackColor = System.Drawing.Color.Transparent;
            this.lblYoneticiNotu.Location = new System.Drawing.Point(149, 257);
            this.lblYoneticiNotu.Name = "lblYoneticiNotu";
            this.lblYoneticiNotu.Size = new System.Drawing.Size(89, 16);
            this.lblYoneticiNotu.TabIndex = 5;
            this.lblYoneticiNotu.Text = "Yönetici Notu:";
            // 
            // txtYoneticiNotu
            // 
            this.txtYoneticiNotu.Location = new System.Drawing.Point(255, 257);
            this.txtYoneticiNotu.Multiline = true;
            this.txtYoneticiNotu.Name = "txtYoneticiNotu";
            this.txtYoneticiNotu.Size = new System.Drawing.Size(179, 37);
            this.txtYoneticiNotu.TabIndex = 6;
            // 
            // btnNotuKaydet
            // 
            this.btnNotuKaydet.BackColor = System.Drawing.Color.White;
            this.btnNotuKaydet.Location = new System.Drawing.Point(304, 317);
            this.btnNotuKaydet.Name = "btnNotuKaydet";
            this.btnNotuKaydet.Size = new System.Drawing.Size(163, 37);
            this.btnNotuKaydet.TabIndex = 7;
            this.btnNotuKaydet.Text = " Notu Kaydet";
            this.btnNotuKaydet.UseVisualStyleBackColor = false;
            this.btnNotuKaydet.Click += new System.EventHandler(this.btnNotuKaydet_Click);
            // 
            // frmIzinOnay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.yonetmenformu;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.btnNotuKaydet);
            this.Controls.Add(this.txtYoneticiNotu);
            this.Controls.Add(this.lblYoneticiNotu);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.btnReddet);
            this.Controls.Add(this.btnOnayla);
            this.Controls.Add(this.dgvIzinTalepleri);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmIzinOnay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmIzinOnay";
            this.Load += new System.EventHandler(this.frmIzinOnay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIzinTalepleri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.DataGridView dgvIzinTalepleri;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnReddet;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Label lblYoneticiNotu;
        private System.Windows.Forms.TextBox txtYoneticiNotu;
        private System.Windows.Forms.Button btnNotuKaydet;
    }
}