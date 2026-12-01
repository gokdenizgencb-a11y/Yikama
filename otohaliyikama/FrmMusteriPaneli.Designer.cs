namespace otohaliyikama
{
    partial class FrmMusteriPaneli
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
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.cmbAracTipi = new System.Windows.Forms.ComboBox();
            this.cmbOtoHizmet = new System.Windows.Forms.ComboBox();
            this.btnOtoSiparis = new System.Windows.Forms.Button();
            this.lblOtoTutar = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.txtMetrekare = new System.Windows.Forms.TextBox();
            this.cmbHaliTuru = new System.Windows.Forms.ComboBox();
            this.btnHaliSiparis = new System.Windows.Forms.Button();
            this.lblHaliTutar = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.dgvSiparislerim = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparislerim)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RosyBrown;
            this.panel1.Controls.Add(this.lblHosgeldin);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(801, 79);
            this.panel1.TabIndex = 0;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHosgeldin.Enabled = false;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHosgeldin.ForeColor = System.Drawing.Color.White;
            this.lblHosgeldin.Location = new System.Drawing.Point(0, 0);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(801, 79);
            this.lblHosgeldin.TabIndex = 3;
            this.lblHosgeldin.Text = "Tirebolu Oto - Halı Yıkama - Giriş";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtPlaka);
            this.groupBox1.Controls.Add(this.cmbAracTipi);
            this.groupBox1.Controls.Add(this.cmbOtoHizmet);
            this.groupBox1.Controls.Add(this.btnOtoSiparis);
            this.groupBox1.Controls.Add(this.lblOtoTutar);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(32, 95);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(262, 159);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Oto Yıkama Talebi";
            // 
            // txtPlaka
            // 
            this.txtPlaka.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlaka.Location = new System.Drawing.Point(84, 23);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(151, 20);
            this.txtPlaka.TabIndex = 3;
            this.txtPlaka.TextChanged += new System.EventHandler(this.txtPlaka_TextChanged);
            // 
            // cmbAracTipi
            // 
            this.cmbAracTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAracTipi.FormattingEnabled = true;
            this.cmbAracTipi.Location = new System.Drawing.Point(84, 49);
            this.cmbAracTipi.Name = "cmbAracTipi";
            this.cmbAracTipi.Size = new System.Drawing.Size(151, 21);
            this.cmbAracTipi.TabIndex = 2;
            this.cmbAracTipi.SelectedIndexChanged += new System.EventHandler(this.cmbAracTipi_SelectedIndexChanged);
            // 
            // cmbOtoHizmet
            // 
            this.cmbOtoHizmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOtoHizmet.FormattingEnabled = true;
            this.cmbOtoHizmet.Location = new System.Drawing.Point(84, 76);
            this.cmbOtoHizmet.Name = "cmbOtoHizmet";
            this.cmbOtoHizmet.Size = new System.Drawing.Size(151, 21);
            this.cmbOtoHizmet.TabIndex = 2;
            this.cmbOtoHizmet.SelectedIndexChanged += new System.EventHandler(this.cmbOtoHizmet_SelectedIndexChanged);
            // 
            // btnOtoSiparis
            // 
            this.btnOtoSiparis.Location = new System.Drawing.Point(14, 124);
            this.btnOtoSiparis.Name = "btnOtoSiparis";
            this.btnOtoSiparis.Size = new System.Drawing.Size(229, 29);
            this.btnOtoSiparis.TabIndex = 1;
            this.btnOtoSiparis.Text = "Oto Yıkama Talebi Oluştur ";
            this.btnOtoSiparis.UseVisualStyleBackColor = true;
            this.btnOtoSiparis.Click += new System.EventHandler(this.btnOtoSiparis_Click_1);
            // 
            // lblOtoTutar
            // 
            this.lblOtoTutar.AutoSize = true;
            this.lblOtoTutar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOtoTutar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblOtoTutar.Location = new System.Drawing.Point(12, 101);
            this.lblOtoTutar.Name = "lblOtoTutar";
            this.lblOtoTutar.Size = new System.Drawing.Size(103, 20);
            this.lblOtoTutar.TabIndex = 0;
            this.lblOtoTutar.Text = "Tutar: 350 TL";
            this.lblOtoTutar.Click += new System.EventHandler(this.lblOtoTutar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Hizmet Türü :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Araç Tipi :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Plaka :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtAdet);
            this.groupBox2.Controls.Add(this.txtMetrekare);
            this.groupBox2.Controls.Add(this.cmbHaliTuru);
            this.groupBox2.Controls.Add(this.btnHaliSiparis);
            this.groupBox2.Controls.Add(this.lblHaliTutar);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(32, 260);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(262, 148);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Oto Yıkama Talebi";
            // 
            // txtAdet
            // 
            this.txtAdet.Location = new System.Drawing.Point(83, 44);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(151, 20);
            this.txtAdet.TabIndex = 3;
            this.txtAdet.Text = "1";
            this.txtAdet.TextChanged += new System.EventHandler(this.txtAdet_TextChanged);
            // 
            // txtMetrekare
            // 
            this.txtMetrekare.Location = new System.Drawing.Point(83, 69);
            this.txtMetrekare.Name = "txtMetrekare";
            this.txtMetrekare.Size = new System.Drawing.Size(151, 20);
            this.txtMetrekare.TabIndex = 3;
            this.txtMetrekare.TextChanged += new System.EventHandler(this.txtMetrekare_TextChanged);
            // 
            // cmbHaliTuru
            // 
            this.cmbHaliTuru.FormattingEnabled = true;
            this.cmbHaliTuru.Location = new System.Drawing.Point(83, 19);
            this.cmbHaliTuru.Name = "cmbHaliTuru";
            this.cmbHaliTuru.Size = new System.Drawing.Size(150, 21);
            this.cmbHaliTuru.TabIndex = 2;
            this.cmbHaliTuru.SelectedIndexChanged += new System.EventHandler(this.cmbHaliTuru_SelectedIndexChanged);
            // 
            // btnHaliSiparis
            // 
            this.btnHaliSiparis.Location = new System.Drawing.Point(14, 113);
            this.btnHaliSiparis.Name = "btnHaliSiparis";
            this.btnHaliSiparis.Size = new System.Drawing.Size(229, 29);
            this.btnHaliSiparis.TabIndex = 1;
            this.btnHaliSiparis.Text = "Halı Alım Talebi Oluştur";
            this.btnHaliSiparis.UseVisualStyleBackColor = true;
            this.btnHaliSiparis.Click += new System.EventHandler(this.btnHaliSiparis_Click_1);
            // 
            // lblHaliTutar
            // 
            this.lblHaliTutar.AutoSize = true;
            this.lblHaliTutar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHaliTutar.Location = new System.Drawing.Point(10, 90);
            this.lblHaliTutar.Name = "lblHaliTutar";
            this.lblHaliTutar.Size = new System.Drawing.Size(145, 20);
            this.lblHaliTutar.TabIndex = 0;
            this.lblHaliTutar.Text = "Tahmini Tutar: 0 TL";
            this.lblHaliTutar.Click += new System.EventHandler(this.lblHaliTutar_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(11, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Metre Kare :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 47);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Adet :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 23);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Halı Türü :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label10.Location = new System.Drawing.Point(389, 104);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Siparişlerim :";
            // 
            // btnYenile
            // 
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYenile.Location = new System.Drawing.Point(639, 102);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(149, 29);
            this.btnYenile.TabIndex = 1;
            this.btnYenile.Text = "Durumları Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click_1);
            // 
            // dgvSiparislerim
            // 
            this.dgvSiparislerim.AllowUserToAddRows = false;
            this.dgvSiparislerim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSiparislerim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparislerim.Location = new System.Drawing.Point(320, 137);
            this.dgvSiparislerim.Name = "dgvSiparislerim";
            this.dgvSiparislerim.ReadOnly = true;
            this.dgvSiparislerim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparislerim.Size = new System.Drawing.Size(468, 306);
            this.dgvSiparislerim.TabIndex = 12;
            this.dgvSiparislerim.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSiparislerim_CellContentClick);
            // 
            // FrmMusteriPaneli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSiparislerim);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.label10);
            this.Name = "FrmMusteriPaneli";
            this.Text = "FrmMusteriPaneli";
            this.Load += new System.EventHandler(this.FrmMusteriPaneli_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparislerim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnOtoSiparis;
        private System.Windows.Forms.Label lblOtoTutar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.ComboBox cmbAracTipi;
        private System.Windows.Forms.ComboBox cmbOtoHizmet;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtMetrekare;
        private System.Windows.Forms.ComboBox cmbHaliTuru;
        private System.Windows.Forms.Button btnHaliSiparis;
        private System.Windows.Forms.Label lblHaliTutar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.DataGridView dgvSiparislerim;
    }
}