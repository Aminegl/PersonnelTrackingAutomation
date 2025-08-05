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
    public partial class frmTaleplerim : Form
    {
        private int personelID; 
        private string connectionString = VeritabaniIslemleri.BaglantiDizesi;
        public frmTaleplerim(int kullaniciID)
        {
            InitializeComponent();
            personelID = kullaniciID;
        }

        private void pbGeriDon_Click(object sender, EventArgs e)
        {
            frmPersonel personelForm = new frmPersonel(personelID); 
            personelForm.Show();
            this.Close(); 
        }

        private void frmTaleplerim_Load(object sender, EventArgs e)
        {
            
            LoadIzinTurleri();
            dtpBaslangic.MinDate = DateTime.Today;
            dtpBitis.MinDate = DateTime.Today;

        }

        private void LoadIzinTurleri()
        {
            try
            {
                string query = "SELECT IzinTuruID, TurAdi FROM IzinTurleri";
                DataTable dt = VeritabaniIslemleri.VeriGetir(query);

                cmbIzinTurleri.DisplayMember = "TurAdi";
                cmbIzinTurleri.ValueMember = "IzinTuruID";
                cmbIzinTurleri.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("İzin türleri yüklenemedi.\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTalepGonder_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (cmbIzinTurleri.SelectedIndex == -1 || cmbIzinTurleri.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen geçerli bir izin türü seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbIzinTurleri.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAciklama.Text))
                {
                    MessageBox.Show("Lütfen açıklama alanını boş bırakmayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAciklama.Focus();
                    return;
                }

                if (dtpBitis.Value < dtpBaslangic.Value)
                {
                    MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpBitis.Focus();
                    return;
                }

                
                string aciklama = txtAciklama.Text.Trim();
                int izinTuruID = (int)cmbIzinTurleri.SelectedValue;
                DateTime baslangic = dtpBaslangic.Value.Date;
                DateTime bitis = dtpBitis.Value.Date;
                DateTime talepTarihi = DateTime.Now;

               
                string insertQuery = @"INSERT INTO IzinTalepleri 
            (PersonelID, IzinTuruID, BaslangicTarihi, BitisTarihi, TalepTarihi, Durum, Aciklama, YoneticiID, YoneticiNotu) 
            VALUES (@PersonelID, @IzinTuruID, @BaslangicTarihi, @BitisTarihi, @TalepTarihi, @Durum, @Aciklama, NULL, NULL)";

                SqlParameter[] parametreler = {
            new SqlParameter("@PersonelID", SqlDbType.Int) { Value = personelID },
            new SqlParameter("@IzinTuruID", SqlDbType.Int) { Value = izinTuruID },
            new SqlParameter("@BaslangicTarihi", SqlDbType.DateTime) { Value = baslangic },
            new SqlParameter("@BitisTarihi", SqlDbType.DateTime) { Value = bitis },
            new SqlParameter("@TalepTarihi", SqlDbType.DateTime) { Value = talepTarihi },
            new SqlParameter("@Durum", SqlDbType.NVarChar, 50) { Value = "Beklemede" },
            new SqlParameter("@Aciklama", SqlDbType.NVarChar, -1) { Value = aciklama }
        };

                
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddRange(parametreler);
                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show("İzin talebiniz başarıyla gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Temizle();
                        }
                        else
                        {
                            MessageBox.Show("İzin talebi gönderilemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Veritabanı hatası oluştu: {sqlEx.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beklenmeyen bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void Temizle()
        {
            cmbIzinTurleri.SelectedIndex = -1;
            txtAciklama.Clear();
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;
        }
    }

}
