using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmHaliYikama : Form
    {
        int seciliIslemId = 0;

        public FrmHaliYikama()
        {
            InitializeComponent();
            dgvHaliYikama.CellClick += dgvHaliYikama_CellClick;
            txtMetrekare.TextChanged += ToplamHesapla;
            txtBirimFiyat.TextChanged += ToplamHesapla;
        }

        private void FrmHaliYikama_Load(object sender, EventArgs e)
        {
            ListeleriDoldur();
            MusterileriYukle();
            HaliYikamaListele();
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
            cmbDurum.Items.AddRange(new string[] {
                "Alındı",
                "Yıkamada",
                "Kurutmada",
                "Dağıtımda",
                "Teslim Edildi"
            });
            cmbDurum.SelectedIndex = 0;
        }

        private void MusterileriYukle()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "SELECT id, CONCAT(ad_soyad, ' (', telefon, ')') AS bilgi FROM musteriler ORDER BY ad_soyad ASC";
                    MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    adaptor.Fill(dt);

                    DataRow bosSatir = dt.NewRow();
                    bosSatir["id"] = 0;
                    bosSatir["bilgi"] = "-- Müşteri Seçiniz / Kayıtsız --";
                    dt.Rows.InsertAt(bosSatir, 0);

                    cmbMusteri.DisplayMember = "bilgi";
                    cmbMusteri.ValueMember = "id";
                    cmbMusteri.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void HaliYikamaListele(string arama = "")
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT h.id AS 'ID', h.musteri_id AS 'MusteriID',
                                     COALESCE(m.ad_soyad, 'Kayıtsız Müşteri') AS 'Müşteri',
                                     COALESCE(m.telefon, '-') AS 'Telefon',
                                     h.hali_turu AS 'Halı Türü', h.adet AS 'Adet',
                                     h.metrekare AS 'm²', h.birim_fiyat AS 'Birim Fiyat',
                                     h.toplam_tutar AS 'Toplam Tutar', h.durum AS 'Durum',
                                     h.alim_tarihi AS 'Alım Tarihi', h.teslim_tarihi AS 'Teslim Tarihi'
                                     FROM hali_yikama h
                                     LEFT JOIN musteriler m ON h.musteri_id = m.id
                                     WHERE m.ad_soyad LIKE @ara OR m.telefon LIKE @ara OR h.hali_turu LIKE @ara
                                     ORDER BY h.id DESC";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ara", "%" + arama + "%");
                        MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);
                        dgvHaliYikama.DataSource = tablo;

                        if (dgvHaliYikama.Columns["MusteriID"] != null)
                            dgvHaliYikama.Columns["MusteriID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void cmbHaliTuru_SelectedIndexChanged(object sender, EventArgs e)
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
        }

        private void ToplamHesapla(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) &&
                decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat))
            {
                txtToplamTutar.Text = (m2 * birimFiyat).ToString("0.##");
            }
            else
            {
                txtToplamTutar.Text = "0";
            }
        }

        private void AlanlariTemizle()
        {
            seciliIslemId = 0;
            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            cmbHaliTuru.SelectedIndex = 0;
            txtAdet.Text = "1";
            txtMetrekare.Clear();
            txtToplamTutar.Text = "0";
            cmbDurum.SelectedIndex = 0;
            txtMetrekare.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir halı adedi girin.");
                return;
            }

            if (!decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) || m2 <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir metrekare değeri girin.");
                return;
            }

            if (!decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat) || birimFiyat <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir birim fiyat girin.");
                return;
            }

            decimal toplamTutar = m2 * birimFiyat;

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string teslimDegeri = cmbDurum.Text == "Teslim Edildi" ? "NOW()" : "NULL";
                    string sorgu = $@"INSERT INTO hali_yikama 
                                      (musteri_id, hali_turu, adet, metrekare, birim_fiyat, toplam_tutar, durum, teslim_tarihi) 
                                      VALUES (@musteriId, @haliTuru, @adet, @m2, @birimFiyat, @toplamTutar, @durum, {teslimDegeri})";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@musteriId", musteriId == 0 ? (object)DBNull.Value : musteriId);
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
                AlanlariTemizle();
                HaliYikamaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void dgvHaliYikama_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvHaliYikama.Rows[e.RowIndex];
                seciliIslemId = Convert.ToInt32(satir.Cells["ID"].Value);

                if (satir.Cells["MusteriID"].Value == DBNull.Value)
                    cmbMusteri.SelectedValue = 0;
                else
                    cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["MusteriID"].Value);

                cmbHaliTuru.Text = satir.Cells["Halı Türü"].Value.ToString();
                txtAdet.Text = satir.Cells["Adet"].Value.ToString();
                txtMetrekare.Text = satir.Cells["m²"].Value.ToString();
                txtBirimFiyat.Text = satir.Cells["Birim Fiyat"].Value.ToString();
                txtToplamTutar.Text = satir.Cells["Toplam Tutar"].Value.ToString();
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliIslemId == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek işlemi seçin.");
                return;
            }

            if (!int.TryParse(txtAdet.Text.Trim(), out int adet) ||
                !decimal.TryParse(txtMetrekare.Text.Replace('.', ','), out decimal m2) ||
                !decimal.TryParse(txtBirimFiyat.Text.Replace('.', ','), out decimal birimFiyat))
            {
                MessageBox.Show("Lütfen adet, metrekare ve birim fiyat alanlarını kontrol edin.");
                return;
            }

            decimal toplamTutar = m2 * birimFiyat;

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string teslimSql = cmbDurum.Text == "Teslim Edildi"
                        ? "COALESCE(teslim_tarihi, NOW())"
                        : "NULL";

                    string sorgu = $@"UPDATE hali_yikama 
                                      SET musteri_id=@musteriId, hali_turu=@haliTuru, adet=@adet, 
                                          metrekare=@m2, birim_fiyat=@birimFiyat, toplam_tutar=@toplamTutar, 
                                          durum=@durum, teslim_tarihi={teslimSql}
                                      WHERE id=@id";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@musteriId", musteriId == 0 ? (object)DBNull.Value : musteriId);
                        komut.Parameters.AddWithValue("@haliTuru", cmbHaliTuru.Text);
                        komut.Parameters.AddWithValue("@adet", adet);
                        komut.Parameters.AddWithValue("@m2", m2);
                        komut.Parameters.AddWithValue("@birimFiyat", birimFiyat);
                        komut.Parameters.AddWithValue("@toplamTutar", toplamTutar);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.Parameters.AddWithValue("@id", seciliIslemId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Halı yıkama kaydı güncellendi.");
                AlanlariTemizle();
                HaliYikamaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliIslemId == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek işlemi seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili halı yıkama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                    {
                        baglanti.Open();
                        string sorgu = "DELETE FROM hali_yikama WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliIslemId);
                            komut.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Kayıt silindi.");
                    AlanlariTemizle();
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
            AlanlariTemizle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            HaliYikamaListele(txtAra.Text.Trim());
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbHaliTuru_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtAdet_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMetrekare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBirimFiyat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtToplamTutar_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click_1(object sender, EventArgs e)
        {

        }

        private void btnGuncelle_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {

        }

        private void btnTemizle_Click_1(object sender, EventArgs e)
        {

        }

        private void dgvHaliYikama_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtAra_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}