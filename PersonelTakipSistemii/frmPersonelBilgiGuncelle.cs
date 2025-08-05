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
    public partial class frmPersonelBilgiGuncelle : Form
    {
        private int _personelID;
        private DataTable _personelBilgileri;

        public frmPersonelBilgiGuncelle(int personelID)
        {
            InitializeComponent();
            _personelID = personelID;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void pbGeriDon_Click(object sender, EventArgs e)
        {
            frmPersonel geriForm = new frmPersonel(_personelID);
            geriForm.Show();
            this.Close();
        }

        private void frmPersonelBilgiGuncelle_Load(object sender, EventArgs e)
        {
            try
            {
                
                string sorgu = @"SELECT Ad, Soyad, TCKimlikNo, Telefon, Email, Adres, DogumTarihi 
                      FROM Personeller 
                      WHERE PersonelID = @PersonelID";

                SqlParameter[] parametreler = {
            new SqlParameter("@PersonelID", _personelID)
        };

                _personelBilgileri = VeritabaniIslemleri.VeriGetir(sorgu, parametreler);

                if (_personelBilgileri.Rows.Count > 0)
                {
                    DataRow row = _personelBilgileri.Rows[0];
                    txtAd.Text = row["Ad"].ToString();
                    txtSoyad.Text = row["Soyad"].ToString();
                    txtTC.Text = row["TCKimlikNo"].ToString();
                    txtTelefon.Text = row["Telefon"].ToString();
                    txtEmail.Text = row["Email"].ToString();
                    txtAdres.Text = row["Adres"].ToString();

                    if (!Convert.IsDBNull(row["DogumTarihi"]))
                        dtpDogumTarihi.Value = Convert.ToDateTime(row["DogumTarihi"]);
                }

              
                Button[] butonlar = { btnGuncelle, btnVazgec };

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
            catch (Exception ex)
            {
                MessageBox.Show("Bilgiler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show("Ad ve soyad boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtTC.Text.Length != 11)
                {
                    MessageBox.Show("TC Kimlik No 11 haneli olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                string sorgu = @"UPDATE Personeller SET
                      Ad = @Ad,
                      Soyad = @Soyad,
                      TCKimlikNo = @TCKimlikNo,
                      Telefon = @Telefon,
                      Email = @Email,
                      Adres = @Adres,
                      DogumTarihi = @DogumTarihi
                      WHERE PersonelID = @PersonelID";

                SqlParameter[] parametreler = {
          new SqlParameter("@Ad", txtAd.Text.Trim()),
          new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
          new SqlParameter("@TCKimlikNo", txtTC.Text.Trim()),
          new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
          new SqlParameter("@Email", txtEmail.Text.Trim()),
          new SqlParameter("@Adres", txtAdres.Text.Trim()),
          new SqlParameter("@DogumTarihi", dtpDogumTarihi.Value),
          new SqlParameter("@PersonelID", _personelID)
        };

                bool sonuc = VeritabaniIslemleri.SQLCalistir(sorgu, parametreler);

                if (sonuc)
                {
                    MessageBox.Show("Bilgileriniz başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                }
                else
                {
                    MessageBox.Show("Güncelleme başarısız oldu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnVazgec_Click(object sender, EventArgs e)
        {
            frmPersonel geriDon = new frmPersonel(_personelID);
            geriDon.Show();
            this.Close();
        }

        private void lblTc_Click(object sender, EventArgs e)
        {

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
