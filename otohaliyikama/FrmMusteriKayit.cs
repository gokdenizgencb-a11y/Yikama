using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmMusteriKayit : Form
    {
        public FrmMusteriKayit()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string adres = txtAdres.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(telefon) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen Ad Soyad, Telefon ve Şifre alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    string kontrolSorgu = "SELECT COUNT(*) FROM musteriler WHERE telefon = @tel";
                    using (MySqlCommand kontrolKomut = new MySqlCommand(kontrolSorgu, baglanti))
                    {
                        kontrolKomut.Parameters.AddWithValue("@tel", telefon);
                        int varMi = Convert.ToInt32(kontrolKomut.ExecuteScalar());

                        if (varMi > 0)
                        {
                            MessageBox.Show("Bu telefon numarası zaten sistemde kayıtlı! Giriş ekranından giriş yapabilirsiniz.", "Kayıt Mevcut", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string ekleSorgu = "INSERT INTO musteriler (ad_soyad, telefon, adres, sifre) VALUES (@ad, @tel, @adres, @sifre)";
                    using (MySqlCommand ekleKomut = new MySqlCommand(ekleSorgu, baglanti))
                    {
                        ekleKomut.Parameters.AddWithValue("@ad", adSoyad);
                        ekleKomut.Parameters.AddWithValue("@tel", telefon);
                        ekleKomut.Parameters.AddWithValue("@adres", adres);
                        ekleKomut.Parameters.AddWithValue("@sifre", sifre);
                        ekleKomut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kaydınız başarıyla oluşturuldu! Telefon numaranız ve şifrenizle giriş yapabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            btnKaydet_Click(sender, e);
        }
    }
}