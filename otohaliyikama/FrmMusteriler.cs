using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public partial class FrmMusteriler : Form
    {
        int seciliMusteriId = 0;

        public FrmMusteriler()
        {
            InitializeComponent();
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;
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
                    string sorgu = @"SELECT id AS 'ID', ad_soyad AS 'Ad Soyad', telefon AS 'Telefon', 
                                     adres AS 'Adres', kayit_tarihi AS 'Kayıt Tarihi' 
                                     FROM musteriler 
                                     WHERE ad_soyad LIKE @ara OR telefon LIKE @ara 
                                     ORDER BY id DESC";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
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

        private void AlanlariTemizle()
        {
            seciliMusteriId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen müşteri adını ve soyadını girin.");
                return;
            }

            try
            {
                using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO musteriler (ad_soyad, telefon, adres) VALUES (@ad, @tel, @adres)";
                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri başarıyla kaydedildi.");
                AlanlariTemizle();
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];
                seciliMusteriId = Convert.ToInt32(satir.Cells["ID"].Value);
                txtAdSoyad.Text = satir.Cells["Ad Soyad"].Value.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                txtAdres.Text = satir.Cells["Adres"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek müşteriyi seçin.");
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
                        komut.Parameters.AddWithValue("@id", seciliMusteriId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri bilgileri güncellendi.");
                AlanlariTemizle();
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek müşteriyi seçin.");
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection baglanti = otohaliyikama.BaglantiAl())
                    {
                        baglanti.Open();
                        string sorgu = "DELETE FROM musteriler WHERE id=@id";
                        using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("@id", seciliMusteriId);
                            komut.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Müşteri silindi.");
                    AlanlariTemizle();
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
            AlanlariTemizle();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            MusterileriListele(txtAra.Text.Trim());
        }

        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void txtAdSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAdres_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAra_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}