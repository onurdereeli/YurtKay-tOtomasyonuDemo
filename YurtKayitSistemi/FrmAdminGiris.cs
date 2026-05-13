using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace YurtKayitSistemi
{
    public partial class FrmAdminGiris : Form
    {
        public FrmAdminGiris()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");

        private void btnsifre_Click(object sender, EventArgs e)
        {
                baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from admin where YoneticiAd=@p1 and YoneticiSifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", txtkullaniciadi.Text);
            komut.Parameters.AddWithValue("@p2", txtkullanicisifre.Text);
            SqlDataReader oku = komut.ExecuteReader();

            if (oku.Read())
            {
                FrmAnaForm fr = new FrmAnaForm();
                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı ya da şifre");
                
            }


        }

        private void FrmAdminGiris_Load(object sender, EventArgs e)
        {

        }
    }
}
