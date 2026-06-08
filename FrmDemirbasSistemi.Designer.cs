namespace DemirbasTakip
{
    partial class FrmDemirbasSistemi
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
            this.btnAra = new System.Windows.Forms.Button();
            this.txtUrunKoduAra = new System.Windows.Forms.TextBox();
            this.lblara = new System.Windows.Forms.Label();
            this.dtpAlisTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnsil = new System.Windows.Forms.Button();
            this.btnguncelle = new System.Windows.Forms.Button();
            this.btnekle = new System.Windows.Forms.Button();
            this.txtAciklamaa = new System.Windows.Forms.TextBox();
            this.txtUrunModel = new System.Windows.Forms.TextBox();
            this.lblaciklamaa = new System.Windows.Forms.Label();
            this.lblurunModel = new System.Windows.Forms.Label();
            this.txtUrunMarka = new System.Windows.Forms.TextBox();
            this.lblurunMarka = new System.Windows.Forms.Label();
            this.txtAlanKisi = new System.Windows.Forms.TextBox();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.txtUrunKodu = new System.Windows.Forms.TextBox();
            this.lblalisTarih = new System.Windows.Forms.Label();
            this.lblalanKisi = new System.Windows.Forms.Label();
            this.lblurunAdi = new System.Windows.Forms.Label();
            this.lblurunKodu = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.btnTumunuGoster = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.Yellow;
            this.btnAra.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAra.Location = new System.Drawing.Point(966, 62);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(87, 34);
            this.btnAra.TabIndex = 73;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtUrunKoduAra
            // 
            this.txtUrunKoduAra.Location = new System.Drawing.Point(966, 21);
            this.txtUrunKoduAra.Name = "txtUrunKoduAra";
            this.txtUrunKoduAra.Size = new System.Drawing.Size(268, 26);
            this.txtUrunKoduAra.TabIndex = 72;
            // 
            // lblara
            // 
            this.lblara.AutoSize = true;
            this.lblara.ForeColor = System.Drawing.SystemColors.Window;
            this.lblara.Location = new System.Drawing.Point(828, 24);
            this.lblara.Name = "lblara";
            this.lblara.Size = new System.Drawing.Size(114, 20);
            this.lblara.TabIndex = 71;
            this.lblara.Text = "Ürün Kodu Ara";
            // 
            // dtpAlisTarihi
            // 
            this.dtpAlisTarihi.Location = new System.Drawing.Point(134, 177);
            this.dtpAlisTarihi.Name = "dtpAlisTarihi";
            this.dtpAlisTarihi.Size = new System.Drawing.Size(227, 26);
            this.dtpAlisTarihi.TabIndex = 70;
            // 
            // btnsil
            // 
            this.btnsil.BackColor = System.Drawing.Color.Crimson;
            this.btnsil.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnsil.Location = new System.Drawing.Point(951, 142);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(102, 52);
            this.btnsil.TabIndex = 69;
            this.btnsil.Text = "Sil";
            this.btnsil.UseVisualStyleBackColor = false;
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            // 
            // btnguncelle
            // 
            this.btnguncelle.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnguncelle.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnguncelle.Location = new System.Drawing.Point(1074, 142);
            this.btnguncelle.Name = "btnguncelle";
            this.btnguncelle.Size = new System.Drawing.Size(102, 52);
            this.btnguncelle.TabIndex = 68;
            this.btnguncelle.Text = "Güncelle";
            this.btnguncelle.UseVisualStyleBackColor = false;
            this.btnguncelle.Click += new System.EventHandler(this.btnguncelle_Click);
            // 
            // btnekle
            // 
            this.btnekle.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnekle.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnekle.Location = new System.Drawing.Point(821, 142);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(102, 52);
            this.btnekle.TabIndex = 67;
            this.btnekle.Text = "Ekle";
            this.btnekle.UseVisualStyleBackColor = false;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            // 
            // txtAciklamaa
            // 
            this.txtAciklamaa.Location = new System.Drawing.Point(541, 155);
            this.txtAciklamaa.Multiline = true;
            this.txtAciklamaa.Name = "txtAciklamaa";
            this.txtAciklamaa.Size = new System.Drawing.Size(227, 64);
            this.txtAciklamaa.TabIndex = 66;
            // 
            // txtUrunModel
            // 
            this.txtUrunModel.Location = new System.Drawing.Point(541, 97);
            this.txtUrunModel.Name = "txtUrunModel";
            this.txtUrunModel.Size = new System.Drawing.Size(227, 26);
            this.txtUrunModel.TabIndex = 65;
            // 
            // lblaciklamaa
            // 
            this.lblaciklamaa.AutoSize = true;
            this.lblaciklamaa.ForeColor = System.Drawing.SystemColors.Window;
            this.lblaciklamaa.Location = new System.Drawing.Point(418, 158);
            this.lblaciklamaa.Name = "lblaciklamaa";
            this.lblaciklamaa.Size = new System.Drawing.Size(73, 20);
            this.lblaciklamaa.TabIndex = 64;
            this.lblaciklamaa.Text = "Açıklama";
            // 
            // lblurunModel
            // 
            this.lblurunModel.AutoSize = true;
            this.lblurunModel.ForeColor = System.Drawing.SystemColors.Window;
            this.lblurunModel.Location = new System.Drawing.Point(418, 103);
            this.lblurunModel.Name = "lblurunModel";
            this.lblurunModel.Size = new System.Drawing.Size(91, 20);
            this.lblurunModel.TabIndex = 63;
            this.lblurunModel.Text = "Ürün Model";
            // 
            // txtUrunMarka
            // 
            this.txtUrunMarka.Location = new System.Drawing.Point(541, 37);
            this.txtUrunMarka.Name = "txtUrunMarka";
            this.txtUrunMarka.Size = new System.Drawing.Size(227, 26);
            this.txtUrunMarka.TabIndex = 62;
            // 
            // lblurunMarka
            // 
            this.lblurunMarka.AutoSize = true;
            this.lblurunMarka.ForeColor = System.Drawing.SystemColors.Window;
            this.lblurunMarka.Location = new System.Drawing.Point(418, 43);
            this.lblurunMarka.Name = "lblurunMarka";
            this.lblurunMarka.Size = new System.Drawing.Size(92, 20);
            this.lblurunMarka.TabIndex = 61;
            this.lblurunMarka.Text = "Ürün Marka";
            // 
            // txtAlanKisi
            // 
            this.txtAlanKisi.Location = new System.Drawing.Point(134, 121);
            this.txtAlanKisi.Name = "txtAlanKisi";
            this.txtAlanKisi.Size = new System.Drawing.Size(227, 26);
            this.txtAlanKisi.TabIndex = 60;
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(134, 70);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(227, 26);
            this.txtUrunAdi.TabIndex = 59;
            // 
            // txtUrunKodu
            // 
            this.txtUrunKodu.Location = new System.Drawing.Point(134, 18);
            this.txtUrunKodu.Name = "txtUrunKodu";
            this.txtUrunKodu.Size = new System.Drawing.Size(227, 26);
            this.txtUrunKodu.TabIndex = 58;
            // 
            // lblalisTarih
            // 
            this.lblalisTarih.AutoSize = true;
            this.lblalisTarih.ForeColor = System.Drawing.SystemColors.Window;
            this.lblalisTarih.Location = new System.Drawing.Point(23, 182);
            this.lblalisTarih.Name = "lblalisTarih";
            this.lblalisTarih.Size = new System.Drawing.Size(76, 20);
            this.lblalisTarih.TabIndex = 57;
            this.lblalisTarih.Text = "Alış Tarihi";
            // 
            // lblalanKisi
            // 
            this.lblalanKisi.AutoSize = true;
            this.lblalanKisi.ForeColor = System.Drawing.SystemColors.Window;
            this.lblalanKisi.Location = new System.Drawing.Point(23, 127);
            this.lblalanKisi.Name = "lblalanKisi";
            this.lblalanKisi.Size = new System.Drawing.Size(69, 20);
            this.lblalanKisi.TabIndex = 56;
            this.lblalanKisi.Text = "Alan Kişi";
            // 
            // lblurunAdi
            // 
            this.lblurunAdi.AutoSize = true;
            this.lblurunAdi.ForeColor = System.Drawing.SystemColors.Window;
            this.lblurunAdi.Location = new System.Drawing.Point(23, 76);
            this.lblurunAdi.Name = "lblurunAdi";
            this.lblurunAdi.Size = new System.Drawing.Size(71, 20);
            this.lblurunAdi.TabIndex = 55;
            this.lblurunAdi.Text = "Ürün Adı";
            // 
            // lblurunKodu
            // 
            this.lblurunKodu.AutoSize = true;
            this.lblurunKodu.ForeColor = System.Drawing.SystemColors.Window;
            this.lblurunKodu.Location = new System.Drawing.Point(23, 24);
            this.lblurunKodu.Name = "lblurunKodu";
            this.lblurunKodu.Size = new System.Drawing.Size(85, 20);
            this.lblurunKodu.TabIndex = 54;
            this.lblurunKodu.Text = "Ürün Kodu";
            // 
            // dataGridView2
            // 
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(27, 243);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.RowTemplate.Height = 28;
            this.dataGridView2.Size = new System.Drawing.Size(1275, 334);
            this.dataGridView2.TabIndex = 53;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // btnTumunuGoster
            // 
            this.btnTumunuGoster.BackColor = System.Drawing.Color.Yellow;
            this.btnTumunuGoster.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnTumunuGoster.Location = new System.Drawing.Point(1083, 62);
            this.btnTumunuGoster.Name = "btnTumunuGoster";
            this.btnTumunuGoster.Size = new System.Drawing.Size(151, 34);
            this.btnTumunuGoster.TabIndex = 74;
            this.btnTumunuGoster.Text = "Tümünü Göster";
            this.btnTumunuGoster.UseVisualStyleBackColor = false;
            this.btnTumunuGoster.Click += new System.EventHandler(this.btnTumunuGoster_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Plum;
            this.btnCikis.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnCikis.Location = new System.Drawing.Point(1200, 142);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(102, 52);
            this.btnCikis.TabIndex = 75;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // FrmDemirbasSistemi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(1325, 604);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnTumunuGoster);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtUrunKoduAra);
            this.Controls.Add(this.lblara);
            this.Controls.Add(this.dtpAlisTarihi);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btnguncelle);
            this.Controls.Add(this.btnekle);
            this.Controls.Add(this.txtAciklamaa);
            this.Controls.Add(this.txtUrunModel);
            this.Controls.Add(this.lblaciklamaa);
            this.Controls.Add(this.lblurunModel);
            this.Controls.Add(this.txtUrunMarka);
            this.Controls.Add(this.lblurunMarka);
            this.Controls.Add(this.txtAlanKisi);
            this.Controls.Add(this.txtUrunAdi);
            this.Controls.Add(this.txtUrunKodu);
            this.Controls.Add(this.lblalisTarih);
            this.Controls.Add(this.lblalanKisi);
            this.Controls.Add(this.lblurunAdi);
            this.Controls.Add(this.lblurunKodu);
            this.Controls.Add(this.dataGridView2);
            this.Name = "FrmDemirbasSistemi";
            this.Text = "Demirbaş Sistemi";
            this.Load += new System.EventHandler(this.FrmDemirbasSistemi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtUrunKoduAra;
        private System.Windows.Forms.Label lblara;
        private System.Windows.Forms.DateTimePicker dtpAlisTarihi;
        private System.Windows.Forms.Button btnsil;
        private System.Windows.Forms.Button btnguncelle;
        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.TextBox txtAciklamaa;
        private System.Windows.Forms.TextBox txtUrunModel;
        private System.Windows.Forms.Label lblaciklamaa;
        private System.Windows.Forms.Label lblurunModel;
        private System.Windows.Forms.TextBox txtUrunMarka;
        private System.Windows.Forms.Label lblurunMarka;
        private System.Windows.Forms.TextBox txtAlanKisi;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.TextBox txtUrunKodu;
        private System.Windows.Forms.Label lblalisTarih;
        private System.Windows.Forms.Label lblalanKisi;
        private System.Windows.Forms.Label lblurunAdi;
        private System.Windows.Forms.Label lblurunKodu;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnTumunuGoster;
        private System.Windows.Forms.Button btnCikis;
    }
}