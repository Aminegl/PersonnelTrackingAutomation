using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonelTakipSistemii
{
    internal class VeritabaniIslemleri
    {
        public static string BaglantiDizesi = "Server=AM1NE\\SQLEXPRESS03;Database=PersonelOtomasyonDB;Integrated Security=True;";

        // BAĞLANTI TEST METODU
        public static bool BaglantiTesti()
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiDizesi))
            {
                try
                {
                    baglanti.Open();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message,
                                  "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // VERİ GETİRME METODU
        public static DataTable VeriGetir(string sorgu, SqlParameter[] parametreler = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection baglanti = new SqlConnection(BaglantiDizesi))
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    if (parametreler != null)
                        komut.Parameters.AddRange(parametreler);

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    HataLogla(ex, "VeriGetir metodu");
                    MessageBox.Show("Veri getirilirken hata: " + ex.Message,
                                  "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }

        // SQL SORGUSU ÇALIŞTIRMA
        public static bool SQLCalistir(string sorgu, SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiDizesi))
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    if (parametreler != null)
                        komut.Parameters.AddRange(parametreler);

                    int etkilenenSatir = komut.ExecuteNonQuery();
                    return etkilenenSatir > 0;
                }
                catch (Exception ex)
                {
                    HataLogla(ex, "SQLCalistir metodu");
                    MessageBox.Show("SQL sorgusu çalıştırılırken hata: " + ex.Message,
                                  "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // KULLANICI GİRİŞ KONTROL
        public static (bool success, int rolID, int kullaniciID) KullaniciGirisKontrol(string kullaniciAdi, string sifre)
        {
            string sorgu = @"SELECT RolID, KullaniciID FROM Kullanicilar 
                           WHERE KullaniciAdi = @KullaniciAdi 
                           AND Sifre = @Sifre 
                           AND AktifMi = 1";

            using (SqlConnection baglanti = new SqlConnection(BaglantiDizesi))
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@Sifre", sifre);

                    using (SqlDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int rolID = reader.GetInt32(0);
                            int kullaniciID = reader.GetInt32(1);
                            return (true, rolID, kullaniciID);
                        }
                    }
                }
                catch (Exception ex)
                {
                    HataLogla(ex, "KullaniciGirisKontrol");
                }
            }
            return (false, 0, 0);
        }

        // PERSONEL BİLGİLERİNİ GETİR
        public static DataTable PersonelBilgileriGetir(int kullaniciID)
        {
            try
            {
                string sorgu = @"SELECT 
                        p.PersonelID,
                        p.Ad,
                        p.Soyad,
                        p.TCKimlikNo,
                        p.Telefon,
                        p.Email,
                        p.Adres,
                        p.Departman,
                        p.Maas,
                        p.DogumTarihi,
                        p.IseGirisTarihi
                    FROM Personeller p
                    INNER JOIN Kullanicilar k ON p.KullaniciID = k.KullaniciID
                    WHERE p.KullaniciID = @KullaniciID
                    AND k.AktifMi = 1"; // Sadece aktif kullanıcılar

                SqlParameter[] parametreler = {
            new SqlParameter("@KullaniciID", kullaniciID)
        };

                DataTable dt = VeriGetir(sorgu, parametreler);

                // DEBUG: Bu kısmı sorun çözülünce kaldırabilirsiniz
                if (dt == null || dt.Rows.Count == 0)
                {
                    HataLogla(new Exception($"Personel bulunamadı! KullanıcıID: {kullaniciID}"),
                            "PersonelBilgileriGetir-Hata");
                }

                return dt;
            }
            catch (Exception ex)
            {
                HataLogla(ex, "PersonelBilgileriGetir");
                throw; // Hatayı bir üst katmana fırlatıyoruz
            }
        }

        // İZİN TALEBİ OLUŞTUR
        public static bool IzinTalebiOlustur(int personelID, int izinTuruID,
                                            DateTime baslangic, DateTime bitis, string aciklama)
        {
            string sorgu = @"INSERT INTO IzinTalepleri 
                           (PersonelID, IzinTuruID, BaslangicTarihi, BitisTarihi, 
                            TalepTarihi, Durum, Aciklama)
                           VALUES
                           (@PersonelID, @IzinTuruID, @Baslangic, @Bitis, 
                            GETDATE(), 'Bekliyor', @Aciklama)";

            SqlParameter[] parametreler = {
                new SqlParameter("@PersonelID", personelID),
                new SqlParameter("@IzinTuruID", izinTuruID),
                new SqlParameter("@Baslangic", baslangic),
                new SqlParameter("@Bitis", bitis),
                new SqlParameter("@Aciklama", aciklama ?? (object)DBNull.Value)
            };

            return SQLCalistir(sorgu, parametreler);
        }

        // ŞİFRE GÜNCELLE
        public static bool SifreGuncelle(int kullaniciID, string yeniSifre)
        {
            string sorgu = @"UPDATE Kullanicilar SET Sifre = @YeniSifre 
                           WHERE KullaniciID = @KullaniciID";

            SqlParameter[] parametreler = {
                new SqlParameter("@YeniSifre", yeniSifre),
                new SqlParameter("@KullaniciID", kullaniciID)
            };

            return SQLCalistir(sorgu, parametreler);
        }

        // HATA LOGLAMA
        public static void HataLogla(Exception ex, string metodAdi)
        {
            string sorgu = @"INSERT INTO Loglar 
                    (KullaniciID, Islem, Detay, Tarih)
                    VALUES
                    (0, @Islem, @Detay, GETDATE())";

            SqlParameter[] parametreler = {
        new SqlParameter("@Islem", "Hata: " + metodAdi),
        new SqlParameter("@Detay", ex.Message)
    };

            SQLCalistir(sorgu, parametreler);
        }

        // ŞİFRE HASHLEME (Opsiyonel - Kullanmak isterseniz)
        public static string Hashle(string sifre)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }


        public static DataTable TumIzinTalepleriniGetir()
        {
            string sorgu = @"
        SELECT 
            t.TalepID,
            p.Ad + ' ' + p.Soyad AS PersonelAdi,
            it.TurAdi,
            t.BaslangicTarihi,
            t.BitisTarihi,
            t.TalepTarihi,
            t.Durum,
            t.Aciklama,
            t.YoneticiNotu
        FROM IzinTalepleri t
        INNER JOIN Personeller p ON t.PersonelID = p.PersonelID
        INNER JOIN IzinTurleri it ON t.IzinTuruID = it.IzinTuruID
        ORDER BY t.TalepTarihi DESC";

            return VeriGetir(sorgu);
        }
        public static bool IzinDurumunuGuncelle(int talepID, string yeniDurum, int yoneticiID, string yoneticiNotu)
        {
            string sorgu = @"
        UPDATE IzinTalepleri 
        SET Durum = @Durum, 
            YoneticiID = @YoneticiID, 
            YoneticiNotu = @YoneticiNotu 
        WHERE TalepID = @TalepID";

            SqlParameter[] parametreler = {
        new SqlParameter("@Durum", yeniDurum),
        new SqlParameter("@YoneticiID", yoneticiID),
        new SqlParameter("@YoneticiNotu", yoneticiNotu ?? (object)DBNull.Value),
        new SqlParameter("@TalepID", talepID)
    };

            return SQLCalistir(sorgu, parametreler);
        }


        public static DataTable TumPersonelleriGetir()
        {
            string sorgu = @"SELECT 
                        PersonelID, Ad, Soyad, TCKimlikNo, Telefon, Email, Adres, Departman, Maas, DogumTarihi, IseGirisTarihi 
                     FROM Personeller
                     ORDER BY Ad, Soyad";

            return VeriGetir(sorgu);
        }
    }
    




}
