using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            cmbGirisTuru.Items.Clear();
            cmbGirisTuru.Items.AddRange(new string[] { "Yönetici / Personel", "Müşteri" });
            cmbGirisTuru.SelectedIndex = 0;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullanici) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı/telefon ve şifre alanlarını doldurun.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    if (cmbGirisTuru.SelectedIndex == 0) // Yönetici / Personel Girişi
                    {
                        string sorgu = "SELECT COUNT(*) FROM kullanicilar WHERE kullanici_adi=@kadi AND sifre=@sifre";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@kadi", kullanici);
                            komut.Parameters.AddWithValue("@sifre", sifre);
                            int sonuc = Convert.ToInt32(komut.ExecuteScalar());

                            if (sonuc > 0)
                            {
                                this.Hide();
                                Form1 anaMenu = new Form1();
                                anaMenu.ShowDialog();
                                txtSifre.Clear();
                                this.Show();
                            }
                            else
                            {
                                MessageBox.Show("Hatalı yönetici kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else // Müşteri Girişi (Telefon + Şifre)
                    {
                        string sorgu = "SELECT id, ad_soyad, telefon FROM musteriler WHERE telefon=@tel AND sifre=@sifre LIMIT 1";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@tel", kullanici);
                            komut.Parameters.AddWithValue("@sifre", sifre);

                            using (MySqlDataReader dr = komut.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    Oturum.MusteriId = Convert.ToInt32(dr["id"]);
                                    Oturum.AdSoyad = dr["ad_soyad"].ToString();
                                    Oturum.Telefon = dr["telefon"].ToString();

                                    this.Hide();
                                    FrmMusteriPaneli musteriPaneli = new FrmMusteriPaneli();
                                    musteriPaneli.ShowDialog();
                                    txtSifre.Clear();
                                    this.Show();
                                }
                                else
                                {
                                    MessageBox.Show("Telefon numarası veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message);
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmMusteriKayit frm = new FrmMusteriKayit();
            frm.ShowDialog();
        }

        private void btnGiris_Click_1(object sender, EventArgs e)
        {
            btnGiris_Click(sender, e);
        }

        private void btnKayitOl_Click_1(object sender, EventArgs e)
        {
            btnKayitOl_Click(sender, e);
        }
    }
}