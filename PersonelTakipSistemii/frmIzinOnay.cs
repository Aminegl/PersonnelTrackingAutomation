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
    public partial class frmIzinOnay : Form
    {
        private int kullaniciID;
        public frmIzinOnay(int kullaniciID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Yönetici paneline dönmek istediğinize emin misiniz?",
                                         "Geri Dön",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                frmYoneticiPaneli frm = new frmYoneticiPaneli(kullaniciID);
                frm.Show();
                this.Close();
            }
        }

        private void frmIzinOnay_Load(object sender, EventArgs e)
        {
            IzinTalepleriniYukle();
        }

        private void IzinTalepleriniYukle()
        {
            DataTable dt = VeritabaniIslemleri.TumIzinTalepleriniGetir(); 
            dgvIzinTalepleri.DataSource = dt;

            dgvIzinTalepleri.Columns["TalepID"].Visible = false;

            dgvIzinTalepleri.Columns["PersonelAdi"].HeaderText = "Personel";
            dgvIzinTalepleri.Columns["TurAdi"].HeaderText = "İzin Türü";
            dgvIzinTalepleri.Columns["BaslangicTarihi"].HeaderText = "Başlangıç";
            dgvIzinTalepleri.Columns["BitisTarihi"].HeaderText = "Bitiş";
            dgvIzinTalepleri.Columns["TalepTarihi"].HeaderText = "Talep Tarihi";
            dgvIzinTalepleri.Columns["Durum"].HeaderText = "Durum";
            dgvIzinTalepleri.Columns["Aciklama"].HeaderText = "Açıklama";
            dgvIzinTalepleri.Columns["YoneticiNotu"].HeaderText = "Yönetici Notu";
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            IzinDurumuDegistir("Onaylandı");
        }

        private void btnReddet_Click(object sender, EventArgs e)
        {
            IzinDurumuDegistir("Reddedildi");
        }

        private void IzinDurumuDegistir(string yeniDurum)
        {
            if (dgvIzinTalepleri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir izin talebi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int talepID = Convert.ToInt32(dgvIzinTalepleri.SelectedRows[0].Cells["TalepID"].Value);
            string yoneticiNotu = txtYoneticiNotu.Text.Trim();

            bool sonuc = VeritabaniIslemleri.IzinDurumunuGuncelle(talepID, yeniDurum, kullaniciID, yoneticiNotu);

            if (sonuc)
            {
                MessageBox.Show($"Talep {yeniDurum.ToLower()} olarak güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                IzinTalepleriniYukle();
                txtYoneticiNotu.Clear();
            }
            else
            {
                MessageBox.Show("Güncelleme sırasında bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvIzinTalepleri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNotuKaydet_Click(object sender, EventArgs e)
        {
            if (dgvIzinTalepleri.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen not eklemek istediğiniz bir talep seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int talepID = Convert.ToInt32(dgvIzinTalepleri.SelectedRows[0].Cells["TalepID"].Value);
            string notMetni = txtYoneticiNotu.Text.Trim();

            if (string.IsNullOrEmpty(notMetni))
            {
                MessageBox.Show("Lütfen bir not giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sorgu = "UPDATE IzinTalepleri SET YoneticiNotu = @Not WHERE TalepID = @TalepID";

            SqlParameter[] parametreler = {
        new SqlParameter("@Not", notMetni),
        new SqlParameter("@TalepID", talepID)
    };

            bool sonuc = VeritabaniIslemleri.SQLCalistir(sorgu, parametreler);

            if (sonuc)
            {
                MessageBox.Show("Yönetici notu başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYoneticiNotu.Clear();
            }
            else
            {
                MessageBox.Show("Not kaydedilirken bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
   
}
