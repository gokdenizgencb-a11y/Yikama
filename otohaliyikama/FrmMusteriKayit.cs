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
            SorulariDoldur();

            // Telefon kutusunu en fazla 11 karakter ve sadece rakam olacak şekilde kilitle
            txtTelefon.MaxLength = 11;
            txtTelefon.KeyPress += TxtTelefon_KeyPress;
        }

        private void TxtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece rakamlara ve silme (Backspace) tuşuna izin ver
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SorulariDoldur()
        {
            cmbGuvenlikSorusu.Items.Clear();
            cmbGuvenlikSorusu.Items.AddRange(new string[] {
                "En sevdiğiniz hayvan nedir?",
                "İlk evcil hayvanınızın adı nedir?",
                "İlkokul öğretmeninizin adı nedir?",
                "En sevdiğiniz şehir neresidir?",
                "Annenizin kızlık soyadı nedir?"
            });
            cmbGuvenlikSorusu.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string telefon = txtTelefon.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(telefon) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                string.IsNullOrWhiteSpace(txtGuvenlikCevabi.Text))
            {
                MessageBox.Show("Lütfen tüm zorunlu alanları ve güvenlik cevabını doldurun.");
                return;
            }

            // 11 hane kontrolü (11'den az girildiyse kaydetmeyi durdur)
            if (telefon.Length != 11)
            {
                MessageBox.Show("Telefon numarası tam olarak 11 haneli olmalıdır! (Örn: 05XXXXXXXXX)", "Hatalı Telefon Numarası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }

            string sifre = otohaliyikama.Sha256Sifrele(txtSifre.Text.Trim());
            string gizliCevap = otohaliyikama.Sha256Sifrele(txtGuvenlikCevabi.Text.Trim().ToLower());

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    string kontrolSorgu = "SELECT COUNT(*) FROM musteriler WHERE telefon = @tel";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSorgu, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@tel", telefon);
                        if (Convert.ToInt32(kontrolCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
                            return;
                        }
                    }

                    string sorgu = @"INSERT INTO musteriler (ad_soyad, telefon, adres, sifre, guvenlik_sorusu, guvenlik_cevabi) 
                                     VALUES (@ad, @tel, @adres, @sifre, @soru, @cevap)";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tel", telefon);
                        komut.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        komut.Parameters.AddWithValue("@sifre", sifre);
                        komut.Parameters.AddWithValue("@soru", cmbGuvenlikSorusu.Text);
                        komut.Parameters.AddWithValue("@cevap", gizliCevap);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kaydınız başarıyla oluşturuldu!");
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