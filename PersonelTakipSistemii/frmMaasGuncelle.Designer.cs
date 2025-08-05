namespace PersonelTakipSistemii
{
    partial class frmMaasGuncelle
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
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.btnGeri = new System.Windows.Forms.Button();
            this.txtMaas = new System.Windows.Forms.TextBox();
            this.txtSecilenPersonel = new System.Windows.Forms.TextBox();
            this.lblMaas = new System.Windows.Forms.Label();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPersoneller
            // 
            this.dgvPersoneller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersoneller.Location = new System.Drawing.Point(12, 12);
            this.dgvPersoneller.MultiSelect = false;
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.ReadOnly = true;
            this.dgvPersoneller.RowHeadersWidth = 51;
            this.dgvPersoneller.RowTemplate.Height = 24;
            this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersoneller.Size = new System.Drawing.Size(562, 213);
            this.dgvPersoneller.TabIndex = 0;
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(325, 340);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(173, 48);
            this.btnGeri.TabIndex = 2;
            this.btnGeri.Text = "Geri";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // txtMaas
            // 
            this.txtMaas.Location = new System.Drawing.Point(224, 306);
            this.txtMaas.Name = "txtMaas";
            this.txtMaas.Size = new System.Drawing.Size(205, 22);
            this.txtMaas.TabIndex = 3;
            // 
            // txtSecilenPersonel
            // 
            this.txtSecilenPersonel.Location = new System.Drawing.Point(224, 262);
            this.txtSecilenPersonel.Name = "txtSecilenPersonel";
            this.txtSecilenPersonel.ReadOnly = true;
            this.txtSecilenPersonel.Size = new System.Drawing.Size(205, 22);
            this.txtSecilenPersonel.TabIndex = 4;
            // 
            // lblMaas
            // 
            this.lblMaas.AutoSize = true;
            this.lblMaas.BackColor = System.Drawing.Color.Transparent;
            this.lblMaas.ForeColor = System.Drawing.Color.White;
            this.lblMaas.Location = new System.Drawing.Point(75, 306);
            this.lblMaas.Name = "lblMaas";
            this.lblMaas.Size = new System.Drawing.Size(53, 16);
            this.lblMaas.TabIndex = 5;
            this.lblMaas.Text = "Maaş:   ";
            // 
            // lblPersonel
            // 
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonel.ForeColor = System.Drawing.Color.White;
            this.lblPersonel.Location = new System.Drawing.Point(75, 262);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new System.Drawing.Size(112, 16);
            this.lblPersonel.TabIndex = 6;
            this.lblPersonel.Text = "Seçilen Personel:";
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(128, 340);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(173, 48);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Maaş Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // frmMaasGuncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PersonelTakipSistemii.Properties.Resources.yonetmenformu;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.lblPersonel);
            this.Controls.Add(this.lblMaas);
            this.Controls.Add(this.txtSecilenPersonel);
            this.Controls.Add(this.txtMaas);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.dgvPersoneller);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMaasGuncelle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMaasGuncelle";
            this.Load += new System.EventHandler(this.frmMaasGuncelle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPersoneller;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.TextBox txtMaas;
        private System.Windows.Forms.TextBox txtSecilenPersonel;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.Button btnGuncelle;
    }
}