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
    public partial class frmTalepGoruntule : Form
    {
        private int personelID;

        public frmTalepGoruntule(int _personelID)
        {
            InitializeComponent();
            personelID = _personelID;
        }

        private void frmTalepGoruntule_Load(object sender, EventArgs e)
        {
            dtpFiltreBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpFiltreBitis.Value = DateTime.Today;
            TalepVerileriniYukle();

            
            Button[] butonlar = { btnFiltrele, btnTumTalepler };

            foreach (var btn in butonlar)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = SystemColors.Control;
                btn.ForeColor = Color.Black;
                btn.MouseEnter += Buton_MouseEnter;
                btn.MouseLeave += Buton_MouseLeave;
            }
            dtpFiltreBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpFiltreBitis.Value = DateTime.Today;
            TalepVerileriniYukle(); 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            frmPersonel geriForm = new frmPersonel(personelID);
            geriForm.Show();
            this.Close();
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            TalepVerileriniYukle(dtpFiltreBaslangic.Value.Date, dtpFiltreBitis.Value.Date);
        }
        private void TalepVerileriniYukle(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            try
            {
                string sorgu = @"SELECT 
                                it.TalepID, 
                                tur.TurAdi AS 'İzin Türü',
                                it.BaslangicTarihi AS 'Başlangıç',
                                it.BitisTarihi AS 'Bitiş',
                                it.TalepTarihi AS 'Talep Tarihi',
                                it.Durum,
                                it.YoneticiNotu
                            FROM IzinTalepleri it
                            INNER JOIN IzinTurleri tur ON it.IzinTuruID = tur.IzinTuruID
                            WHERE it.PersonelID = @PersonelID";

                var parametreler = new List<SqlParameter>
                {
                    new SqlParameter("@PersonelID", personelID)
                };

                if (baslangicTarihi.HasValue && bitisTarihi.HasValue)
                {
                    sorgu += " AND it.TalepTarihi BETWEEN @Baslangic AND @Bitis";
                    parametreler.Add(new SqlParameter("@Baslangic", baslangicTarihi.Value));
                    parametreler.Add(new SqlParameter("@Bitis", bitisTarihi.Value));
                }

                DataTable dt = VeritabaniIslemleri.VeriGetir(sorgu, parametreler.ToArray());
                dgvTalepler.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    lblBilgiMesaji.Text = "Gösterilecek kayıt bulunamadı.";
                }
                else
                {
                    lblBilgiMesaji.Text = "";
                }

                DurumRenkle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void DurumRenkle()
        {
            foreach (DataGridViewRow row in dgvTalepler.Rows)
            {
                if (row.Cells["Durum"].Value != null)
                {
                    string durum = row.Cells["Durum"].Value.ToString();

                    switch (durum.ToLower())
                    {
                        case "onaylandı":
                            row.Cells["Durum"].Style.BackColor = Color.LightGreen;
                            break;
                        case "reddedildi":
                            row.Cells["Durum"].Style.BackColor = Color.IndianRed;
                            break;
                        case "bekliyor":
                        case "beklemede":
                            row.Cells["Durum"].Style.BackColor = Color.Khaki;
                            break;
                        default:
                            row.Cells["Durum"].Style.BackColor = Color.White;
                            break;
                    }
                }
            }
        }
        private void dtpFiltreBitis_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnTumTalepler_Click(object sender, EventArgs e)
        {
            TalepVerileriniYukle();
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
