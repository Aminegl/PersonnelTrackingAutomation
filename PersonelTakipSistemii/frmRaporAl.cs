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
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace PersonelTakipSistemii
{
    public partial class frmRaporAl : Form
    {
        private int kullaniciID;

        public frmRaporAl(int kullaniciID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frmRaporAl_Load(object sender, EventArgs e)
        {
            PersonelVerileriniGetir();
        }

        private void PersonelVerileriniGetir()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(VeritabaniIslemleri.BaglantiDizesi))
                {
                    string sorgu = "SELECT Ad, Soyad, TCKimlikNo, Telefon, Email, Departman, Maas FROM Personeller";
                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPersonelRapor.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri getirme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                excelApp = new Excel.Application();
                excelApp.Visible = true;

                workbook = excelApp.Workbooks.Add();
                worksheet = (Excel.Worksheet)workbook.Sheets[1];

                
                for (int i = 0; i < dgvPersonelRapor.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = dgvPersonelRapor.Columns[i].HeaderText;
                }

                
                for (int i = 0; i < dgvPersonelRapor.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvPersonelRapor.Columns.Count; j++)
                    {
                        var value = dgvPersonelRapor.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 2, j + 1] = value != null ? value.ToString() : "";
                    }
                }

                
                string dosyaYolu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\PersonelRaporu.xlsx";
                workbook.SaveAs(dosyaYolu);

                MessageBox.Show("Excel dosyası başarıyla masaüstüne kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel aktarım hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null)
                {
                    workbook.Close(false);
                    Marshal.ReleaseComObject(workbook);
                }
                if (excelApp != null)
                {
                    excelApp.Quit();
                    Marshal.ReleaseComObject(excelApp);
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }




        private void btnGeri_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                this.Hide();
                frmYoneticiPaneli frm = new frmYoneticiPaneli(this.kullaniciID);
                frm.Show();
            }
        }

        
    }
}

