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
    public partial class frmPersonel : Form
    {
        private int _personelID;
        private int _kullaniciID;
        public frmPersonel(int kullaniciID)
        {
            InitializeComponent();
            _kullaniciID = kullaniciID;

            btnMenuToggle.BringToFront();
            pnlMenu.Visible = false;

        }

        private void frmPersonel_Load(object sender, EventArgs e)
        {


            try
            {
                DataTable dt = VeritabaniIslemleri.PersonelBilgileriGetir(_kullaniciID);

                if (dt != null && dt.Rows.Count > 0)
                {
                    _personelID = Convert.ToInt32(dt.Rows[0]["PersonelID"]);

                    
                    txtAdSoyad.Text = $"{dt.Rows[0]["Ad"]} {dt.Rows[0]["Soyad"]}";
                    txtDepartman.Text = dt.Rows[0]["Departman"].ToString();
                    txtTCKimlikNo.Text = dt.Rows[0]["TCKimlikNo"].ToString();
                    txtTelefon.Text = dt.Rows[0]["Telefon"].ToString();
                    txtEmail.Text = dt.Rows[0]["Email"].ToString();
                    txtAdres.Text = dt.Rows[0]["Adres"].ToString();
                    txtMaas.Text = dt.Rows[0]["Maas"].ToString();

                   
                    if (!Convert.IsDBNull(dt.Rows[0]["DogumTarihi"]))
                        dtpDogumTarihi.Value = Convert.ToDateTime(dt.Rows[0]["DogumTarihi"]);

                    if (!Convert.IsDBNull(dt.Rows[0]["IseGirisTarihi"]))
                        dtpIseGirisTarihi.Value = Convert.ToDateTime(dt.Rows[0]["IseGirisTarihi"]);

                    lblHosgeldin.Text = $"Hoşgeldiniz {dt.Rows[0]["Ad"]}";
                }
                else
                {
                    MessageBox.Show("Personel bilgileri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                VeritabaniIslemleri.HataLogla(ex, "frmPersonel_Load");
            }
        



    }

        private void lblHosgeldin_Click(object sender, EventArgs e)
        {

        }

        private void btnMenuToggle_Click(object sender, EventArgs e)
        {
            pnlMenu.Visible = !pnlMenu.Visible;
        }

        private void btnBilgiGuncelle_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmPersonelBilgiGuncelle guncelleForm = new frmPersonelBilgiGuncelle(_personelID);
            guncelleForm.Show();
            this.Hide();
        }

        private void btnIzinTalebi_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTaleplerim talepForm = new frmTaleplerim(_personelID);
            talepForm.Show();
            this.Close();
        }

        private void btnTaleplerim_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTalepGoruntule talepGoruntuleForm = new frmTalepGoruntule(_personelID);
            talepGoruntuleForm.Show();
            this.Close();
        }

        private void btnSifreDegistir_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSifreDegistir sifreForm = new frmSifreDegistir(_personelID);
            sifreForm.ShowDialog(); 
            this.Show(); 
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Çıkmak istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                frmGiris girisForm = new frmGiris();
                girisForm.Show();
                this.Hide();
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
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;
        }
    }

}
