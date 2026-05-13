using System.Data.SqlClient;

public class SqlBaglantim
{
    public SqlConnection baglanti()
    {
        SqlConnection baglan = new SqlConnection(
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=YurtKayit;Integrated Security=True;TrustServerCertificate=True");

        baglan.Open();
        return baglan;
    }
}