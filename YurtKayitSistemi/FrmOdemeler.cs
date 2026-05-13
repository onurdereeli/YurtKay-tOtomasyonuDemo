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
    public partial class FrmOdemeler : Form
    {
        public FrmOdemeler()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }


        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");

        private void FrmOdemeler_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlDataAdapter dataAdapter = new SqlDataAdapter("select Ogrid,OgrAd,OgrSoyad,OgrKalanBorc from Borclar", baglanti);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen;
            string id, ad, soyad, kalan;
            secilen = dataGridView1.SelectedCells[0].RowIndex;
            id = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            ad = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            soyad = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            kalan = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtad.Text = ad;
            txtsoyad.Text = soyad;
            txtkalan.Text = kalan;
            txtogrid.Text = id;


        }

        

        int odenen, kalan, yeniborc;
        private void btnodemeal_Click(object sender, EventArgs e)
        {
            try
            {
 odenen = Convert.ToInt32(txtodenen.Text);
            kalan = Convert.ToInt32(txtkalan.Text);
            yeniborc = kalan - odenen;
            txtkalan.Text = yeniborc.ToString();
                
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update Borclar set Ogrkalanborc=@p1 where Ogrid=@p2",baglanti);
            komut.Parameters.AddWithValue("@p2", txtogrid.Text);
            komut.Parameters.AddWithValue("@p1", txtkalan.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            //Kasa Tablosuna Ekleme Yapma

            baglanti.Open() ;
            SqlCommand komut2 = new SqlCommand("insert into Kasa (OdemeAy,OdemeMiktar) values (@k1,@k2)", baglanti);
            komut2.Parameters.AddWithValue("@k1", txtodenenay.Text);
            komut2.Parameters.AddWithValue("@k2", txtodenen.Text);
            komut2.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("başarılı");
            }
            catch
            {
                MessageBox.Show("başarısız");

            }
           




        }
    }
}
