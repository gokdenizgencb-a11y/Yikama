using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmMusteriler : Form
    {
        int seciliId = 0;

        public FrmMusteriler()
        {
            InitializeComponent();
            txtAra.TextChanged += (s, e) => MusterileriListele(txtAra.Text.Trim());
        }

        private void FrmMusteriler_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void MusterileriListele(string arama = "")
        {
            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "SELECT id AS 'ID', ad_soyad AS 'Ad Soyad', telefon AS 'Telefon', adres AS 'Adres' FROM musteriler";
                    if (!string.IsNullOrEmpty(arama))
                    {
                        sorgu += " WHERE ad_soyad LIKE @ara OR telefon LIKE @ara";
                    }
                    sorgu += " ORDER BY id DESC";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        if (!string.IsNullOrEmpty(arama))
                            komut.Parameters.AddWithValue("@ara", "%" + arama + "%");

                        MySqlDataAdapter adaptor = new MySqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);
                        dgvMusteriler.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Ad Soyad ve Telefon alanları zorunludur.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO musteriler (ad_soyad, telefon, adres, sifre) VALUES (@ad, @tel, @adres, '1234')";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Müşteri eklendi.");
                Temizle();
                MusterileriListele();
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
                MessageBox.Show("Lütfen tablodan güncellenecek müşteriyi seçin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "UPDATE musteriler SET ad_soyad=@ad, telefon=@tel, adres=@adres WHERE id=@id";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        komut.Parameters.AddWithValue("@id", seciliId);
                        komut.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Müşteri bilgileri güncellendi.");
                Temizle();
                MusterileriListele();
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
                MessageBox.Show("Lütfen tablodan silinecek müşteriyi seçin.");
                return;
            }

            if (MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                    {
                        baglanti.Open();
                        string sorgu = "DELETE FROM musteriler WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliId);
                            komut.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Müşteri silindi.");
                    Temizle();
                    MusterileriListele();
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

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["ID"].Value);
                txtAdSoyad.Text = satir.Cells["Ad Soyad"].Value.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                txtAdres.Text = satir.Cells["Adres"].Value.ToString();
            }
        }

        private void btnEkle_Click_1(object sender, EventArgs e) { btnEkle_Click(sender, e); }
        private void btnGuncelle_Click_1(object sender, EventArgs e) { btnGuncelle_Click(sender, e); }
        private void btnSil_Click_1(object sender, EventArgs e) { btnSil_Click(sender, e); }
        private void btnTemizle_Click_1(object sender, EventArgs e) { btnTemizle_Click(sender, e); }
        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e) { dgvMusteriler_CellClick(sender, e); }
        private void txtTelefon_TextChanged(object sender, EventArgs e) { }
        private void txtAra_TextChanged_1(object sender, EventArgs e) { }
        private void txtAdSoyad_TextChanged(object sender, EventArgs e) { }
        private void txtAdres_TextChanged(object sender, EventArgs e) { }
    }
}