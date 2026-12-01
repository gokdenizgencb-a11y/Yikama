using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmHaliYikama : Form
    {
        int seciliId = 0;

        public FrmHaliYikama()
        {
            InitializeComponent();
            cmbHaliTuru.SelectedIndexChanged += (s, e) => BirimFiyatGetir();
            txtMetrekare.TextChanged += (s, e) => ToplamHesapla();
            txtBirimFiyat.TextChanged += (s, e) => ToplamHesapla();
        }

        private void FrmHaliYikama_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            ListeleriDoldur();
            HaliYikamaListele();
        }

        private void MusterileriYukle()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "SELECT id, CONCAT(ad_soyad, ' (', telefon, ')') AS musteri_bilgi FROM musteriler ORDER BY ad_soyad ASC";
                    MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);

                    cmbMusteri.DisplayMember = "musteri_bilgi";
                    cmbMusteri.ValueMember = "id";
                    cmbMusteri.DataSource = tablo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenemedi: " + ex.Message);
            }
        }

        private void ListeleriDoldur()
        {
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

            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new string[] { "Alındı", "Yıkamada", "Kurutuluyor", "Paketlemede", "Teslim Edildi" });
            cmbDurum.SelectedIndex = 0;
        }

        private void BirimFiyatGetir()
        {
            switch (cmbHaliTuru.Text)
            {
                case "Makine Halısı": txtBirimFiyat.Text = "70"; break;
                case "Shaggy Halı": txtBirimFiyat.Text = "90"; break;
                case "Yün Halı": txtBirimFiyat.Text = "110"; break;
                case "Bambu Halı": txtBirimFiyat.Text = "120"; break;
                case "El Dokuma / İpek Halı": txtBirimFiyat.Text = "180"; break;
                case "Yolluk": txtBirimFiyat.Text = "65"; break;
            }
            ToplamHesapla();
        }

        private void ToplamHesapla()
        {
            if (decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) &&
                decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat))
            {
                txtToplamTutar.Text = (m2 * birimFiyat).ToString("0.00");
            }
            else
            {
                txtToplamTutar.Text = "0.00";
            }
        }

        private void HaliYikamaListele()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT h.id AS 'ID',
                                            h.musteri_id,
                                            IFNULL(m.ad_soyad, 'Kayıtsız Müşteri') AS 'Müşteri',
                                            h.hali_turu AS 'Halı Türü',
                                            h.adet AS 'Adet',
                                            h.metrekare AS 'Metrekare',
                                            h.birim_fiyat AS 'Birim Fiyat',
                                            h.toplam_tutar AS 'Toplam Tutar',
                                            h.durum AS 'Durum',
                                            h.alim_tarihi AS 'Alım Tarihi'
                                     FROM hali_yikama h
                                     LEFT JOIN musteriler m ON h.musteri_id = m.id
                                     ORDER BY h.id DESC";
                    MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvHaliYikama.DataSource = tablo;

                    if (dgvHaliYikama.Columns["musteri_id"] != null)
                        dgvHaliYikama.Columns["musteri_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            cmbHaliTuru.SelectedIndex = 0;
            txtAdet.Text = "1";
            txtMetrekare.Clear();
            txtToplamTutar.Text = "0.00";
            cmbDurum.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri seçin.");
                return;
            }

            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet girin.");
                return;
            }

            if (!decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) || m2 <= 0)
            {
                MessageBox.Show("Geçerli bir metrekare girin.");
                return;
            }

            decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat);
            decimal.TryParse(txtToplamTutar.Text.Replace('.', ','), out decimal toplamTutar);

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO hali_yikama (musteri_id, hali_turu, adet, metrekare, birim_fiyat, toplam_tutar, durum) 
                                     VALUES (@mid, @haliTuru, @adet, @m2, @birimFiyat, @toplamTutar, @durum)";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@haliTuru", cmbHaliTuru.Text);
                        komut.Parameters.AddWithValue("@adet", adet);
                        komut.Parameters.AddWithValue("@m2", m2);
                        komut.Parameters.AddWithValue("@birimFiyat", birimFiyat);
                        komut.Parameters.AddWithValue("@toplamTutar", toplamTutar);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Halı yıkama kaydı eklendi.");
                Temizle();
                HaliYikamaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek kaydı seçin.");
                return;
            }

            int.TryParse(txtAdet.Text.Trim(), out int adet);
            decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2);
            decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat);
            decimal.TryParse(txtToplamTutar.Text.Replace('.', ','), out decimal toplamTutar);

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"UPDATE hali_yikama 
                                     SET musteri_id=@mid, hali_turu=@haliTuru, adet=@adet, metrekare=@m2, birim_fiyat=@birimFiyat, toplam_tutar=@toplamTutar, durum=@durum 
                                     WHERE id=@id";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@haliTuru", cmbHaliTuru.Text);
                        komut.Parameters.AddWithValue("@adet", adet);
                        komut.Parameters.AddWithValue("@m2", m2);
                        komut.Parameters.AddWithValue("@birimFiyat", birimFiyat);
                        komut.Parameters.AddWithValue("@toplamTutar", toplamTutar);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.Parameters.AddWithValue("@id", seciliId);
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Halı yıkama kaydı güncellendi.");
                Temizle();
                HaliYikamaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek kaydı seçin.");
                return;
            }

            if (MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                    {
                        baglanti.Open();
                        string sorgu = "DELETE FROM hali_yikama WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliId);
                            komut.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Kayıt silindi.");
                    Temizle();
                    HaliYikamaListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvHaliYikama_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvHaliYikama.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["ID"].Value);
                if (satir.Cells["musteri_id"].Value != DBNull.Value)
                    cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["musteri_id"].Value);
                cmbHaliTuru.Text = satir.Cells["Halı Türü"].Value.ToString();
                txtAdet.Text = satir.Cells["Adet"].Value.ToString();
                txtMetrekare.Text = satir.Cells["Metrekare"].Value.ToString();
                txtBirimFiyat.Text = satir.Cells["Birim Fiyat"].Value.ToString();
                txtToplamTutar.Text = satir.Cells["Toplam Tutar"].Value.ToString();
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
            }
        }

        private void btnEkle_Click_1(object sender, EventArgs e) { btnEkle_Click(sender, e); }
        private void btnGuncelle_Click_1(object sender, EventArgs e) { btnGuncelle_Click(sender, e); }
        private void btnSil_Click_1(object sender, EventArgs e) { btnSil_Click(sender, e); }
        private void btnTemizle_Click_1(object sender, EventArgs e) { btnTemizle_Click(sender, e); }
        private void dgvHaliYikama_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvHaliYikama_CellClick(sender, e); }
        private void txtToplamTutar_TextChanged(object sender, EventArgs e) { }
        private void txtMetrekare_TextChanged(object sender, EventArgs e) { }
        private void txtBirimFiyat_TextChanged(object sender, EventArgs e) { }
        private void txtAra_TextChanged_1(object sender, EventArgs e) { }
        private void txtAdet_TextChanged(object sender, EventArgs e) { }
        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbHaliTuru_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}