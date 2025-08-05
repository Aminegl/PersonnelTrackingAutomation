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

    public partial class frmGiris : Form
    {
        private bool sifreGorunuyor = false;
        public frmGiris()
        {
            InitializeComponent();
        }

        private void frmGiris_Load(object sender, EventArgs e)
        {
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.BackColor = Color.White;
            btnGiris.ForeColor = Color.Black;
            btnGiris.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnGiris.MouseEnter += Buton_MouseEnter;
            btnGiris.MouseLeave += Buton_MouseLeave;

           
            btnKayitOl.FlatStyle = FlatStyle.Flat;
            btnKayitOl.FlatAppearance.BorderSize = 0;
            btnKayitOl.BackColor = Color.White;
            btnKayitOl.ForeColor = Color.Black;
            btnKayitOl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnKayitOl.MouseEnter += Buton_MouseEnter;
            btnKayitOl.MouseLeave += Buton_MouseLeave;


            DataTable dtRoller = VeritabaniIslemleri.VeriGetir("SELECT RolID, RolAdi FROM Roller", null);
            cmbRol.DataSource = dtRoller;
            cmbRol.DisplayMember = "RolAdi";
            cmbRol.ValueMember = "RolID";
            cmbRol.SelectedIndex = -1;

            
            pbKullaniciGoster.Image = Properties.Resources.user;       
            pbSifreGoster.Image = Properties.Resources.eye_off;       

            
            txtSifre.PasswordChar = '*';

           
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(pbSifreGoster, "Şifreyi Göster/Gizle");
            toolTip.SetToolTip(pbKullaniciGoster, "Kullanıcı Adı");

            
            this.KeyPreview = true;
            this.KeyDown += (s, args) => {
                if (args.KeyCode == Keys.Enter)
                    args.SuppressKeyPress = true;
            };

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
             
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            var (success, rolID, kullaniciID) = VeritabaniIslemleri.KullaniciGirisKontrol(txtKullaniciAdi.Text, txtSifre.Text);

            if (success)
            {
                
                int secilenRolID = Convert.ToInt32(cmbRol.SelectedValue);
                if (rolID != secilenRolID)
                    
                {
                    MessageBox.Show("Bu rol ile giriş yapma yetkiniz yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                this.Hide();
                if (rolID == 1)  
                    new frmYoneticiPaneli(kullaniciID).Show();
                else if (rolID == 2) 
                    new frmPersonel(kullaniciID).Show();
            }
            else
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        

        private void pbSifreGoster_Click(object sender, EventArgs e)
        {
            sifreGorunuyor = !sifreGorunuyor;

            if (sifreGorunuyor)
            {
                txtSifre.PasswordChar = '\0'; 
                pbSifreGoster.Image = Properties.Resources.eye; 
            }
            else
            {
                txtSifre.PasswordChar = '*'; 
                pbSifreGoster.Image = Properties.Resources.eye_off; 
            }
        }

        private void pbCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnKayitOl_Click_1(object sender, EventArgs e)
        {
            this.Hide();  
            using (frmKayitOl kayitForm = new frmKayitOl())
            {
                kayitForm.StartPosition = FormStartPosition.CenterScreen;
                var result = kayitForm.ShowDialog();  
            }
            this.Show(); 
        }

        private void pbCikis_Click_1(object sender, EventArgs e)
        {

            DialogResult cevap = MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Buton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = ColorTranslator.FromHtml("#d4d4d4"); 
        }

        private void Buton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.White; 
        }

    }
}
