using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DemirbasTakip
{
    public partial class FrmDemirbasSistemi : Form
    {
        MySqlConnection baglanti = new MySqlConnection("Server = Localhost; Database =personel; user = root");
        MySqlCommand cmd;
        MySqlDataAdapter adapt;

        private void DisplayData()
        {
            baglanti.Open();
            DataTable dt = new DataTable();
            adapt = new MySqlDataAdapter("SELECT * FROM demirbastakip", baglanti);
            adapt.Fill(dt);
            dataGridView2.DataSource = dt;
            baglanti.Close();
        }

        // Formdaki verileri temizleme
        private void ClearData()
        {
            txtUrunKodu.Text = "";
            txtUrunAdi.Text = "";
            txtAlanKisi.Text = "";
            txtUrunMarka.Text = "";
            txtUrunModel.Text = "";
            txtAciklamaa.Text = "";
        }
        public FrmDemirbasSistemi()
        {
            InitializeComponent();
        }

        private void FrmDemirbasSistemi_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            if (txtUrunKodu.Text != "" && txtUrunAdi.Text != "")
            {
                cmd = new MySqlCommand("INSERT INTO demirbastakip(urun_kodu, urun_adi, alan_kisi, alis_tarihi, urun_marka, urun_model, aciklama) VALUES(@urun_kodu, @urun_adi, @alan_kisi, @alis_tarihi, @urun_marka, @urun_model, @aciklama)", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@urun_kodu", txtUrunKodu.Text);
                cmd.Parameters.AddWithValue("@urun_adi", txtUrunAdi.Text);
                cmd.Parameters.AddWithValue("@alan_kisi", txtAlanKisi.Text);
                cmd.Parameters.AddWithValue("@alis_tarihi", dtpAlisTarihi.Value.Date);
                cmd.Parameters.AddWithValue("@urun_marka", txtUrunMarka.Text);
                cmd.Parameters.AddWithValue("@urun_model", txtUrunModel.Text);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklamaa.Text);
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

        private void btnsil_Click(object sender, EventArgs e)
        {
            if (txtUrunKodu.Text != "")
            {
                cmd = new MySqlCommand("DELETE FROM demirbastakip WHERE urun_kodu=@urun_kodu", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@urun_kodu", txtUrunKodu.Text);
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

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            if (txtUrunKodu.Text != "" && txtUrunAdi.Text != "")
            {
                cmd = new MySqlCommand("UPDATE demirbastakip SET urun_adi=@urun_adi, alan_kisi=@alan_kisi, alis_tarihi=@alis_tarihi, urun_marka=@urun_marka, urun_model=@urun_model, aciklama=@aciklama WHERE urun_kodu=@urun_kodu", baglanti);
                baglanti.Open();
                cmd.Parameters.AddWithValue("@urun_kodu", txtUrunKodu.Text);
                cmd.Parameters.AddWithValue("@urun_adi", txtUrunAdi.Text);
                cmd.Parameters.AddWithValue("@alan_kisi", txtAlanKisi.Text);
                cmd.Parameters.AddWithValue("@alis_tarihi", dtpAlisTarihi.Value.Date);
                cmd.Parameters.AddWithValue("@urun_marka", txtUrunMarka.Text);
                cmd.Parameters.AddWithValue("@urun_model", txtUrunModel.Text);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklamaa.Text);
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

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (txtUrunKoduAra.Text != "")
            {
                baglanti.Open();
                DataTable dt = new DataTable();
                adapt = new MySqlDataAdapter("SELECT * FROM demirbastakip WHERE urun_kodu=@urun_kodu", baglanti);
                adapt.SelectCommand.Parameters.AddWithValue("@urun_kodu", txtUrunKoduAra.Text);
                adapt.Fill(dt);
                dataGridView2.DataSource = dt;
                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Lütfen arama yapmak için ürün kodunu girin.");
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            if (rowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[rowIndex];

                txtUrunKodu.Text = row.Cells["urun_kodu"].Value.ToString();
                txtUrunAdi.Text = row.Cells["urun_adi"].Value.ToString();
                txtAlanKisi.Text = row.Cells["alan_kisi"].Value.ToString();
                dtpAlisTarihi.Value = Convert.ToDateTime(row.Cells["alis_tarihi"].Value);
                txtUrunMarka.Text = row.Cells["urun_marka"].Value.ToString();
                txtUrunModel.Text = row.Cells["urun_model"].Value.ToString();
                txtAciklamaa.Text = row.Cells["aciklama"].Value.ToString();
            }
        }

        private void dataGridView2_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtUrunKodu.Text = dataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtUrunAdi.Text = dataGridView2.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtAlanKisi.Text = dataGridView2.Rows[e.RowIndex].Cells[2].Value.ToString();
            dtpAlisTarihi.Value = Convert.ToDateTime(dataGridView2.Rows[e.RowIndex].Cells[3].Value);
            txtUrunMarka.Text = dataGridView2.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtUrunModel.Text = dataGridView2.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtAciklamaa.Text = dataGridView2.Rows[e.RowIndex].Cells[6].Value.ToString();
        }

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            DisplayData();
            if (dataGridView2.DataSource == null)
            {
                MessageBox.Show("DataGridView'e veri bağlanamadı.");
            }
            else
            {
                DataTable dt = (DataTable)dataGridView2.DataSource;
                MessageBox.Show(dt.Rows.Count + " satır yüklendi.");
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
