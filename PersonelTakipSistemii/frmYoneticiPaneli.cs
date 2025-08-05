using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelTakipSistemii
{
    public partial class frmYoneticiPaneli : Form
    {
        private int kullaniciID;
        public frmYoneticiPaneli(int kullaniciID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Çıkmak istediğinize emin misiniz?",
                         "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                this.Hide();
                frmGiris girisForm = new frmGiris();
                girisForm.Show();
            }
        }

        private void frmYoneticiPaneli_Load(object sender, EventArgs e)
        {
            PersonelleriListele();
            PersonelleriListele();

           //Hover effektini butonlara tanımlıyoruz.
            Button[] butonlar = {
        btnCikisYap,
        btnIzinOnay,
        btnMaasGuncelle,
        btnPersonelEkle,
        btnGrafik,
        btnRaporAl
    };

            foreach (var btn in butonlar)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = Color.Black;
                btn.MouseEnter += Buton_MouseEnter;
                btn.MouseLeave += Buton_MouseLeave;
            }
        }

        private void PersonelleriListele()
        {
            try
            {
                DataTable dtPersoneller = VeritabaniIslemleri.TumPersonelleriGetir();
                dgvPersoneller.DataSource = dtPersoneller;

                dgvPersoneller.Columns["PersonelID"].HeaderText = "ID";
                dgvPersoneller.Columns["Ad"].HeaderText = "Adı";
                dgvPersoneller.Columns["Soyad"].HeaderText = "Soyadı";
                dgvPersoneller.Columns["TCKimlikNo"].HeaderText = "TC Kimlik No";
                dgvPersoneller.Columns["Telefon"].HeaderText = "Telefon";
                dgvPersoneller.Columns["Email"].HeaderText = "E-posta";
                dgvPersoneller.Columns["Adres"].HeaderText = "Adres";
                dgvPersoneller.Columns["Departman"].HeaderText = "Departman";
                dgvPersoneller.Columns["Maas"].HeaderText = "Maaş";
                dgvPersoneller.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                dgvPersoneller.Columns["IseGirisTarihi"].HeaderText = "İşe Giriş Tarihi";

                dgvPersoneller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel listesi yüklenirken hata oluştu: " + ex.Message);
            }
        }



        private void btnIzinOnay_Click(object sender, EventArgs e)
        {
            frmIzinOnay izinOnayForm = new frmIzinOnay(kullaniciID);
            izinOnayForm.Show();
            this.Hide();
        }

        private void btnMaasGuncelle_Click(object sender, EventArgs e)
        {
            frmMaasGuncelle maasForm = new frmMaasGuncelle();
            maasForm.Show();
            this.Hide();
        }

        private void dgvPersoneller_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            this.Hide(); 

            frmPersonelEkle frm = new frmPersonelEkle(kullaniciID);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Show();

            frm.FormClosed += (s, args) =>
            {
                this.Show(); 
            };
        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            int kullaniciID = this.kullaniciID; 
            frmGrafik grafikForm = new frmGrafik();
            this.Close();
          
        }

        private void btnRaporAl_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmRaporAl frm = new frmRaporAl(this.kullaniciID); 
            frm.FormClosed += (s, args) => this.Show();
            frm.Show();
        }
        // Hover tanımlama
        private void Buton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.BackColor = ColorTranslator.FromHtml("#c0c0c0"); 
                btn.ForeColor = Color.Black;
            }
        }

        private void Buton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                btn.BackColor = SystemColors.Control; 
                btn.ForeColor = Color.Black;
            }
        }


    }
}
