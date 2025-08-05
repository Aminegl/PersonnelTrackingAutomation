namespace PersonelTakipSistemii
{
    partial class frmTalepGoruntule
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
            this.dgvTalepler = new System.Windows.Forms.DataGridView();
            this.dtpFiltreBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpFiltreBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTarihAraligi = new System.Windows.Forms.Label();
            this.btnTumTalepler = new System.Windows.Forms.Button();
            this.lblBilgiMesaji = new System.Windows.Forms.Label();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.pbGeriDon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTalepler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTalepler
            // 
            this.dgvTalepler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTalepler.Location = new System.Drawing.Point(12, 153);
            this.dgvTalepler.Name = "dgvTalepler";
            this.dgvTalepler.RowHeadersWidth = 51;
            this.dgvTalepler.RowTemplate.Height = 24;
            this.dgvTalepler.Size = new System.Drawing.Size(561, 221);
            this.dgvTalepler.TabIndex = 1;
            // 
            // dtpFiltreBaslangic
            // 
            this.dtpFiltreBaslangic.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpFiltreBaslangic.Location = new System.Drawing.Point(197, 48);
            this.dtpFiltreBaslangic.Name = "dtpFiltreBaslangic";
            this.dtpFiltreBaslangic.Size = new System.Drawing.Size(200, 22);
            this.dtpFiltreBaslangic.TabIndex = 2;
            // 
            // dtpFiltreBitis
            // 
            this.dtpFiltreBitis.Location = new System.Drawing.Point(197, 76);
            this.dtpFiltreBitis.Name = "dtpFiltreBitis";
            this.dtpFiltreBitis.Size = new System.Drawing.Size(190, 22);
            this.dtpFiltreBitis.TabIndex = 3;
            this.dtpFiltreBitis.ValueChanged += new System.EventHandler(this.dtpFiltreBitis_ValueChanged);
            // 
            // lblTarihAraligi
            // 
            this.lblTarihAraligi.AutoSize = true;
            this.lblTarihAraligi.BackColor = System.Drawing.Color.Transparent;
            this.lblTarihAraligi.ForeColor = System.Drawing.Color.Black;
            this.lblTarihAraligi.Location = new System.Drawing.Point(100, 48);
            this.lblTarihAraligi.Name = "lblTarihAraligi";
            this.lblTarihAraligi.Size = new System.Drawing.Size(82, 16);
            this.lblTarihAraligi.TabIndex = 4;
            this.lblTarihAraligi.Text = "Tarih Aralığı:";
            // 
            // btnTumTalepler
            // 
            this.btnTumTalepler.BackColor = System.Drawing.Color.White;
            this.btnTumTalepler.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTumTalepler.ForeColor = System.Drawing.Color.Black;
            this.btnTumTalepler.Location = new System.Drawing.Point(413, 87);
            this.btnTumTalepler.Name = "btnTumTalepler";
            this.btnTumTalepler.Size = new System.Drawing.Size(104, 38);
            this.btnTumTalepler.TabIndex = 6;
            this.btnTumTalepler.Text = "Tüm Talepler";
            this.btnTumTalepler.UseVisualStyleBackColor = false;
            this.btnTumTalepler.Click += new System.EventHandler(this.btnTumTalepler_Click);
            // 
            // lblBilgiMesaji
            // 
            this.lblBilgiMesaji.AutoSize = true;
            this.lblBilgiMesaji.BackColor = System.Drawing.Color.Transparent;
            this.lblBilgiMesaji.ForeColor = System.Drawing.Color.Black;
            this.lblBilgiMesaji.Location = new System.Drawing.Point(270, 109);
            this.lblBilgiMesaji.Name = "lblBilgiMesaji";
            this.lblBilgiMesaji.Size = new System.Drawing.Size(17, 16);
            this.lblBilgiMesaji.TabIndex = 7;
            this.lblBilgiMesaji.Text = "\"\"";
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.White;
            this.btnFiltrele.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFiltrele.ForeColor = System.Drawing.Color.Black;
            this.btnFiltrele.Image = global::PersonelTakipSistemii.Properties.Resources.ara;
            this.btnFiltrele.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrele.Location = new System.Drawing.Point(413, 41);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(104, 40);
            this.btnFiltrele.TabIndex = 5;
            this.btnFiltrele.Text = "Ara";
            this.btnFiltrele.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // pbGeriDon
            // 
            this.pbGeriDon.BackColor = System.Drawing.Color.Transparent;
            this.pbGeriDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbGeriDon.Image = global::PersonelTakipSistemii.Properties.Resources.geri;
            this.pbGeriDon.Location = new System.Drawing.Point(3, 12);
            this.pbGeriDon.Name = "pbGeriDon";
            this.pbGeriDon.Size = new System.Drawing.Size(33, 38);
            this.pbGeriDon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGeriDon.TabIndex = 0;
            this.pbGeriDon.TabStop = false;
            this.pbGeriDon.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // frmTalepGoruntule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.personell;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblBilgiMesaji);
            this.Controls.Add(this.btnTumTalepler);
            this.Controls.Add(this.btnFiltrele);
            this.Controls.Add(this.lblTarihAraligi);
            this.Controls.Add(this.dtpFiltreBitis);
            this.Controls.Add(this.dtpFiltreBaslangic);
            this.Controls.Add(this.dgvTalepler);
            this.Controls.Add(this.pbGeriDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTalepGoruntule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmTalepGoruntule";
            this.Load += new System.EventHandler(this.frmTalepGoruntule_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTalepler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGeriDon;
        private System.Windows.Forms.DataGridView dgvTalepler;
        private System.Windows.Forms.DateTimePicker dtpFiltreBaslangic;
        private System.Windows.Forms.DateTimePicker dtpFiltreBitis;
        private System.Windows.Forms.Label lblTarihAraligi;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnTumTalepler;
        private System.Windows.Forms.Label lblBilgiMesaji;
    }
}