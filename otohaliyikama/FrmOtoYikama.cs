using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmOtoYikama : Form
    {
        int seciliIslemId = 0;

        public FrmOtoYikama()
        {
            InitializeComponent();
            dgvOtoYikama.CellClick += dgvOtoYikama_CellClick;
        }

        private void FrmOtoYikama_Load(object sender, EventArgs e)
        {
            ListeleriDoldur();
            MusterileriYukle();
            OtoYikamaListele();
        }

        private void ListeleriDoldur()
        {
            cmbAracTipi.Items.Clear();
            cmbAracTipi.Items.AddRange(new string[] { "Binek", "SUV / Jeep", "Hafif Ticari", "Minibüs" });
            cmbAracTipi.SelectedIndex = 0;

            cmbHizmetTuru.Items.Clear();
            cmbHizmetTuru.Items.AddRange(new string[] {
                "İç - Dış Yıkama",
                "Sadece Dış Yıkama",
                "Sadece İç Temizlik",
                "Detaylı İç Kuaför",
                "Pasta Cila",
                "Motor Yıkama"
            });
            cmbHizmetTuru.SelectedIndex = 0;

            cmbDurum.Items.Clear();
            cmbDurum.Items.AddRange(new string[] { "Bekliyor", "Yıkamada", "Hazır", "Teslim Edildi" });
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
                    bosSatir["bilgi"] = "-- Kayıtsız Müşteri --";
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

        private void OtoYikamaListele(string arama = "")
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT o.id AS 'ID', o.musteri_id AS 'MusteriID',
                                     COALESCE(m.ad_soyad, 'Kayıtsız Müşteri') AS 'Müşteri',
                                     o.plaka AS 'Plaka', o.arac_tipi AS 'Araç Tipi',
                                     o.hizmet_turu AS 'Hizmet', o.ucret AS 'Ücret',
                                     o.durum AS 'Durum', o.tarih AS 'Tarih'
                                     FROM oto_yikama o
                                     LEFT JOIN musteriler m ON o.musteri_id = m.id
                                     WHERE o.plaka LIKE @ara OR m.ad_soyad LIKE @ara
                                     ORDER BY o.id DESC";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ara", "%" + arama + "%");
                        MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);
                        dgvOtoYikama.DataSource = tablo;

                        if (dgvOtoYikama.Columns["MusteriID"] != null)
                            dgvOtoYikama.Columns["MusteriID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void cmbHizmetTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbHizmetTuru.Text)
            {
                case "İç - Dış Yıkama": txtUcret.Text = "350"; break;
                case "Sadece Dış Yıkama": txtUcret.Text = "200"; break;
                case "Sadece İç Temizlik": txtUcret.Text = "200"; break;
                case "Detaylı İç Kuaför": txtUcret.Text = "2500"; break;
                case "Pasta Cila": txtUcret.Text = "3000"; break;
                case "Motor Yıkama": txtUcret.Text = "400"; break;
            }
        }

        private void AlanlariTemizle()
        {
            seciliIslemId = 0;
            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            txtPlaka.Clear();
            cmbAracTipi.SelectedIndex = 0;
            cmbHizmetTuru.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            txtPlaka.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen araç plakasını girin.");
                return;
            }

            if (!decimal.TryParse(txtUcret.Text.Replace('.', ','), out decimal ucret))
            {
                MessageBox.Show("Lütfen geçerli bir ücret girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO oto_yikama (musteri_id, plaka, arac_tipi, hizmet_turu, ucret, durum) 
                                     VALUES (@musteriId, @plaka, @aracTipi, @hizmet, @ucret, @durum)";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@musteriId", musteriId == 0 ? (object)DBNull.Value : musteriId);
                        komut.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim().ToUpper());
                        komut.Parameters.AddWithValue("@aracTipi", cmbAracTipi.Text);
                        komut.Parameters.AddWithValue("@hizmet", cmbHizmetTuru.Text);
                        komut.Parameters.AddWithValue("@ucret", ucret);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Oto yıkama kaydı eklendi.");
                AlanlariTemizle();
                OtoYikamaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void dgvOtoYikama_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvOtoYikama.Rows[e.RowIndex];
                seciliIslemId = Convert.ToInt32(satir.Cells["ID"].Value);

                if (satir.Cells["MusteriID"].Value == DBNull.Value)
                    cmbMusteri.SelectedValue = 0;
                else
                    cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["MusteriID"].Value);

                txtPlaka.Text = satir.Cells["Plaka"].Value.ToString();
                cmbAracTipi.Text = satir.Cells["Araç Tipi"].Value.ToString();
                cmbHizmetTuru.Text = satir.Cells["Hizmet"].Value.ToString();
                txtUcret.Text = satir.Cells["Ücret"].Value.ToString();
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

            if (!decimal.TryParse(txtUcret.Text.Replace('.', ','), out decimal ucret))
            {
                MessageBox.Show("Lütfen geçerli bir ücret girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"UPDATE oto_yikama 
                                     SET musteri_id=@musteriId, plaka=@plaka, arac_tipi=@aracTipi, 
                                         hizmet_turu=@hizmet, ucret=@ucret, durum=@durum 
                                     WHERE id=@id";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        int musteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@musteriId", musteriId == 0 ? (object)DBNull.Value : musteriId);
                        komut.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim().ToUpper());
                        komut.Parameters.AddWithValue("@aracTipi", cmbAracTipi.Text);
                        komut.Parameters.AddWithValue("@hizmet", cmbHizmetTuru.Text);
                        komut.Parameters.AddWithValue("@ucret", ucret);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.Parameters.AddWithValue("@id", seciliIslemId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("İşlem güncellendi.");
                AlanlariTemizle();
                OtoYikamaListele();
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

            DialogResult onay = MessageBox.Show("Seçili oto yıkama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                    {
                        baglanti.Open();
                        string sorgu = "DELETE FROM oto_yikama WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliIslemId);
                            komut.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Kayıt silindi.");
                    AlanlariTemizle();
                    OtoYikamaListele();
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
            OtoYikamaListele(txtAra.Text.Trim());
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbAracTipi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbHizmetTuru_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtUcret_TextChanged(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtAra_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void FrmOtoYikama_Load_1(object sender, EventArgs e)
        {

        }
    }
}