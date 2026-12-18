using Microsoft.Data.SqlClient;
using Rosterly_HR.Security;

namespace Rosterly_HR.Data
{
    
    public static class DbSeeder
    {
        public static void CreateDemoAccountsIfNeeded()
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                
                SqlCommand count = new SqlCommand("SELECT COUNT(*) FROM Users", conn);//demo accounnt creation
                int total = (int)count.ExecuteScalar();
                if (total > 0)
                {
                    return;
                }

                //demo employee login
                SqlCommand addEmployeeUser = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, Role, EmployeeId) " +
                    "VALUES ('priya', @hash, 'Employee', 3)", conn);
                addEmployeeUser.Parameters.AddWithValue("@hash", PasswordHasher.Hash("Employee@123"));
                addEmployeeUser.ExecuteNonQuery();

                // HR admin login. 
                SqlCommand addAdminUser = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, Role) VALUES ('admin', @hash, 'HRAdmin'); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
                addAdminUser.Parameters.AddWithValue("@hash", PasswordHasher.Hash("Admin@123"));
                int adminUserId = (int)addAdminUser.ExecuteScalar();

                // The admin profile that links to that login.
                SqlCommand addAdmin = new SqlCommand(
                    "INSERT INTO Admins (UserId, FullName) VALUES (@userId, 'HR Admin')", conn);
                addAdmin.Parameters.AddWithValue("@userId", adminUserId);
                addAdmin.ExecuteNonQuery();
            }
        }
    }
}