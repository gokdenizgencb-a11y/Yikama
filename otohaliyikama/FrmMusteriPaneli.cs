using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmMusteriPaneli : Form
    {
        decimal seciliOtoFiyat = 350;
        decimal seciliHaliBirimFiyat = 70;

        public FrmMusteriPaneli()
        {
            InitializeComponent();
            cmbOtoHizmet.SelectedIndexChanged += (s, e) => OtoFiyatGuncelle();
            cmbHaliTuru.SelectedIndexChanged += (s, e) => HaliFiyatGuncelle();
            txtMetrekare.TextChanged += (s, e) => HaliFiyatGuncelle();
        }

        private void FrmMusteriPaneli_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = "Hoş Geldiniz, " + Oturum.AdSoyad;
            ListeleriDoldur();
            SiparislerimiListele();
        }

        private void ListeleriDoldur()
        {
            cmbAracTipi.Items.Clear();
            cmbAracTipi.Items.AddRange(new string[] { "Binek", "SUV / Jeep", "Hafif Ticari", "Minibüs" });
            cmbAracTipi.SelectedIndex = 0;

            cmbOtoHizmet.Items.Clear();
            cmbOtoHizmet.Items.AddRange(new string[] {
                "İç - Dış Yıkama",
                "Sadece Dış Yıkama",
                "Sadece İç Temizlik",
                "Detaylı İç Kuaför",
                "Pasta Cila",
                "Motor Yıkama"
            });
            cmbOtoHizmet.SelectedIndex = 0;

            cmbHaliTuru.Items.Clear();
            cmbHaliTuru.Items.AddRange(new string[] {
                "Makine Halısı",
                "Shaggy Halı",
                "Yün Halı",
                "Bambu Halı",
                "El Dokuma / İpek Halı",
                "Yolluk"
            });
            cmbHaliTuru.SelectedIndex = 0;
        }

        private void OtoFiyatGuncelle()
        {
            switch (cmbOtoHizmet.Text)
            {
                case "İç - Dış Yıkama": seciliOtoFiyat = 350; break;
                case "Sadece Dış Yıkama": seciliOtoFiyat = 200; break;
                case "Sadece İç Temizlik": seciliOtoFiyat = 200; break;
                case "Detaylı İç Kuaför": seciliOtoFiyat = 2500; break;
                case "Pasta Cila": seciliOtoFiyat = 3000; break;
                case "Motor Yıkama": seciliOtoFiyat = 400; break;
            }
            lblOtoTutar.Text = $"Tutar: {seciliOtoFiyat:N2} TL";
        }

        private void HaliFiyatGuncelle()
        {
            switch (cmbHaliTuru.Text)
            {
                case "Makine Halısı": seciliHaliBirimFiyat = 70; break;
                case "Shaggy Halı": seciliHaliBirimFiyat = 90; break;
                case "Yün Halı": seciliHaliBirimFiyat = 110; break;
                case "Bambu Halı": seciliHaliBirimFiyat = 120; break;
                case "El Dokuma / İpek Halı": seciliHaliBirimFiyat = 180; break;
                case "Yolluk": seciliHaliBirimFiyat = 65; break;
            }

            if (decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) && m2 > 0)
            {
                decimal toplam = m2 * seciliHaliBirimFiyat;
                lblHaliTutar.Text = $"Tahmini Tutar: {toplam:N2} TL (Birim: {seciliHaliBirimFiyat} TL/m²)";
            }
            else
            {
                lblHaliTutar.Text = $"Birim Fiyat: {seciliHaliBirimFiyat} TL/m²";
            }
        }

        private void SiparislerimiListele()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT 'Oto Yıkama' AS 'Hizmet Alanı',
                                            CONCAT(plaka, ' - ', hizmet_turu) AS 'Sipariş Detayı',
                                            ucret AS 'Tutar',
                                            durum AS 'Durum',
                                            tarih AS 'Tarih'
                                     FROM oto_yikama WHERE musteri_id = @mid
                                     UNION ALL
                                     SELECT 'Halı Yıkama' AS 'Hizmet Alanı',
                                            CONCAT(hali_turu, ' (', adet, ' Adet - ', metrekare, ' m²)') AS 'Sipariş Detayı',
                                            toplam_tutar AS 'Tutar',
                                            durum AS 'Durum',
                                            alim_tarihi AS 'Tarih'
                                     FROM hali_yikama WHERE musteri_id = @mid
                                     ORDER BY Tarih DESC";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", Oturum.MusteriId);
                        MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);
                        dgvSiparislerim.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnOtoSiparis_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen araç plakanızı girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO oto_yikama (musteri_id, plaka, arac_tipi, hizmet_turu, ucret, durum) 
                                     VALUES (@mid, @plaka, @aracTipi, @hizmet, @ucret, 'Bekliyor')";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", Oturum.MusteriId);
                        komut.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim().ToUpper());
                        komut.Parameters.AddWithValue("@aracTipi", cmbAracTipi.Text);
                        komut.Parameters.AddWithValue("@hizmet", cmbOtoHizmet.Text);
                        komut.Parameters.AddWithValue("@ucret", seciliOtoFiyat);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oto yıkama talebiniz alındı! Durumunu sağdaki listeden takip edebilirsiniz.");
                txtPlaka.Clear();
                SiparislerimiListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş oluşturma hatası: " + ex.Message);
            }
        }

        private void btnHaliSiparis_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir halı adedi girin.");
                return;
            }

            if (!decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) || m2 <= 0)
            {
                MessageBox.Show("Lütfen tahmini metrekare bilgisini girin.");
                return;
            }

            decimal toplamTutar = m2 * seciliHaliBirimFiyat;

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO hali_yikama (musteri_id, hali_turu, adet, metrekare, birim_fiyat, toplam_tutar, durum) 
                                     VALUES (@mid, @haliTuru, @adet, @m2, @birimFiyat, @toplamTutar, 'Alındı')";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", Oturum.MusteriId);
                        komut.Parameters.AddWithValue("@haliTuru", cmbHaliTuru.Text);
                        komut.Parameters.AddWithValue("@adet", adet);
                        komut.Parameters.AddWithValue("@m2", m2);
                        komut.Parameters.AddWithValue("@birimFiyat", seciliHaliBirimFiyat);
                        komut.Parameters.AddWithValue("@toplamTutar", toplamTutar);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Halı yıkama talebiniz alındı! Ekibimiz adresinizden teslim alacaktır.");
                txtAdet.Text = "1";
                txtMetrekare.Clear();
                SiparislerimiListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş oluşturma hatası: " + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SiparislerimiListele();
        }

        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbAracTipi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbOtoHizmet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnOtoSiparis_Click_1(object sender, EventArgs e)
        {

        }

        private void lblOtoTutar_Click(object sender, EventArgs e)
        {

        }

        private void cmbHaliTuru_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAdet_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMetrekare_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHaliSiparis_Click_1(object sender, EventArgs e)
        {

        }

        private void btnYenile_Click_1(object sender, EventArgs e)
        {

        }

        private void dgvSiparislerim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblHaliTutar_Click(object sender, EventArgs e)
        {

        }
    }
}