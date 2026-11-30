using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace otohaliyikama
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();

            // Şimdilik test amaçlı kullanıcı adı: admin, şifre: 1234 yaptık
            if (kullaniciAdi == "admin" && sifre == "1234")
            {
                MessageBox.Show("Giriş başarılı! Hoş geldiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 1. Ana formumuzu (Form1) hafızada oluşturuyoruz
                Form1 anaForm = new Form1();

                // 2. Ana formu ekranda gösteriyoruz
                anaForm.Show();

                // 3. Giriş formunu gizliyoruz
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Kutuları temizleyip imleci başa alalım
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        }
    }
}