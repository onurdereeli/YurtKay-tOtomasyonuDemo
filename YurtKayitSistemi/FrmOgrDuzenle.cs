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
    public partial class FrmOgrDuzenle : Form
    {
        public FrmOgrDuzenle()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");


        // Formun en üstünde olması gereken değişken tanımları
        public string id, ad, soyad, TC, telefon, dogum, bolum;
        public string mail, odano, veliad, velitel, adres;

        private void FrmOgrDuzenle_Load(object sender, EventArgs e)
        {
            txtOgrid.Text = id;
            txtad.Text = ad;
            txtsoyad.Text = soyad;
            msktxttc.Text = TC;
            msktxttel.Text = telefon;
            msktxtdogum.Text = dogum;
            cmbboxbolum.Text = bolum;
            msktxtboxmail.Text = mail;
            cmbboxodano.Text = odano;
            msktxtboxveliadsoyad.Text = veliad;
            msktxtboxvelitel.Text = velitel;
            rchtxtboxadres.Text = adres;
        }

        private void btnögrenciduzenle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("update Ogrenci set OgrAd=@p2,OgrSoyad=@p3,OgrTC=@p4,OgrTelefon=@p5,OgrDogum=@p6,OgrBolum=@p7,OgrMail=@p8,OgrOdano=@p9,OgrVeliAdSoyad=@p10,OgrVeliTelefon=@p11,OgrVeliAdres=@p12 where Ogrid=@p1", baglanti);

                komut.Parameters.AddWithValue("@p1", txtOgrid.Text);
                komut.Parameters.AddWithValue("@p2", txtad.Text);
                komut.Parameters.AddWithValue("@p3", txtsoyad.Text);
                komut.Parameters.AddWithValue("@p4", msktxttc.Text);
                komut.Parameters.AddWithValue("@p5", msktxttel.Text);
                komut.Parameters.AddWithValue("@p6", msktxtdogum.Text);
                komut.Parameters.AddWithValue("@p7", cmbboxbolum.Text);
                komut.Parameters.AddWithValue("@p8", msktxtboxmail.Text);
                komut.Parameters.AddWithValue("@p9", cmbboxodano.Text);
                komut.Parameters.AddWithValue("@p10", msktxtboxveliadsoyad.Text);
                komut.Parameters.AddWithValue("@p11", msktxtboxvelitel.Text);
                komut.Parameters.AddWithValue("@p12", rchtxtboxadres.Text);

                komut.ExecuteNonQuery();
               baglanti.Close();
                MessageBox.Show("Kayıt Güncellendi");
            }
            catch (Exception)
            {
                MessageBox.Show("Hata, lütfen tekrar deneyin");
            }
        }
    }
}
