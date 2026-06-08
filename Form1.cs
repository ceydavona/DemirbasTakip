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
using MySqlX.XDevAPI;

namespace DemirbasTakip
{
    public partial class frmDemirbasTakip : Form
    {
        public frmDemirbasTakip()
        {
            InitializeComponent();
            txtParola.PasswordChar = '*'; // Parolanın gizlenmesi
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string parola = txtParola.Text;

            string connectionString = "server=Localhost;database=personel;uid=root;pwd=;";

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT COUNT(1) FROM kullanicilar WHERE KullaniciAdi=@KullaniciAdi AND Parola=@Parola";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    cmd.Parameters.AddWithValue("@Parola", parola);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 1)
                    {
                        MessageBox.Show("Giriş başarılı!");
                        FrmDemirbas frmDemirbas = new FrmDemirbas();
                        frmDemirbas.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya parola yanlış!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message);
                }
            }
        }

        private void frmDemirbasTakip_Load(object sender, EventArgs e)
        {

        }
    }
}


