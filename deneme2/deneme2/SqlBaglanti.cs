using System.Configuration;
using System.Data.SqlClient;

namespace Deneme
{
    internal class SqlBaglanti
    {
        public SqlConnection baglan()
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["HastaneDB"].ConnectionString
            );
            con.Open();
            return con;
        }
    }
}
