using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmOtoYikama : Form
    {
        int seciliId = 0;

        public FrmOtoYikama()
        {
            InitializeComponent();
            cmbHizmetTuru.SelectedIndexChanged += (s, e) => OtomatikFiyatGetir();
        }

        private void FrmOtoYikama_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            ListeleriDoldur();
            OtoYikamaListele();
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
            cmbDurum.Items.AddRange(new string[] { "Bekliyor", "Yıkamada", "Kurulanıyor", "Hazır", "Teslim Edildi" });
            cmbDurum.SelectedIndex = 0;
        }

        private void OtomatikFiyatGetir()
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

        private void OtoYikamaListele()
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"SELECT o.id AS 'ID',
                                            o.musteri_id,
                                            IFNULL(m.ad_soyad, 'Kayıtsız Müşteri') AS 'Müşteri',
                                            o.plaka AS 'Plaka',
                                            o.arac_tipi AS 'Araç Tipi',
                                            o.hizmet_turu AS 'Hizmet Türü',
                                            o.ucret AS 'Ücret',
                                            o.durum AS 'Durum',
                                            o.tarih AS 'Tarih'
                                     FROM oto_yikama o
                                     LEFT JOIN musteriler m ON o.musteri_id = m.id
                                     ORDER BY o.id DESC";
                    MySqlDataAdapter adaptor = new MySqlDataAdapter(sorgu, baglanti);
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    dgvOtoYikama.DataSource = tablo;

                    if (dgvOtoYikama.Columns["musteri_id"] != null)
                        dgvOtoYikama.Columns["musteri_id"].Visible = false;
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
            txtPlaka.Clear();
            cmbAracTipi.SelectedIndex = 0;
            cmbHizmetTuru.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null || string.IsNullOrWhiteSpace(txtPlaka.Text))
            {
                MessageBox.Show("Lütfen müşteri seçin ve plaka girin.");
                return;
            }

            if (!decimal.TryParse(txtUcret.Text.Replace('.', ','), out decimal ucret))
            {
                MessageBox.Show("Geçerli bir ücret girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO oto_yikama (musteri_id, plaka, arac_tipi, hizmet_turu, ucret, durum) 
                                     VALUES (@mid, @plaka, @aracTipi, @hizmet, @ucret, @durum)";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim().ToUpper());
                        komut.Parameters.AddWithValue("@aracTipi", cmbAracTipi.Text);
                        komut.Parameters.AddWithValue("@hizmet", cmbHizmetTuru.Text);
                        komut.Parameters.AddWithValue("@ucret", ucret);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Oto yıkama kaydı eklendi.");
                Temizle();
                OtoYikamaListele();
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

            if (!decimal.TryParse(txtUcret.Text.Replace('.', ','), out decimal ucret))
            {
                MessageBox.Show("Geçerli bir ücret girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = @"UPDATE oto_yikama 
                                     SET musteri_id=@mid, plaka=@plaka, arac_tipi=@aracTipi, hizmet_turu=@hizmet, ucret=@ucret, durum=@durum 
                                     WHERE id=@id";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@mid", cmbMusteri.SelectedValue);
                        komut.Parameters.AddWithValue("@plaka", txtPlaka.Text.Trim().ToUpper());
                        komut.Parameters.AddWithValue("@aracTipi", cmbAracTipi.Text);
                        komut.Parameters.AddWithValue("@hizmet", cmbHizmetTuru.Text);
                        komut.Parameters.AddWithValue("@ucret", ucret);
                        komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                        komut.Parameters.AddWithValue("@id", seciliId);
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Oto yıkama kaydı güncellendi.");
                Temizle();
                OtoYikamaListele();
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
                        string sorgu = "DELETE FROM oto_yikama WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliId);
                            komut.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Kayıt silindi.");
                    Temizle();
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
            Temizle();
        }

        private void dgvOtoYikama_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvOtoYikama.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["ID"].Value);
                if (satir.Cells["musteri_id"].Value != DBNull.Value)
                    cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["musteri_id"].Value);
                txtPlaka.Text = satir.Cells["Plaka"].Value.ToString();
                cmbAracTipi.Text = satir.Cells["Araç Tipi"].Value.ToString();
                cmbHizmetTuru.Text = satir.Cells["Hizmet Türü"].Value.ToString();
                txtUcret.Text = satir.Cells["Ücret"].Value.ToString();
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
            }
        }

        private void FrmOtoYikama_Load_1(object sender, EventArgs e) { FrmOtoYikama_Load(sender, e); }
        private void btnEkle_Click_1(object sender, EventArgs e) { btnEkle_Click(sender, e); }
        private void btnGuncelle_Click_1(object sender, EventArgs e) { btnGuncelle_Click(sender, e); }
        private void btnSil_Click_1(object sender, EventArgs e) { btnSil_Click(sender, e); }
        private void btnTemizle_Click_1(object sender, EventArgs e) { btnTemizle_Click(sender, e); }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvOtoYikama_CellClick(sender, e); }
        private void cmbHizmetTuru_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void txtUcret_TextChanged(object sender, EventArgs e) { }
        private void txtPlaka_TextChanged(object sender, EventArgs e) { }
        private void txtAra_TextChanged_1(object sender, EventArgs e) { }
        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbAracTipi_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}