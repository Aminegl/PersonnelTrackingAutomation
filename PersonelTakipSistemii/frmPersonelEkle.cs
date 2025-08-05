using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelTakipSistemii
{
    public partial class frmPersonelEkle : Form
    {
        private int kullaniciID;

        public frmPersonelEkle(int kullaniciID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;

            btnKaydet.Click += btnKaydet_Click;
            btnIptal.Click += btnIptal_Click;


        }

        private void frmPersonelEkle_Load(object sender, EventArgs e)
        {
            Button[] butonlar = { btnKaydet, btnIptal };

            foreach (var btn in butonlar)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = Color.Black;
                btn.MouseEnter += Buton_MouseEnter;
                btn.MouseLeave += Buton_MouseLeave;
            }
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string tc = txtTc.Text.Trim();
            string telefon = mskTelefon.Text.Trim();
            string email = txtEmail.Text.Trim();
            string adres = rchAdres.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = "Ptk123";
            DateTime dogumTarihi = DateTime.Now; 
            DateTime iseGirisTarihi = DateTime.Now;
            decimal maas = 0;
            string departman = "Belirtilmedi";
            int rolID = 2;

           
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) ||
                string.IsNullOrWhiteSpace(tc) || string.IsNullOrWhiteSpace(telefon) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(adres) ||
                string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (!Regex.IsMatch(tc, @"^\d{11}$"))
            {
                MessageBox.Show("TC Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.", "Geçersiz TC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Lütfen geçerli bir e-posta adresi giriniz.", "Geçersiz E-Posta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(VeritabaniIslemleri.BaglantiDizesi))
            {
                try
                {
                    baglanti.Open();

                    
                    string kontrolSorgusu = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi";
                    using (SqlCommand kontrolCmd = new SqlCommand(kontrolSorgusu, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                        int kullaniciSayisi = (int)kontrolCmd.ExecuteScalar();

                        if (kullaniciSayisi > 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı zaten kullanılmakta. Lütfen farklı bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    
                    using (SqlTransaction tran = baglanti.BeginTransaction())
                    {
                        try
                        {
                           
                            string kullaniciSorgu = @"INSERT INTO Kullanicilar (KullaniciAdi, Sifre, RolID, AktifMi, KayitTarihi) 
                                                  VALUES (@KullaniciAdi, @Sifre, @RolID, 1, GETDATE()); 
                                                  SELECT SCOPE_IDENTITY();";

                            SqlCommand cmdKullanici = new SqlCommand(kullaniciSorgu, baglanti, tran);
                            cmdKullanici.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                            cmdKullanici.Parameters.AddWithValue("@Sifre", sifre);
                            cmdKullanici.Parameters.AddWithValue("@RolID", rolID);

                            int yeniKullaniciID = Convert.ToInt32(cmdKullanici.ExecuteScalar());

                           
                            string personelSorgu = @"INSERT INTO Personeller (KullaniciID, Ad, Soyad, TCKimlikNo, DogumTarihi, Telefon, Email, Adres, IseGirisTarihi, Maas, Departman) 
                                                 VALUES (@KullaniciID, @Ad, @Soyad, @TC, @DogumTarihi, @Telefon, @Email, @Adres, @IseGirisTarihi, @Maas, @Departman)";

                            SqlCommand cmdPersonel = new SqlCommand(personelSorgu, baglanti, tran);
                            cmdPersonel.Parameters.AddWithValue("@KullaniciID", yeniKullaniciID);
                            cmdPersonel.Parameters.AddWithValue("@Ad", ad);
                            cmdPersonel.Parameters.AddWithValue("@Soyad", soyad);
                            cmdPersonel.Parameters.AddWithValue("@TC", tc);
                            cmdPersonel.Parameters.AddWithValue("@DogumTarihi", dogumTarihi);
                            cmdPersonel.Parameters.AddWithValue("@Telefon", telefon);
                            cmdPersonel.Parameters.AddWithValue("@Email", email);
                            cmdPersonel.Parameters.AddWithValue("@Adres", adres);
                            cmdPersonel.Parameters.AddWithValue("@IseGirisTarihi", iseGirisTarihi);
                            cmdPersonel.Parameters.AddWithValue("@Maas", maas);
                            cmdPersonel.Parameters.AddWithValue("@Departman", departman);

                            cmdPersonel.ExecuteNonQuery();

                            tran.Commit();

                            MessageBox.Show("Personel başarıyla kaydedildi.\nVarsayılan şifre: " + sifre, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                          

                        }
                        catch (Exception ex2)
                        {
                            tran.Rollback();
                            MessageBox.Show("Veritabanı işlem hatası: " + ex2.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Personel ekleme formunu kapatmak istiyor musunuz?", "Form Kapatılsın mı?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                this.Close();
            }
        }

       
        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTc.Clear();
            mskTelefon.Clear();
            txtEmail.Clear();
            rchAdres.Clear();
            txtKullaniciAdi.Clear();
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
