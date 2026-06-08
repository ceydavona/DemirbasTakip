namespace DemirbasTakip
{
    partial class frmDemirbasTakip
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
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblKullaniciGiris = new System.Windows.Forms.Label();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblParola = new System.Windows.Forms.Label();
            this.lblKullaniciAd = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.SystemColors.Window;
            this.btnGiris.Location = new System.Drawing.Point(182, 285);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(207, 38);
            this.btnGiris.TabIndex = 11;
            this.btnGiris.Text = "Giriş";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblKullaniciGiris
            // 
            this.lblKullaniciGiris.AutoSize = true;
            this.lblKullaniciGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciGiris.ForeColor = System.Drawing.SystemColors.Window;
            this.lblKullaniciGiris.Location = new System.Drawing.Point(207, 68);
            this.lblKullaniciGiris.Name = "lblKullaniciGiris";
            this.lblKullaniciGiris.Size = new System.Drawing.Size(144, 25);
            this.lblKullaniciGiris.TabIndex = 10;
            this.lblKullaniciGiris.Text = "Yönetici Girişi";
            // 
            // txtParola
            // 
            this.txtParola.Location = new System.Drawing.Point(182, 220);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(207, 26);
            this.txtParola.TabIndex = 9;
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(182, 148);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(207, 26);
            this.txtKullaniciAdi.TabIndex = 8;
            // 
            // lblParola
            // 
            this.lblParola.AutoSize = true;
            this.lblParola.ForeColor = System.Drawing.SystemColors.Window;
            this.lblParola.Location = new System.Drawing.Point(178, 197);
            this.lblParola.Name = "lblParola";
            this.lblParola.Size = new System.Drawing.Size(54, 20);
            this.lblParola.TabIndex = 7;
            this.lblParola.Text = "Parola";
            // 
            // lblKullaniciAd
            // 
            this.lblKullaniciAd.AutoSize = true;
            this.lblKullaniciAd.ForeColor = System.Drawing.SystemColors.Window;
            this.lblKullaniciAd.Location = new System.Drawing.Point(178, 125);
            this.lblKullaniciAd.Name = "lblKullaniciAd";
            this.lblKullaniciAd.Size = new System.Drawing.Size(93, 20);
            this.lblKullaniciAd.TabIndex = 6;
            this.lblKullaniciAd.Text = "Kullanıcı Adı";
            // 
            // frmDemirbasTakip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(593, 443);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.lblKullaniciGiris);
            this.Controls.Add(this.txtParola);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.lblParola);
            this.Controls.Add(this.lblKullaniciAd);
            this.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Name = "frmDemirbasTakip";
            this.Text = "Demirbaş Takip Sistemi";
            this.Load += new System.EventHandler(this.frmDemirbasTakip_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblKullaniciGiris;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblParola;
        private System.Windows.Forms.Label lblKullaniciAd;
    }
}

