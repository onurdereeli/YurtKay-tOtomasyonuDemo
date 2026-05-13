using Microsoft.Data.SqlClient;

    namespace YurtKayitSistemi
{
    public partial class FrmÖgrKayit : Form
    {
        public FrmÖgrKayit()
        {
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");


        private void btnögrencikaydet_Click(object sender, EventArgs e)
        {

            //öğrenci kaydetme  //borç ekleme 
            try
            {
                baglanti.Open();
                SqlCommand komutkaydet = new SqlCommand("insert into Ogrenci(OgrAd,OgrSoyad,OgrTC,OgrTelefon,OgrDogum,OgrBolum, OgrMail, OgrOdaNo, OgrVeliAdSoyad, OgrVeliTelefon,OgrVeliAdres) values(@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", baglanti);
                komutkaydet.Parameters.AddWithValue("@p1", txtad.Text);
                komutkaydet.Parameters.AddWithValue("@p2", txtsoyad.Text);
                komutkaydet.Parameters.AddWithValue("@p3", msktxttc.Text);
                komutkaydet.Parameters.AddWithValue("@p4", msktxttel.Text);
                komutkaydet.Parameters.AddWithValue("@p5", msktxtdogum.Text);
                komutkaydet.Parameters.AddWithValue("@p6", cmbboxbolum.Text);
                komutkaydet.Parameters.AddWithValue("@p7", msktxtboxmail.Text);
                komutkaydet.Parameters.AddWithValue("@p8", cmbboxodano.Text);
                komutkaydet.Parameters.AddWithValue("@p9", msktxtboxveliadsoyad.Text);
                komutkaydet.Parameters.AddWithValue("@p10", msktxtboxvelitel.Text);
                komutkaydet.Parameters.AddWithValue("@p11", rchtxtboxadres.Text);
                komutkaydet.ExecuteNonQuery(); // sorgu yürütme işlemi
                baglanti.Close();
                MessageBox.Show("Kayıt Başarılı bir şekilde eklendi  ");


                // öğrenci id yi labele çekme 
                baglanti.Open();
                SqlCommand komögrid = new SqlCommand("select Ogrid from Ogrenci", baglanti);
                SqlDataReader oku = komögrid.ExecuteReader();
                while (oku.Read())
                {
                    label12.Text = oku[0].ToString();
                }
                baglanti.Close();


                baglanti.Open();

                SqlCommand komutkaydet2 = new SqlCommand("insert into Borclar(Ogrid,OgrAd,OgrSoyad) values(@b1,@b2,@b3)", baglanti);
                komutkaydet2.Parameters.AddWithValue("@b1", label12.Text);
                komutkaydet2.Parameters.AddWithValue("@b2", txtad.Text);
                komutkaydet2.Parameters.AddWithValue("@b3", txtsoyad.Text);
                komutkaydet2.ExecuteNonQuery();
                baglanti.Close();





            }
            catch (Exception a)
            {
                MessageBox.Show("HATA tekrardan deneyin");
                MessageBox.Show(a.Message);

            }
            //öğrenci oda kontenjanını arttırma 
            baglanti.Open();
            SqlCommand komutoda = new SqlCommand("update Odalar set OdaAktif=OdaAktif+1 where OdaNo=@oda1", baglanti);
            komutoda.Parameters.AddWithValue("@oda1", cmbboxodano.Text);
            komutoda.ExecuteNonQuery();
            baglanti.Close();





        }

        private void FrmÖgrKayit_Load(object sender, EventArgs e)
        {
            // bölüm comboboxa verileri çekme kodu 
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select Bolumad from Bolumler", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {

                cmbboxbolum.Items.Add(oku[0].ToString());


            }
            baglanti.Close();
            //comboboxa verileri çekme kodu 

            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select Odano from Odalar where OdaAktif<OdaKapasite", baglanti);
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                cmbboxodano.Items.Add(oku2[0].ToString());
            }
            baglanti.Close();

        }

        private void txtad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtsoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void msktxtboxveliadsoyad_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
