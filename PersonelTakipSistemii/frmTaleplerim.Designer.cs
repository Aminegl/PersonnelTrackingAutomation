namespace PersonelTakipSistemii
{
    partial class frmTaleplerim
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
            this.cmbIzinTurleri = new System.Windows.Forms.ComboBox();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnTalepGonder = new System.Windows.Forms.Button();
            this.lblbaslangic = new System.Windows.Forms.Label();
            this.lblIzınturu = new System.Windows.Forms.Label();
            this.lblBitis = new System.Windows.Forms.Label();
            this.lblAcıklama = new System.Windows.Forms.Label();
            this.pbGeriDon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbIzinTurleri
            // 
            this.cmbIzinTurleri.FormattingEnabled = true;
            this.cmbIzinTurleri.Location = new System.Drawing.Point(265, 79);
            this.cmbIzinTurleri.Name = "cmbIzinTurleri";
            this.cmbIzinTurleri.Size = new System.Drawing.Size(185, 24);
            this.cmbIzinTurleri.TabIndex = 1;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(265, 123);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(185, 22);
            this.dtpBaslangic.TabIndex = 2;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Location = new System.Drawing.Point(265, 167);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(185, 22);
            this.dtpBitis.TabIndex = 3;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(265, 208);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(185, 57);
            this.txtAciklama.TabIndex = 4;
            // 
            // btnTalepGonder
            // 
            this.btnTalepGonder.BackColor = System.Drawing.Color.White;
            this.btnTalepGonder.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTalepGonder.ForeColor = System.Drawing.Color.Black;
            this.btnTalepGonder.Location = new System.Drawing.Point(141, 271);
            this.btnTalepGonder.Name = "btnTalepGonder";
            this.btnTalepGonder.Size = new System.Drawing.Size(309, 39);
            this.btnTalepGonder.TabIndex = 5;
            this.btnTalepGonder.Text = "Talep Gönder";
            this.btnTalepGonder.UseVisualStyleBackColor = false;
            this.btnTalepGonder.Click += new System.EventHandler(this.btnTalepGonder_Click);
            // 
            // lblbaslangic
            // 
            this.lblbaslangic.AutoSize = true;
            this.lblbaslangic.BackColor = System.Drawing.Color.Transparent;
            this.lblbaslangic.ForeColor = System.Drawing.Color.Black;
            this.lblbaslangic.Location = new System.Drawing.Point(138, 123);
            this.lblbaslangic.Name = "lblbaslangic";
            this.lblbaslangic.Size = new System.Drawing.Size(104, 16);
            this.lblbaslangic.TabIndex = 6;
            this.lblbaslangic.Text = "Başlangıç Tarihi";
            // 
            // lblIzınturu
            // 
            this.lblIzınturu.AutoSize = true;
            this.lblIzınturu.BackColor = System.Drawing.Color.Transparent;
            this.lblIzınturu.ForeColor = System.Drawing.Color.Black;
            this.lblIzınturu.Location = new System.Drawing.Point(138, 87);
            this.lblIzınturu.Name = "lblIzınturu";
            this.lblIzınturu.Size = new System.Drawing.Size(56, 16);
            this.lblIzınturu.TabIndex = 7;
            this.lblIzınturu.Text = "İzin Türü";
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.BackColor = System.Drawing.Color.Transparent;
            this.lblBitis.ForeColor = System.Drawing.Color.Black;
            this.lblBitis.Location = new System.Drawing.Point(138, 167);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(69, 16);
            this.lblBitis.TabIndex = 8;
            this.lblBitis.Text = "Bitiş Tarihi";
            // 
            // lblAcıklama
            // 
            this.lblAcıklama.AutoSize = true;
            this.lblAcıklama.BackColor = System.Drawing.Color.Transparent;
            this.lblAcıklama.ForeColor = System.Drawing.Color.Black;
            this.lblAcıklama.Location = new System.Drawing.Point(138, 208);
            this.lblAcıklama.Name = "lblAcıklama";
            this.lblAcıklama.Size = new System.Drawing.Size(63, 16);
            this.lblAcıklama.TabIndex = 9;
            this.lblAcıklama.Text = "Açıklama";
            // 
            // pbGeriDon
            // 
            this.pbGeriDon.BackColor = System.Drawing.Color.Transparent;
            this.pbGeriDon.Image = global::PersonelTakipSistemii.Properties.Resources.geri;
            this.pbGeriDon.Location = new System.Drawing.Point(0, 2);
            this.pbGeriDon.Name = "pbGeriDon";
            this.pbGeriDon.Size = new System.Drawing.Size(37, 34);
            this.pbGeriDon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGeriDon.TabIndex = 0;
            this.pbGeriDon.TabStop = false;
            this.pbGeriDon.Click += new System.EventHandler(this.pbGeriDon_Click);
            // 
            // frmTaleplerim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.personell;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblAcıklama);
            this.Controls.Add(this.lblBitis);
            this.Controls.Add(this.lblIzınturu);
            this.Controls.Add(this.lblbaslangic);
            this.Controls.Add(this.btnTalepGonder);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.cmbIzinTurleri);
            this.Controls.Add(this.pbGeriDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTaleplerim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmTaleplerim";
            this.Load += new System.EventHandler(this.frmTaleplerim_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGeriDon;
        private System.Windows.Forms.ComboBox cmbIzinTurleri;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnTalepGonder;
        private System.Windows.Forms.Label lblbaslangic;
        private System.Windows.Forms.Label lblIzınturu;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.Label lblAcıklama;
    }
}