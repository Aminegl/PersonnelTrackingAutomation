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
    public partial class frmKayitOl : Form
    {
        public frmKayitOl()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Shown += (s, e) => { this.Activate(); }; 
            txtSifre.TextChanged += txtSifre_TextChanged;

        }
        private void frmKayitOl_Load(object sender, EventArgs e)
        {
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.BackColor = Color.White;
            btnKaydet.ForeColor = Color.Black;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnKaydet.MouseEnter += Buton_MouseEnter;
            btnKaydet.MouseLeave += Buton_MouseLeave;

            txtSifre.PasswordChar = '*';            
            txtSifreTekrar.PasswordChar = '*';      
            pbSifreGoster.Image = Properties.Resources.eye_off;  

            this.FormBorderStyle = FormBorderStyle.None;
            pbSifreGoster.Location = new Point(
       Math.Max(txtSifre.Right, txtSifreTekrar.Right) + 10,
       (txtSifre.Top + txtSifreTekrar.Top) / 2
   );

            cmbDepartman.Items.AddRange(new string[] { "İnsan Kaynakları", "Muhasebe", "Bilgi İşlem", "Üretim", "Satış" });

            
            dtpDogumTarihi.MaxDate = DateTime.Today;

            

        }
        private bool AlanlariKontrolEt()
        {
            
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return false;
            }

            
            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Focus();
                return false;
            }

            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler uyuşmuyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifreTekrar.Focus();
                return false;
            }

            
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Soyad boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoyad.Focus();
                return false;
            }

            
            if (txtTCKimlikNo.Text.Length != 11 || !txtTCKimlikNo.Text.All(char.IsDigit))
            {
                MessageBox.Show("TC Kimlik No 11 haneli olmalı ve sadece rakam içermelidir!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCKimlikNo.Focus();
                return false;
            }

            
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir email adresi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            
            if (cmbDepartman.SelectedIndex == -1)
            {
                MessageBox.Show("Departman seçimi zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDepartman.Focus();
                return false;
            }

            return true;
        }
        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            if (!AlanlariKontrolEt())
                return;
            string kontrolSorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi";
            SqlParameter[] kontrolParametreler = {
    new SqlParameter("@KullaniciAdi", txtKullaniciAdi.Text.Trim())
};
            DataTable kontrolDt = VeritabaniIslemleri.VeriGetir(kontrolSorgu, kontrolParametreler);
            int kullaniciSayisi = Convert.ToInt32(kontrolDt.Rows[0][0]);

            if (kullaniciSayisi > 0)
            {
                MessageBox.Show("Bu kullanıcı adı zaten alınmış!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                string kullaniciSorgu = @"INSERT INTO Kullanicilar 
                               (KullaniciAdi, Sifre, RolID, AktifMi, KayitTarihi)
                               VALUES
                               (@KullaniciAdi, @Sifre, 2, 1, GETDATE());
                               SELECT SCOPE_IDENTITY();";

                
                SqlParameter[] kullaniciParametreler = new SqlParameter[]
                {
            new SqlParameter("@KullaniciAdi", txtKullaniciAdi.Text.Trim()),
            new SqlParameter("@Sifre", txtSifre.Text)
                };

                DataTable dt = VeritabaniIslemleri.VeriGetir(kullaniciSorgu, kullaniciParametreler);
                int yeniKullaniciID = Convert.ToInt32(dt.Rows[0][0]);

               
                string personelSorgu = @"INSERT INTO Personeller
                               (KullaniciID, Ad, Soyad, TCKimlikNo, DogumTarihi, 
                                Telefon, Email, Adres, Departman, IseGirisTarihi)
                               VALUES
                               (@KullaniciID, @Ad, @Soyad, @TCKimlikNo, @DogumTarihi,
                                @Telefon, @Email, @Adres, @Departman, GETDATE())";

                SqlParameter[] personelParametreler = new SqlParameter[]
                {
            new SqlParameter("@KullaniciID", yeniKullaniciID),
            new SqlParameter("@Ad", txtAd.Text.Trim()),
            new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
            new SqlParameter("@TCKimlikNo", txtTCKimlikNo.Text),
            new SqlParameter("@DogumTarihi", dtpDogumTarihi.Value),
            new SqlParameter("@Telefon", mtxtTelefon.Text),
            new SqlParameter("@Email", txtEmail.Text.Trim()),
            new SqlParameter("@Adres", txtAdres.Text.Trim()),
            new SqlParameter("@Departman", cmbDepartman.SelectedItem.ToString())
                };

                bool kayitBasarili = VeritabaniIslemleri.SQLCalistir(personelSorgu, personelParametreler);

                if (kayitBasarili)
                {
                    lblBilgi.Text = "Kaydınız başarılı! Giriş ekranına yönlendiriliyorsunuz...";
                    lblBilgi.Visible = true;

                    
                    await Task.Delay(2000);

                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                VeritabaniIslemleri.HataLogla(ex, "Kayıt Ol Formu");
            }



        }

       
        private void lblKullaniciAdi_Click(object sender, EventArgs e)
        {

        }

        private void pbSifreGoster_Click(object sender, EventArgs e)
        {
            
            if (txtSifre.PasswordChar == '*' || txtSifreTekrar.PasswordChar == '*')
            {
                
                txtSifre.PasswordChar = '\0';
                txtSifreTekrar.PasswordChar = '\0';
                pbSifreGoster.Image = Properties.Resources.eye;
            }
            else
            {
                
                txtSifre.PasswordChar = '*';
                txtSifreTekrar.PasswordChar = '*';
                pbSifreGoster.Image = Properties.Resources.eye_off;
            }



        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSifre.Text))
            {
                lblSifreGuvenlik.Visible = true;

                
                int zorluk = 0;
                if (txtSifre.Text.Length >= 8) zorluk++;
                if (txtSifre.Text.Any(char.IsUpper)) zorluk++;
                if (txtSifre.Text.Any(char.IsDigit)) zorluk++;

                if (zorluk <= 1)
                    lblSifreGuvenlik.Text = "Zayıf";
                else if (zorluk == 2)
                    lblSifreGuvenlik.Text = "Orta";
                else
                    lblSifreGuvenlik.Text = "Güçlü";
            }
            else
            {
                lblSifreGuvenlik.Visible = false;
            }
        }

        private void txtSifre_Leave(object sender, EventArgs e)
        {

        }


        private void lblSifreGuvenlik_Click(object sender, EventArgs e)
        {

        }

        private void pbGeri_Click(object sender, EventArgs e)
        {
            frmGiris girisForm = new frmGiris(); 
            girisForm.Show(); 
            this.Hide(); 
        }

        private void pbSifreGoster_Click_1(object sender, EventArgs e)
        {
            if (txtSifre.PasswordChar == '*')
            {
                txtSifre.PasswordChar = '\0';
                txtSifreTekrar.PasswordChar = '\0';
                pbSifreGoster.Image = Properties.Resources.eye;
            }
            else
            {
                txtSifre.PasswordChar = '*';
                txtSifreTekrar.PasswordChar = '*';
                pbSifreGoster.Image = Properties.Resources.eye_off;
            }
        }

        private void Buton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = ColorTranslator.FromHtml("#d4d4d4"); 
            btn.ForeColor = Color.Black;
        }

        private void Buton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.White; 
            btn.ForeColor = Color.Black;
        }
    }
}
