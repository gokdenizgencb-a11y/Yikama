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
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen Ad Soyad, Telefon ve Şifre alanlarını doldurun.");
                return;
            }

            string sifre = otohaliyikama.Sha256Sifrele(txtSifre.Text.Trim());

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    
                    string kontrolSorgu = "SELECT COUNT(*) FROM musteriler WHERE telefon = @tel";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSorgu, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        int kayitSayisi = Convert.ToInt32(kontrolCmd.ExecuteScalar());
                        if (kayitSayisi > 0)
                        {
                            MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
                            return;
                        }
                    }

                    string sorgu = "INSERT INTO musteriler (ad_soyad, telefon, adres, sifre) VALUES (@ad, @tel, @adres, @sifre)";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        komut.Parameters.AddWithValue("@sifre", sifre);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kaydınız başarıyla oluşturuldu! Telefon numaranız ve şifrenizle giriş yapabilirsiniz.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            btnKaydet_Click(sender, e);
        }
    }
}