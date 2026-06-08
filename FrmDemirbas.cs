using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DemirbasTakip
{
    public partial class FrmDemirbas : Form
    {
        MySqlConnection baglanti = new MySqlConnection("Server = Localhost; Database =personel; user = root");
        MySqlCommand cmd;
        MySqlDataAdapter adapt;

        private void DisplayData()
        {
            baglanti.Open();
            DataTable dt = new DataTable();
            adapt = new MySqlDataAdapter("SELECT * FROM personeller", baglanti);
            adapt.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }
        public FrmDemirbas()
        {
            InitializeComponent();
        }

        private void FrmDemirbas_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTCNo.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtAdres.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtEPosta.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtDepartman.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            dtpIseGirisTarihi.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[7].Value);
            txtAciklama.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtTCNo.Text != "" && txtAd.Text != "")
            {
                cmd = new MySqlCommand("INSERT INTO personeller(tc_no, ad, soyad, telefon, adres, email, departman, ise_giris_tarihi, aciklama) VALUES(@tc_no, @ad, @soyad, @telefon, @adres, @email, @departman, @ise_giris_tarihi, @aciklama)", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@tc_no", txtTCNo.Text);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text);
                cmd.Parameters.AddWithValue("@email", txtEPosta.Text);
                cmd.Parameters.AddWithValue("@departman", txtDepartman.Text);
                cmd.Parameters.AddWithValue("@ise_giris_tarihi", dtpIseGirisTarihi.Value.Date);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                cmd.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Kayıt Eklendi.");
                DisplayData();
                ClearData();
            }
            else
            {
                MessageBox.Show("Lütfen gerekli alanları doldurun.");
            }
        }

        // Formdaki verileri temizleme
        private void ClearData()
        {
            txtTCNo.Text = "";
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtTelefon.Text = "";
            txtAdres.Text = "";
            txtEPosta.Text = "";
            txtDepartman.Text = "";
            txtAciklama.Text = "";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (txtTCNo.Text != "")
            {
                cmd = new MySqlCommand("DELETE FROM personeller WHERE tc_no=@tc_no", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@tc_no", txtTCNo.Text);
                cmd.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Kayıt Silindi.");
                DisplayData();
                ClearData();
            }
            else
            {
                MessageBox.Show("Lütfen silinecek kaydı seçin.");
            }
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            if (txtTCNo.Text != "" && txtAd.Text != "")
            {
                cmd = new MySqlCommand("UPDATE personeller SET ad=@ad, soyad=@soyad, telefon=@telefon, adres=@adres, email=@email, departman=@departman, ise_giris_tarihi=@ise_giris_tarihi, aciklama=@aciklama WHERE tc_no=@tc_no", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@tc_no", txtTCNo.Text);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text);
                cmd.Parameters.AddWithValue("@email", txtEPosta.Text);
                cmd.Parameters.AddWithValue("@departman", txtDepartman.Text);
                cmd.Parameters.AddWithValue("@ise_giris_tarihi", dtpIseGirisTarihi.Value.Date);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Kayıt Güncellendi.");
                baglanti.Close();
                DisplayData();
                ClearData();
            }
            else
            {
                MessageBox.Show("Lütfen gerekli alanları doldurun.");
            }
        }

        // DataGridView'den seçilen veriyi form alanlarına getirme
        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtTCNo.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtAdres.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtEPosta.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtDepartman.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            dtpIseGirisTarihi.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[7].Value);
            txtAciklama.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
        }

        private void btnDemirbas_Click(object sender, EventArgs e)
        {
            FrmDemirbasSistemi frmDemirbasSistemi = new FrmDemirbasSistemi();
            frmDemirbasSistemi.Show();
        }

        private void btnCikiss_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


