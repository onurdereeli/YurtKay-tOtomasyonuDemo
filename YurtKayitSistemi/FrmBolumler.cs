using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace YurtKayitSistemi
{
    public partial class FrmBolumler : Form
    {
        public FrmBolumler()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");

        public void verigetir()
        {

            baglanti.Open();
            SqlDataAdapter komut = new SqlDataAdapter("Select * From Bolumler", baglanti);
            DataTable dt = new DataTable();
            komut.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }
        private void FrmBolumler_Load(object sender, EventArgs e)
        {
            verigetir();
        }

        private void pcbbolumekle_Click(object sender, EventArgs e)
        {
            //veri ekleme 
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Bolumler (Bolumad) values (@p1)", baglanti);
                komut.Parameters.AddWithValue("@p1", txtbolumadi.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Bölüm eklendi");
                verigetir();
            }
            catch (Exception)
            {

                MessageBox.Show("Hata");
            }

        }

        private void pcbbolumsil_Click(object sender, EventArgs e)
        {
            //veri silme 
            try
            {
                baglanti.Open();
                SqlCommand komut2 = new SqlCommand("delete from Bolumler where Bolumid=@p1", baglanti);
                komut2.Parameters.AddWithValue("@p1", txtbolumid.Text);
                komut2.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Silme işlemi gerçekleşti");

            }
            catch
            {

                MessageBox.Show("Hata,işlem gerçekleşmedi");

            }

        }
        int secilen;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // seçilenin gösterilmesi
            string id, bölümadi;

            secilen = dataGridView1.SelectedCells[0].RowIndex;
            id = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            bölümadi = dataGridView1.Rows[secilen].Cells[1].Value.ToString();

            txtbolumid.Text = id;
            txtbolumadi.Text = bölümadi;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pcbbolumedit_Click(object sender, EventArgs e)
        {
            try
            {
            baglanti.Open();
            SqlCommand güncelle = new SqlCommand("update Bolumler set Bolumad=@p1 where Bolumid=@p2", baglanti);
            güncelle.Parameters.AddWithValue("@p2", txtbolumid.Text);
            güncelle.Parameters.AddWithValue("@p1", txtbolumadi.Text);
            güncelle.ExecuteNonQuery();
            baglanti.Close();
                MessageBox.Show("Güncelleme başarılı");
                verigetir();
            }
            catch {
                MessageBox.Show("Hata");
            
            }

        }
    }
}
