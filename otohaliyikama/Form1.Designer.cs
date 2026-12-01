namespace otohaliyikama
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.gunlukozet = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblGunlukCiro = new System.Windows.Forms.Label();
            this.lblBekleyenHali = new System.Windows.Forms.Label();
            this.lblAktifArac = new System.Windows.Forms.Label();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnOtoYikama = new System.Windows.Forms.Button();
            this.btnHaliYikama = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.gunlukozet.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RosyBrown;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1350, 75);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Enabled = false;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1350, 75);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tirebolu Yıkama Otomasyonu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gunlukozet
            // 
            this.gunlukozet.Controls.Add(this.label2);
            this.gunlukozet.Controls.Add(this.lblGunlukCiro);
            this.gunlukozet.Controls.Add(this.lblBekleyenHali);
            this.gunlukozet.Controls.Add(this.lblAktifArac);
            this.gunlukozet.Location = new System.Drawing.Point(366, 101);
            this.gunlukozet.Name = "gunlukozet";
            this.gunlukozet.Size = new System.Drawing.Size(600, 400);
            this.gunlukozet.TabIndex = 2;
            this.gunlukozet.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(118, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(356, 65);
            this.label2.TabIndex = 3;
            this.label2.Text = "GÜNLÜK ÖZET";
            // 
            // lblGunlukCiro
            // 
            this.lblGunlukCiro.AutoSize = true;
            this.lblGunlukCiro.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGunlukCiro.Location = new System.Drawing.Point(42, 283);
            this.lblGunlukCiro.Name = "lblGunlukCiro";
            this.lblGunlukCiro.Size = new System.Drawing.Size(372, 50);
            this.lblGunlukCiro.TabIndex = 2;
            this.lblGunlukCiro.Text = "Günlük Ciro: 0,00 TL";
            // 
            // lblBekleyenHali
            // 
            this.lblBekleyenHali.AutoSize = true;
            this.lblBekleyenHali.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBekleyenHali.Location = new System.Drawing.Point(42, 212);
            this.lblBekleyenHali.Name = "lblBekleyenHali";
            this.lblBekleyenHali.Size = new System.Drawing.Size(394, 50);
            this.lblBekleyenHali.TabIndex = 1;
            this.lblBekleyenHali.Text = "Bekleyen Halı: 0 Adet";
            // 
            // lblAktifArac
            // 
            this.lblAktifArac.AutoSize = true;
            this.lblAktifArac.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAktifArac.Location = new System.Drawing.Point(42, 147);
            this.lblAktifArac.Name = "lblAktifArac";
            this.lblAktifArac.Size = new System.Drawing.Size(355, 50);
            this.lblAktifArac.TabIndex = 0;
            this.lblAktifArac.Text = "Yıkamadaki Araç: 0";
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriler.Location = new System.Drawing.Point(173, 541);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(306, 156);
            this.btnMusteriler.TabIndex = 3;
            this.btnMusteriler.Text = "Müşteri Yönetimi";
            this.btnMusteriler.UseVisualStyleBackColor = true;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            // 
            // btnOtoYikama
            // 
            this.btnOtoYikama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOtoYikama.Location = new System.Drawing.Point(534, 541);
            this.btnOtoYikama.Name = "btnOtoYikama";
            this.btnOtoYikama.Size = new System.Drawing.Size(306, 156);
            this.btnOtoYikama.TabIndex = 3;
            this.btnOtoYikama.Text = "Oto Yıkama İşlemleri";
            this.btnOtoYikama.UseVisualStyleBackColor = true;
            this.btnOtoYikama.Click += new System.EventHandler(this.btnOtoYikama_Click);
            // 
            // btnHaliYikama
            // 
            this.btnHaliYikama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHaliYikama.Location = new System.Drawing.Point(892, 541);
            this.btnHaliYikama.Name = "btnHaliYikama";
            this.btnHaliYikama.Size = new System.Drawing.Size(306, 156);
            this.btnHaliYikama.TabIndex = 3;
            this.btnHaliYikama.Text = "Halı Yıkama İşlemleri";
            this.btnHaliYikama.UseVisualStyleBackColor = true;
            this.btnHaliYikama.Click += new System.EventHandler(this.btnHaliYikama_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Menu;
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.btnHaliYikama);
            this.Controls.Add(this.btnOtoYikama);
            this.Controls.Add(this.btnMusteriler);
            this.Controls.Add(this.gunlukozet);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oto & Halı Yıkama";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.gunlukozet.ResumeLayout(false);
            this.gunlukozet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gunlukozet;
        private System.Windows.Forms.Label lblGunlukCiro;
        private System.Windows.Forms.Label lblBekleyenHali;
        private System.Windows.Forms.Label lblAktifArac;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnOtoYikama;
        private System.Windows.Forms.Button btnHaliYikama;
    }
}

