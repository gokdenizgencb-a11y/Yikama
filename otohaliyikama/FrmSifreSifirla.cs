using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmSifreSifirla : Form
    {
        string dogrulananKullanici = "";
        int seciliHesapTuru = -1;

        public FrmSifreSifirla()
        {
            InitializeComponent();
            cmbHesapTuru.Items.Clear();
            cmbHesapTuru.Items.Add("Yönetici / Personel");
            cmbHesapTuru.Items.Add("Müşteri");
            cmbHesapTuru.SelectedIndex = 0;
        }

        private void btnSoruGetir_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullanici.Text.Trim();
            if (string.IsNullOrWhiteSpace(kullanici))
            {
                MessageBox.Show("Lütfen kullanıcı adınızı veya telefon numaranızı girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = cmbHesapTuru.SelectedIndex == 0
                        ? "SELECT guvenlik_sorusu FROM kullanicilar WHERE kullanici_adi = @kadi"
                        : "SELECT guvenlik_sorusu FROM musteriler WHERE telefon = @kadi";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kullanici);
                        object sonuc = komut.ExecuteScalar();

                        if (sonuc != null)
                        {
                            lblSoru.Text = "Soru: " + sonuc.ToString();
                            dogrulananKullanici = kullanici;
                            seciliHesapTuru = cmbHesapTuru.SelectedIndex;
                        }
                        else
                        {
                            lblSoru.Text = "Kayıt bulunamadı!";
                            dogrulananKullanici = "";
                            MessageBox.Show("Bu bilgilere ait bir hesap bulunamadı.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dogrulananKullanici) || dogrulananKullanici != txtKullanici.Text.Trim())
            {
                MessageBox.Show("Lütfen önce 'Soruyu Getir' butonuna basarak hesabınızı doğrulayın.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCevap.Text) || string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen güvenlik cevabını ve yeni şifrenizi girin.");
                return;
            }

            string girilenCevapHash = otohaliyikama.Sha256Sifrele(txtCevap.Text.Trim().ToLower());
            string yeniSifreHash = otohaliyikama.Sha256Sifrele(txtYeniSifre.Text.Trim());

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    string kontrolSorgu = seciliHesapTuru == 0
                        ? "SELECT COUNT(*) FROM kullanicilar WHERE kullanici_adi = @kadi AND guvenlik_cevabi = @cevap"
                        : "SELECT COUNT(*) FROM musteriler WHERE telefon = @kadi AND guvenlik_cevabi = @cevap";

                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSorgu, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@kadi", dogrulananKullanici);
                        kontrolCmd.Parameters.AddWithValue("@cevap", girilenCevapHash);

                        if (Convert.ToInt32(kontrolCmd.ExecuteScalar()) == 0)
                        {
                            MessageBox.Show("Güvenlik sorusu cevabı hatalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string guncelleSorgu = seciliHesapTuru == 0
                        ? "UPDATE kullanicilar SET sifre = @sifre WHERE kullanici_adi = @kadi"
                        : "UPDATE musteriler SET sifre = @sifre WHERE telefon = @kadi";

                    using (MySqlCommand guncelleCmd = new MySqlCommand(guncelleSorgu, baglanti))
                    {
                        guncelleCmd.Parameters.AddWithValue("@sifre", yeniSifreHash);
                        guncelleCmd.Parameters.AddWithValue("@kadi", dogrulananKullanici);
                        guncelleCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Şifreniz başarıyla sıfırlandı! Yeni şifrenizle giriş yapabilirsiniz.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre sıfırlama hatası: " + ex.Message);
            }
        }

        private void lblSoru_Click(object sender, EventArgs e)
        {
        }
    }
}