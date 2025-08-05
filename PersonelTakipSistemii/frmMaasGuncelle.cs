using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelTakipSistemii
{
    
    public partial class frmMaasGuncelle : Form
    {
        private int secilenPersonelID = -1;
        private decimal mevcutMaas = 0;
        public frmMaasGuncelle()
        {
            InitializeComponent();
            dgvPersoneller.CellClick += dgvPersoneller_CellClick;
            
        }


        private void btnGeri_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Yönetici paneline dönmek istiyor musunuz?",
                                          "Geri Dön",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                this.Close();
                frmYoneticiPaneli panel = new frmYoneticiPaneli(secilenPersonelID);
                panel.Show();
            }

        }

        private void frmMaasGuncelle_Load(object sender, EventArgs e)
        {
            VeriYukle();
        }

        private void VeriYukle()
        {
            string sorgu = "SELECT PersonelID, Ad, Soyad, Maas FROM Personeller";
            DataTable dt = VeritabaniIslemleri.VeriGetir(sorgu);
            dgvPersoneller.DataSource = dt;

            dgvPersoneller.Columns["PersonelID"].Visible = false;
            dgvPersoneller.Columns["Ad"].HeaderText = "Ad";
            dgvPersoneller.Columns["Soyad"].HeaderText = "Soyad";
            dgvPersoneller.Columns["Maas"].HeaderText = "Maaş";
        }

        private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPersoneller.Rows[e.RowIndex];
            secilenPersonelID = Convert.ToInt32(row.Cells["PersonelID"].Value);
            string adSoyad = row.Cells["Ad"].Value.ToString() + " " + row.Cells["Soyad"].Value.ToString();
            mevcutMaas = Convert.ToDecimal(row.Cells["Maas"].Value);
            txtSecilenPersonel.Text = adSoyad;
            txtMaas.Text = mevcutMaas.ToString("0.00");
        }

        
        

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenPersonelID == -1)
            {
                MessageBox.Show("Lütfen bir personel seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMaas.Text.Trim(), out decimal yeniMaas))
            {
                MessageBox.Show("Lütfen geçerli bir maaş değeri giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (yeniMaas == mevcutMaas)
            {
                MessageBox.Show("Hiçbir değişiklik yapılmadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sorgu = "UPDATE Personeller SET Maas = @Maas WHERE PersonelID = @PersonelID";
            SqlParameter[] parametreler = {
        new SqlParameter("@Maas", yeniMaas),
        new SqlParameter("@PersonelID", secilenPersonelID)
    };

            bool sonuc = VeritabaniIslemleri.SQLCalistir(sorgu, parametreler);

            if (sonuc)
            {
                mevcutMaas = yeniMaas;
                MessageBox.Show("Maaş başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                secilenPersonelID = -1;
                mevcutMaas = 0;
                txtSecilenPersonel.Clear();
                txtMaas.Clear();

                VeriYukle();
            }
            else
            {
                MessageBox.Show("Maaş güncellenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPersoneller_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPersoneller.Rows[e.RowIndex];
            secilenPersonelID = Convert.ToInt32(row.Cells["PersonelID"].Value);
            string adSoyad = row.Cells["Ad"].Value.ToString() + " " + row.Cells["Soyad"].Value.ToString();
            mevcutMaas = Convert.ToDecimal(row.Cells["Maas"].Value);
            txtSecilenPersonel.Text = adSoyad;
            txtMaas.Text = mevcutMaas.ToString("0.00");
        }
    }


}
