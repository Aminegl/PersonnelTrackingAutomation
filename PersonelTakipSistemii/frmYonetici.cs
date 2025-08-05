using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelTakipSistemii
{
    public partial class frmYonetici : Form
    {
        public frmYonetici(string kullaniciAdi)
        {
            InitializeComponent();
            this.Text = $"Yönetici Paneli - {kullaniciAdi}";
        }

        private void frmYonetici_Load(object sender, EventArgs e)
        {
            PersonelleriYukle();
            ButonEventleriBagla();
        }

        private void PersonelleriYukle()
        {
            try
            {
                dgvPersoneller.DataSource = VeritabaniIslemleri.VeriGetir(
                    @"SELECT 
                        p.PersonelID,
                        p.Ad, 
                        p.Soyad, 
                        p.Departman, 
                        p.Maas,
                        k.KullaniciAdi
                      FROM Personeller p
                      JOIN Kullanicilar k ON p.KullaniciID = k.KullaniciID",
                    null); // Parametresiz sorgu
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri yükleme hatası: {ex.Message}", "Hata",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButonEventleriBagla()
        {
            btnPersonelEkle.Click += (s, e) => {
                frmKayitOl kayitForm = new frmKayitOl();
                kayitForm.ShowDialog();
                PersonelleriYukle(); // Listeyi yenile
            };

            btnIzinOnay.Click += (s, e) => MessageBox.Show("İzin onay formu açılacak");
            btnMaasGuncelle.Click += (s, e) => MessageBox.Show("Maaş güncelleme formu açılacak");
            btnRaporAl.Click += (s, e) => MessageBox.Show("Rapor oluşturulacak");
        }

        private void btnRaporAl_Click(object sender, EventArgs e)
        {

        }

        private void dgvPersoneller_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }


}
