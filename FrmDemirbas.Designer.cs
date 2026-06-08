namespace DemirbasTakip
{
    partial class FrmDemirbas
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
            this.dtpIseGirisTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtEPosta = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblDepartman = new System.Windows.Forms.Label();
            this.lblİseGiris = new System.Windows.Forms.Label();
            this.lblEPosta = new System.Windows.Forms.Label();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtTCNo = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblTCNo = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnDemirbas = new System.Windows.Forms.Button();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.txtDepartman = new System.Windows.Forms.TextBox();
            this.btnCikiss = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpIseGirisTarihi
            // 
            this.dtpIseGirisTarihi.Location = new System.Drawing.Point(582, 124);
            this.dtpIseGirisTarihi.Name = "dtpIseGirisTarihi";
            this.dtpIseGirisTarihi.Size = new System.Drawing.Size(250, 26);
            this.dtpIseGirisTarihi.TabIndex = 56;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEkle.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnEkle.Location = new System.Drawing.Point(893, 53);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(102, 52);
            this.btnEkle.TabIndex = 55;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.ForeColor = System.Drawing.SystemColors.Window;
            this.lblAciklama.Location = new System.Drawing.Point(431, 177);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(73, 20);
            this.lblAciklama.TabIndex = 54;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtEPosta
            // 
            this.txtEPosta.Location = new System.Drawing.Point(582, 36);
            this.txtEPosta.Name = "txtEPosta";
            this.txtEPosta.Size = new System.Drawing.Size(250, 26);
            this.txtEPosta.TabIndex = 53;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(133, 149);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(233, 26);
            this.txtTelefon.TabIndex = 51;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(582, 171);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(250, 50);
            this.txtAciklama.TabIndex = 50;
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(133, 195);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(233, 26);
            this.txtAdres.TabIndex = 49;
            // 
            // lblDepartman
            // 
            this.lblDepartman.AutoSize = true;
            this.lblDepartman.ForeColor = System.Drawing.SystemColors.Window;
            this.lblDepartman.Location = new System.Drawing.Point(431, 87);
            this.lblDepartman.Name = "lblDepartman";
            this.lblDepartman.Size = new System.Drawing.Size(89, 20);
            this.lblDepartman.TabIndex = 48;
            this.lblDepartman.Text = "Departman";
            // 
            // lblİseGiris
            // 
            this.lblİseGiris.AutoSize = true;
            this.lblİseGiris.ForeColor = System.Drawing.SystemColors.Window;
            this.lblİseGiris.Location = new System.Drawing.Point(431, 130);
            this.lblİseGiris.Name = "lblİseGiris";
            this.lblİseGiris.Size = new System.Drawing.Size(113, 20);
            this.lblİseGiris.TabIndex = 47;
            this.lblİseGiris.Text = "İşe Giriş  Tarihi";
            // 
            // lblEPosta
            // 
            this.lblEPosta.AutoSize = true;
            this.lblEPosta.ForeColor = System.Drawing.SystemColors.Window;
            this.lblEPosta.Location = new System.Drawing.Point(431, 42);
            this.lblEPosta.Name = "lblEPosta";
            this.lblEPosta.Size = new System.Drawing.Size(73, 20);
            this.lblEPosta.TabIndex = 46;
            this.lblEPosta.Text = "E - posta";
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.ForeColor = System.Drawing.SystemColors.Window;
            this.lblAdres.Location = new System.Drawing.Point(34, 201);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(51, 20);
            this.lblAdres.TabIndex = 45;
            this.lblAdres.Text = "Adres";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(133, 108);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(233, 26);
            this.txtSoyad.TabIndex = 44;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(133, 66);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(233, 26);
            this.txtAd.TabIndex = 43;
            // 
            // txtTCNo
            // 
            this.txtTCNo.Location = new System.Drawing.Point(133, 23);
            this.txtTCNo.Name = "txtTCNo";
            this.txtTCNo.Size = new System.Drawing.Size(233, 26);
            this.txtTCNo.TabIndex = 42;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.ForeColor = System.Drawing.SystemColors.Window;
            this.lblTelefon.Location = new System.Drawing.Point(34, 155);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(62, 20);
            this.lblTelefon.TabIndex = 41;
            this.lblTelefon.Text = "Telefon";
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.ForeColor = System.Drawing.SystemColors.Window;
            this.lblSoyad.Location = new System.Drawing.Point(34, 114);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(54, 20);
            this.lblSoyad.TabIndex = 40;
            this.lblSoyad.Text = "Soyad";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.ForeColor = System.Drawing.SystemColors.Window;
            this.lblAd.Location = new System.Drawing.Point(34, 72);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(29, 20);
            this.lblAd.TabIndex = 39;
            this.lblAd.Text = "Ad";
            // 
            // lblTCNo
            // 
            this.lblTCNo.AutoSize = true;
            this.lblTCNo.ForeColor = System.Drawing.SystemColors.Window;
            this.lblTCNo.Location = new System.Drawing.Point(34, 29);
            this.lblTCNo.Name = "lblTCNo";
            this.lblTCNo.Size = new System.Drawing.Size(53, 20);
            this.lblTCNo.TabIndex = 38;
            this.lblTCNo.Text = "TC No";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(38, 256);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1235, 328);
            this.dataGridView1.TabIndex = 37;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnDemirbas
            // 
            this.btnDemirbas.BackColor = System.Drawing.Color.Gold;
            this.btnDemirbas.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnDemirbas.Location = new System.Drawing.Point(905, 145);
            this.btnDemirbas.Name = "btnDemirbas";
            this.btnDemirbas.Size = new System.Drawing.Size(220, 52);
            this.btnDemirbas.TabIndex = 57;
            this.btnDemirbas.Text = "Demirbaşa Git";
            this.btnDemirbas.UseVisualStyleBackColor = false;
            this.btnDemirbas.Click += new System.EventHandler(this.btnDemirbas_Click);
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGüncelle.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnGüncelle.Location = new System.Drawing.Point(1171, 53);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(102, 52);
            this.btnGüncelle.TabIndex = 58;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.UseVisualStyleBackColor = false;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Crimson;
            this.btnSil.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnSil.Location = new System.Drawing.Point(1034, 53);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(102, 52);
            this.btnSil.TabIndex = 59;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // txtDepartman
            // 
            this.txtDepartman.Location = new System.Drawing.Point(582, 79);
            this.txtDepartman.Name = "txtDepartman";
            this.txtDepartman.Size = new System.Drawing.Size(250, 26);
            this.txtDepartman.TabIndex = 60;
            // 
            // btnCikiss
            // 
            this.btnCikiss.BackColor = System.Drawing.Color.Plum;
            this.btnCikiss.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnCikiss.Location = new System.Drawing.Point(1171, 145);
            this.btnCikiss.Name = "btnCikiss";
            this.btnCikiss.Size = new System.Drawing.Size(102, 52);
            this.btnCikiss.TabIndex = 76;
            this.btnCikiss.Text = "Çıkış";
            this.btnCikiss.UseVisualStyleBackColor = false;
            this.btnCikiss.Click += new System.EventHandler(this.btnCikiss_Click);
            // 
            // FrmDemirbas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1305, 614);
            this.Controls.Add(this.btnCikiss);
            this.Controls.Add(this.txtDepartman);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGüncelle);
            this.Controls.Add(this.btnDemirbas);
            this.Controls.Add(this.dtpIseGirisTarihi);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.txtEPosta);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.lblDepartman);
            this.Controls.Add(this.lblİseGiris);
            this.Controls.Add(this.lblEPosta);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.txtTCNo);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblTCNo);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmDemirbas";
            this.Text = "Personel Bilgi";
            this.Load += new System.EventHandler(this.FrmDemirbas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpIseGirisTarihi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtEPosta;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label lblDepartman;
        private System.Windows.Forms.Label lblİseGiris;
        private System.Windows.Forms.Label lblEPosta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtTCNo;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblTCNo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDemirbas;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.TextBox txtDepartman;
        private System.Windows.Forms.Button btnCikiss;
    }
}