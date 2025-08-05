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
    public partial class frmSifreDegistir : Form
    {
        private int _personelID;
        private string _mevcutSifre;

        public frmSifreDegistir(int personelID)
        {
            InitializeComponent();
            _personelID = personelID;
            SifreyiGetir();
        }
        private void frmSifreDegistir_Load(object sender, EventArgs e)
        {
            Button[] butonlar = { btnDegistir };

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

        private void SifreyiGetir()
        {
            try
            {
                string sorgu = "SELECT Sifre FROM Kullanicilar WHERE KullaniciID = (SELECT KullaniciID FROM Personeller WHERE PersonelID = @id)";
                SqlParameter[] prm = { new SqlParameter("@id", _personelID) };
                DataTable dt = VeritabaniIslemleri.VeriGetir(sorgu, prm);
                if (dt != null && dt.Rows.Count > 0)
                {
                    _mevcutSifre = dt.Rows[0]["Sifre"].ToString();
                }
                else
                {
                    MessageBox.Show("Kullanıcı bilgisi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre alınırken hata oluştu.\n" + ex.Message);
            }
        }

        private void pbGeriDon_Click(object sender, EventArgs e)
        {
            frmPersonel personelForm = new frmPersonel(_personelID);
            personelForm.Show();
            this.Close();
        }

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            string eski = txtEskiSifre.Text.Trim();
            string yeni = txtYeniSifre.Text.Trim();
            string yeniTekrar = txtYeniSifreTekrar.Text.Trim();

            if (string.IsNullOrWhiteSpace(eski) &&
                string.IsNullOrWhiteSpace(yeni) &&
                string.IsNullOrWhiteSpace(yeniTekrar))
            {
                MessageBox.Show("Hiçbir değişiklik yapılmadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (eski != _mevcutSifre)
            {
                MessageBox.Show("Eski şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yeni != yeniTekrar)
            {
                MessageBox.Show("Yeni şifreler eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yeni == _mevcutSifre)
            {
                MessageBox.Show("Yeni şifre, eski şifre ile aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string guncelleSorgu = @"UPDATE Kullanicilar 
                                     SET Sifre = @yeni 
                                     WHERE KullaniciID = 
                                     (SELECT KullaniciID FROM Personeller WHERE PersonelID = @id)";
                SqlParameter[] prm = {
                new SqlParameter("@yeni", yeni),
                new SqlParameter("@id", _personelID)
            };

                bool sonuc = VeritabaniIslemleri.SQLCalistir(guncelleSorgu, prm);

                if (sonuc)
                {
                    MessageBox.Show("Şifreniz başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Şifre güncellenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }
       
        private void Buton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = ColorTranslator.FromHtml("#c0c0c0"); 
            btn.ForeColor = Color.Black;
        }

       
        private void Buton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = SystemColors.Control;
            btn.ForeColor = Color.Black;
        }
    }
}
