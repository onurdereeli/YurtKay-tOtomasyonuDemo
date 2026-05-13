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
    public partial class FrmGider : Form
    {
        public FrmGider()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Giderler (Elektrik,Su,Doğalgaz,internet,Gıda,Personel,Diger) Values (@p1,@p2,@p3,@p4,@p5,@p6,@p7)", baglanti);
                komut.Parameters.AddWithValue("@p1", txtelektrik.Text);
                komut.Parameters.AddWithValue("@p2", txtsu.Text);
                komut.Parameters.AddWithValue("@p3", txtdogalgaz.Text);
                komut.Parameters.AddWithValue("@p4", txtinternet.Text);
                komut.Parameters.AddWithValue("@p5", txtgida.Text);
                komut.Parameters.AddWithValue("@p6", txtpersonel.Text);
                komut.Parameters.AddWithValue("@p7", txtdiger.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("başarılı bebek");
            }
            catch (Exception)
            {
                MessageBox.Show("Hata oluştu yeniden deneyin ");

            }

        }
        public string elektrik, su, dogalgaz, gida, diger, internet, personel, id;
        private void FrmGider_Load(object sender, EventArgs e)
        {


            txtelektrik.Text = elektrik;
            
            txtgida.Text = gida;
            txtsu.Text = su;
            txtpersonel.Text = personel;
            txtinternet.Text = internet;
            txtdogalgaz.Text = dogalgaz;
            txtdiger.Text = diger;

        }
    }
}
