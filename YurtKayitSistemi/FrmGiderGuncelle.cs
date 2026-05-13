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
    public partial class FrmGiderGuncelle : Form
    {
        public FrmGiderGuncelle()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }
        public string elektrik, su, dogalgaz, gida, diger, internet, personel, id;

        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");


        private void FrmGiderGuncelle_Load(object sender, EventArgs e)
        {
            txtgiderid.Text = id;
            txtelektrik.Text = elektrik;
            txtgida.Text = gida;
            txtsu.Text = su;
            txtpersonel.Text = personel;
            txtinternet.Text = internet;
            txtdogalgaz.Text = dogalgaz;
            txtdiger.Text = diger;
        }

        private void Btnguncelle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("update Giderler set Elektrik=@p1,Su=@p2,Doğalgaz=@p3,internet=@p4,Gıda=@p5,Personel=@p6,Diger=@p7 where Odemeid=@p8", baglanti);
                komut.Parameters.AddWithValue("@p1", txtelektrik.Text);
                komut.Parameters.AddWithValue("@p2", txtsu.Text);
                komut.Parameters.AddWithValue("@p3", txtdogalgaz.Text);
                komut.Parameters.AddWithValue("@p4", txtinternet.Text);
                komut.Parameters.AddWithValue("@p5", txtgida.Text);
                komut.Parameters.AddWithValue("@p6", txtpersonel.Text);
                komut.Parameters.AddWithValue("@p7", txtdiger.Text);
                komut.Parameters.AddWithValue("@p8", txtgiderid.Text);

                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("tamamlandı");
            }
            catch {

                MessageBox.Show("");
            }
        }
    }
}
