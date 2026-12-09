using Microsoft.Data.SqlClient;

namespace Rosterly_HR.Data
{
    
    public static class Db
    {
        
        public static string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=RosterlyHR;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}