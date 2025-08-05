namespace PersonelTakipSistemii
{
    partial class frmSifreDegistir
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
            this.lblEskiSifre = new System.Windows.Forms.Label();
            this.txtEskiSifre = new System.Windows.Forms.TextBox();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.lblYeniSifreTekrar = new System.Windows.Forms.Label();
            this.txtYeniSifreTekrar = new System.Windows.Forms.TextBox();
            this.btnDegistir = new System.Windows.Forms.Button();
            this.pbGeriDon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEskiSifre
            // 
            this.lblEskiSifre.AutoSize = true;
            this.lblEskiSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblEskiSifre.ForeColor = System.Drawing.Color.Black;
            this.lblEskiSifre.Location = new System.Drawing.Point(157, 97);
            this.lblEskiSifre.Name = "lblEskiSifre";
            this.lblEskiSifre.Size = new System.Drawing.Size(66, 16);
            this.lblEskiSifre.TabIndex = 1;
            this.lblEskiSifre.Text = "Eski Şifre:";
            // 
            // txtEskiSifre
            // 
            this.txtEskiSifre.Location = new System.Drawing.Point(284, 97);
            this.txtEskiSifre.Name = "txtEskiSifre";
            this.txtEskiSifre.PasswordChar = '•';
            this.txtEskiSifre.Size = new System.Drawing.Size(159, 22);
            this.txtEskiSifre.TabIndex = 2;
            // 
            // lblYeniSifre
            // 
            this.lblYeniSifre.AutoSize = true;
            this.lblYeniSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblYeniSifre.ForeColor = System.Drawing.Color.Black;
            this.lblYeniSifre.Location = new System.Drawing.Point(157, 149);
            this.lblYeniSifre.Name = "lblYeniSifre";
            this.lblYeniSifre.Size = new System.Drawing.Size(67, 16);
            this.lblYeniSifre.TabIndex = 3;
            this.lblYeniSifre.Text = "Yeni Şifre:";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(284, 146);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.PasswordChar = '•';
            this.txtYeniSifre.Size = new System.Drawing.Size(159, 22);
            this.txtYeniSifre.TabIndex = 4;
            // 
            // lblYeniSifreTekrar
            // 
            this.lblYeniSifreTekrar.AutoSize = true;
            this.lblYeniSifreTekrar.BackColor = System.Drawing.Color.Transparent;
            this.lblYeniSifreTekrar.ForeColor = System.Drawing.Color.Black;
            this.lblYeniSifreTekrar.Location = new System.Drawing.Point(157, 197);
            this.lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            this.lblYeniSifreTekrar.Size = new System.Drawing.Size(110, 16);
            this.lblYeniSifreTekrar.TabIndex = 5;
            this.lblYeniSifreTekrar.Text = "Yeni Şifre Tekrar:";
            // 
            // txtYeniSifreTekrar
            // 
            this.txtYeniSifreTekrar.Location = new System.Drawing.Point(284, 194);
            this.txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            this.txtYeniSifreTekrar.PasswordChar = '•';
            this.txtYeniSifreTekrar.Size = new System.Drawing.Size(159, 22);
            this.txtYeniSifreTekrar.TabIndex = 6;
            // 
            // btnDegistir
            // 
            this.btnDegistir.BackColor = System.Drawing.Color.White;
            this.btnDegistir.ForeColor = System.Drawing.Color.Black;
            this.btnDegistir.Location = new System.Drawing.Point(160, 255);
            this.btnDegistir.Name = "btnDegistir";
            this.btnDegistir.Size = new System.Drawing.Size(283, 40);
            this.btnDegistir.TabIndex = 7;
            this.btnDegistir.Text = "Değiştir";
            this.btnDegistir.UseVisualStyleBackColor = false;
            this.btnDegistir.Click += new System.EventHandler(this.btnDegistir_Click);
            // 
            // pbGeriDon
            // 
            this.pbGeriDon.BackColor = System.Drawing.Color.Transparent;
            this.pbGeriDon.Image = global::PersonelTakipSistemii.Properties.Resources.geri;
            this.pbGeriDon.Location = new System.Drawing.Point(11, 18);
            this.pbGeriDon.Name = "pbGeriDon";
            this.pbGeriDon.Size = new System.Drawing.Size(30, 30);
            this.pbGeriDon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGeriDon.TabIndex = 0;
            this.pbGeriDon.TabStop = false;
            this.pbGeriDon.Click += new System.EventHandler(this.pbGeriDon_Click);
            // 
            // frmSifreDegistir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.personell;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.btnDegistir);
            this.Controls.Add(this.txtYeniSifreTekrar);
            this.Controls.Add(this.lblYeniSifreTekrar);
            this.Controls.Add(this.txtYeniSifre);
            this.Controls.Add(this.lblYeniSifre);
            this.Controls.Add(this.txtEskiSifre);
            this.Controls.Add(this.lblEskiSifre);
            this.Controls.Add(this.pbGeriDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSifreDegistir";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSifreDegistir";
            this.Load += new System.EventHandler(this.frmSifreDegistir_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGeriDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbGeriDon;
        private System.Windows.Forms.Label lblEskiSifre;
        private System.Windows.Forms.TextBox txtEskiSifre;
        private System.Windows.Forms.Label lblYeniSifre;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Label lblYeniSifreTekrar;
        private System.Windows.Forms.TextBox txtYeniSifreTekrar;
        private System.Windows.Forms.Button btnDegistir;
    }
}