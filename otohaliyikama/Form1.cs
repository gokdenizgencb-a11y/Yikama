using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            OzetBilgileriGetir();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OzetBilgileriGetir();
        }

        public void OzetBilgileriGetir()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();

                    // 1. Teslim edilmemiş aktif araç sayısı
                    MySqlCommand cmdArac = new MySqlCommand(
                        "SELECT COUNT(*) FROM oto_yikama WHERE durum != 'Teslim Edildi'", baglanti);
                    lblAktifArac.Text = "Yıkamadaki Araç: " + cmdArac.ExecuteScalar().ToString();

                    // 2. Teslim edilmemiş bekleyen halı adedi
                    MySqlCommand cmdHali = new MySqlCommand(
                        "SELECT COALESCE(SUM(adet), 0) FROM hali_yikama WHERE durum != 'Teslim Edildi'", baglanti);
                    lblBekleyenHali.Text = "Bekleyen Halı: " + cmdHali.ExecuteScalar().ToString() + " Adet";

                    // 3. Bugünkü toplam ciro (Oto + Halı)
                    MySqlCommand cmdOtoCiro = new MySqlCommand(
                        "SELECT COALESCE(SUM(ucret), 0) FROM oto_yikama WHERE DATE(tarih) = CURDATE()", baglanti);
                    decimal otoCiro = Convert.ToDecimal(cmdOtoCiro.ExecuteScalar());

                    MySqlCommand cmdHaliCiro = new MySqlCommand(
                        "SELECT COALESCE(SUM(toplam_tutar), 0) FROM hali_yikama WHERE DATE(alim_tarihi) = CURDATE()", baglanti);
                    decimal haliCiro = Convert.ToDecimal(cmdHaliCiro.ExecuteScalar());

                    lblGunlukCiro.Text = $"Günlük Ciro: {(otoCiro + haliCiro):N2} TL";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Özet veriler alınırken hata oluştu: " + ex.Message);
            }
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            FrmMusteriler frm = new FrmMusteriler();
            frm.ShowDialog();
            OzetBilgileriGetir();
        }

        private void btnOtoYikama_Click(object sender, EventArgs e)
        {
            FrmOtoYikama frm = new FrmOtoYikama();
            frm.ShowDialog();
            OzetBilgileriGetir();
        }

        private void btnHaliYikama_Click(object sender, EventArgs e)
        {
            FrmHaliYikama frm = new FrmHaliYikama();
            frm.ShowDialog();
            OzetBilgileriGetir();
        }
    }
}