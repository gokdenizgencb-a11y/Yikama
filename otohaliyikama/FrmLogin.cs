using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmLogin : Form
    {
        int hataliGiris = 0;

        public FrmLogin()
        {
            InitializeComponent();
            GirisTurleriniDoldur();
        }

        private void GirisTurleriniDoldur()
        {
            cmbGirisTuru.Items.Clear();
            cmbGirisTuru.Items.Add("Yönetici / Personel");
            cmbGirisTuru.Items.Add("Müşteri");
            cmbGirisTuru.SelectedIndex = 0;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullanici.Text.Trim();
            string hamSifre = txtSifre.Text.Trim();

            if (string.IsNullOrWhiteSpace(kullanici) || string.IsNullOrWhiteSpace(hamSifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı/telefon ve şifre alanlarını doldurun.");
                return;
            }

            string sifre = otohaliyikama.Sha256Sifrele(hamSifre);

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    // 1. Seçenek: Yönetici / Personel Girişi
                    if (cmbGirisTuru.SelectedIndex == 0)
                    {
                        string adminSorgu = "SELECT id, ad_soyad FROM kullanicilar WHERE kullanici_adi = @kadi AND sifre = @sifre";
                        using (MySqlCommand cmdAdmin = new MySqlCommand(adminSorgu, baglanti))
                        {
                            cmdAdmin.Parameters.AddWithValue("@kadi", kullanici);
                            cmdAdmin.Parameters.AddWithValue("@sifre", sifre);

                            using (MySqlDataReader drAdmin = cmdAdmin.ExecuteReader())
                            {
                                if (drAdmin.Read())
                                {
                                    Oturum.AdSoyad = drAdmin["ad_soyad"].ToString();
                                    Form1 anaForm = new Form1();
                                    this.Hide();
                                    anaForm.ShowDialog();

                                    // Ana menü kapatıldığında giriş ekranına geri dön
                                    Oturum.AdSoyad = "";
                                    txtSifre.Clear();
                                    hataliGiris = 0;
                                    this.Show();
                                    return;
                                }
                            }
                        }
                    }
                    // 2. Seçenek: Müşteri Girişi
                    else
                    {
                        string musteriSorgu = "SELECT id, ad_soyad FROM musteriler WHERE telefon = @tel AND sifre = @sifre";
                        using (MySqlCommand cmdMusteri = new MySqlCommand(musteriSorgu, baglanti))
                        {
                            cmdMusteri.Parameters.AddWithValue("@tel", kullanici);
                            cmdMusteri.Parameters.AddWithValue("@sifre", sifre);

                            using (MySqlDataReader drMusteri = cmdMusteri.ExecuteReader())
                            {
                                if (drMusteri.Read())
                                {
                                    Oturum.MusteriId = Convert.ToInt32(drMusteri["id"]);
                                    Oturum.AdSoyad = drMusteri["ad_soyad"].ToString();
                                    FrmMusteriPaneli musteriPanel = new FrmMusteriPaneli();
                                    this.Hide();
                                    musteriPanel.ShowDialog();

                                    // Müşteri paneli kapatıldığında giriş ekranına geri dön
                                    Oturum.MusteriId = 0;
                                    Oturum.AdSoyad = "";
                                    txtSifre.Clear();
                                    hataliGiris = 0;
                                    this.Show();
                                    return;
                                }
                            }
                        }
                    }
                }

                // Eşleşme bulunamazsa hatalı giriş sayacını artır
                hataliGiris++;
                if (hataliGiris >= 3)
                {
                    MessageBox.Show("3 kez hatalı giriş yaptınız! Güvenlik nedeniyle uygulama kapatılıyor.", "Güvenlik Kilidi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show($"Kullanıcı bilgisi veya şifre hatalı! Kalan deneme hakkı: {3 - hataliGiris}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnGiris_Click_1(object sender, EventArgs e)
        {
            btnGiris_Click(sender, e);
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmMusteriKayit kayitForm = new FrmMusteriKayit();
            kayitForm.ShowDialog();
        }

        private void btnKayitOl_Click_1(object sender, EventArgs e)
        {
            btnKayitOl_Click(sender, e);
        }

        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            btnKayitOl_Click(sender, e);
        }

        private void cmbGirisTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lnkSifremiUnuttum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmSifreSifirla frm = new FrmSifreSifirla();
            frm.ShowDialog();
        }
    }
}