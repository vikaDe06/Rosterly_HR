using Microsoft.Data.SqlClient;

namespace Rosterly_HR.Data
{
    
    public static class Db
    {
        //connection to the database.
        public static string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=RosterlyHR;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection() //method for getting a connection to the database.
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}