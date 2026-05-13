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
    public partial class FrmGelirİstatistik : Form
    {
        public FrmGelirİstatistik()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");


        private void FrmGelirİstatistik_Load(object sender, EventArgs e)
        {
            try
            {
                //kasadaki toplam tutar
                baglanti.Open();
                SqlCommand komut = new SqlCommand("Select Sum(OdemeMiktar) from Kasa ", baglanti);

                SqlDataReader oku = komut.ExecuteReader();
                while (oku.Read())
                {
                    lblpara.Text = oku[0].ToString();
                }
                baglanti.Close();
                //Tekrarsız olarak ayları listeleme 
                baglanti.Open();
                SqlCommand komut2 = new SqlCommand("Select distinct(OdemeAy) from Kasa ", baglanti);
                SqlDataReader oku2 = komut2.ExecuteReader();
                while (oku2.Read())
                {
                    cmbay.Items.Add(oku2[0].ToString());
                }
                baglanti.Close();
            }
            catch
            {
                MessageBox.Show("Hata");

            }



        }

        private void cmbay_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("select sum(OdemeMiktar) From Kasa where OdemeAy=@p1",baglanti);
            baglanti.Open();
            komut.Parameters.AddWithValue("@p1", cmbay.Text);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblAykazanc.Text = oku[0].ToString();
            }
            baglanti.Close();
        }
    }
}
