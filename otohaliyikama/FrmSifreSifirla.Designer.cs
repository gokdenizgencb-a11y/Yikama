namespace otohaliyikama
{
    partial class FrmSifreSifirla
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSifreSifirla = new System.Windows.Forms.Label();
            this.cmbHesapTuru = new System.Windows.Forms.ComboBox();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.btnSoruGetir = new System.Windows.Forms.Button();
            this.lblSoru = new System.Windows.Forms.Label();
            this.txtCevap = new System.Windows.Forms.TextBox();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.lblHesapTuru = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RosyBrown;
            this.panel1.Controls.Add(this.lblSifreSifirla);
            this.panel1.Location = new System.Drawing.Point(1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 100);
            this.panel1.TabIndex = 0;
            // 
            // lblSifreSifirla
            // 
            this.lblSifreSifirla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSifreSifirla.Enabled = false;
            this.lblSifreSifirla.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifreSifirla.ForeColor = System.Drawing.Color.White;
            this.lblSifreSifirla.Location = new System.Drawing.Point(0, 0);
            this.lblSifreSifirla.Name = "lblSifreSifirla";
            this.lblSifreSifirla.Size = new System.Drawing.Size(799, 100);
            this.lblSifreSifirla.TabIndex = 4;
            this.lblSifreSifirla.Text = "Şifre Sıfırlama İşlemleri";
            this.lblSifreSifirla.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbHesapTuru
            // 
            this.cmbHesapTuru.FormattingEnabled = true;
            this.cmbHesapTuru.Location = new System.Drawing.Point(22, 140);
            this.cmbHesapTuru.Name = "cmbHesapTuru";
            this.cmbHesapTuru.Size = new System.Drawing.Size(182, 21);
            this.cmbHesapTuru.TabIndex = 1;
            // 
            // txtKullanici
            // 
            this.txtKullanici.Location = new System.Drawing.Point(23, 206);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Size = new System.Drawing.Size(181, 20);
            this.txtKullanici.TabIndex = 2;
            // 
            // btnSoruGetir
            // 
            this.btnSoruGetir.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSoruGetir.Location = new System.Drawing.Point(22, 269);
            this.btnSoruGetir.Name = "btnSoruGetir";
            this.btnSoruGetir.Size = new System.Drawing.Size(135, 26);
            this.btnSoruGetir.TabIndex = 3;
            this.btnSoruGetir.Text = "Soruyu Getir";
            this.btnSoruGetir.UseVisualStyleBackColor = true;
            this.btnSoruGetir.Click += new System.EventHandler(this.btnSoruGetir_Click);
            // 
            // lblSoru
            // 
            this.lblSoru.AutoSize = true;
            this.lblSoru.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoru.Location = new System.Drawing.Point(411, 117);
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Size = new System.Drawing.Size(273, 20);
            this.lblSoru.TabIndex = 4;
            this.lblSoru.Text = "Güvenlik sorunuz burada görünecek...";
            this.lblSoru.Click += new System.EventHandler(this.lblSoru_Click);
            // 
            // txtCevap
            // 
            this.txtCevap.Location = new System.Drawing.Point(415, 141);
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(269, 20);
            this.txtCevap.TabIndex = 2;
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(415, 206);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(181, 20);
            this.txtYeniSifre.TabIndex = 2;
            this.txtYeniSifre.UseSystemPasswordChar = true;
            // 
            // btnSifirla
            // 
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSifirla.Location = new System.Drawing.Point(625, 402);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(148, 36);
            this.btnSifirla.TabIndex = 3;
            this.btnSifirla.Text = "Şifremi Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = true;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);
            // 
            // lblHesapTuru
            // 
            this.lblHesapTuru.AutoSize = true;
            this.lblHesapTuru.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHesapTuru.Location = new System.Drawing.Point(18, 117);
            this.lblHesapTuru.Name = "lblHesapTuru";
            this.lblHesapTuru.Size = new System.Drawing.Size(96, 20);
            this.lblHesapTuru.TabIndex = 4;
            this.lblHesapTuru.Text = "Hesap Türü :";
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullanici.Location = new System.Drawing.Point(18, 183);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(150, 20);
            this.lblKullanici.TabIndex = 4;
            this.lblKullanici.Text = "Telefon Numaranız :";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifre.Location = new System.Drawing.Point(411, 183);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(147, 20);
            this.lblSifre.TabIndex = 4;
            this.lblSifre.Text = "Yeni Şifrenizi Giriniz";
            this.lblSifre.Click += new System.EventHandler(this.lblSoru_Click);
            // 
            // FrmSifreSifirla
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblHesapTuru);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.lblSoru);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnSoruGetir);
            this.Controls.Add(this.txtYeniSifre);
            this.Controls.Add(this.txtCevap);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.cmbHesapTuru);
            this.Controls.Add(this.panel1);
            this.Name = "FrmSifreSifirla";
            this.Text = "FrmSifreSifirla";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSifreSifirla;
        private System.Windows.Forms.ComboBox cmbHesapTuru;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Button btnSoruGetir;
        private System.Windows.Forms.Label lblSoru;
        private System.Windows.Forms.TextBox txtCevap;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Label lblHesapTuru;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Label lblSifre;
    }
}