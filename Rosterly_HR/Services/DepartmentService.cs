using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;

namespace Rosterly_HR.Services
{
    // Department rules and queries. A1 section 4.1.4.
    public static class DepartmentService
    {
        // Active departments only. The sign up and employee drop-downs use this.
        public static DataTable GetActiveDepartments()
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql = "SELECT DepartmentId, Name FROM Departments WHERE IsActive = 1 ORDER BY Name";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // All departments for the grid. Shows the manager's name and the number of active staff.
        public static DataTable GetAllForGrid()
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT d.DepartmentId, d.Name, d.Description, d.ManagerEmployeeId, " +
                    "m.FirstName + ' ' + m.LastName AS Manager, " +
                    "(SELECT COUNT(*) FROM Employees e WHERE e.DepartmentId = d.DepartmentId AND e.Status = 'Active') AS ActiveEmployees, " +
                    "d.IsActive " +
                    "FROM Departments d " +
                    "LEFT JOIN Employees m ON m.EmployeeId = d.ManagerEmployeeId " +
                    "ORDER BY d.Name";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Adds a department. A managerId of 0 means no manager.
        public static bool Add(string name, string description, int managerId, out string message)
        {
            message = "";
            string cleanName = name.Trim();

            if (cleanName == "")
            {
                message = "Enter a department name.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                if (NameTaken(conn, cleanName, 0))
                {
                    message = "A department with that name already exists.";
                    return false;
                }

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Departments (Name, Description, ManagerEmployeeId, IsActive) " +
                    "VALUES (@name, @description, @manager, 1)", conn);
                cmd.Parameters.AddWithValue("@name", cleanName);
                cmd.Parameters.AddWithValue("@description", description.Trim());
                cmd.Parameters.AddWithValue("@manager", ManagerValue(managerId));
                cmd.ExecuteNonQuery();
            }

            message = "Department added.";
            return true;
        }

        // Changes an existing department.
        public static bool Update(int departmentId, string name, string description, int managerId, out string message)
        {
            message = "";
            string cleanName = name.Trim();

            if (cleanName == "")
            {
                message = "Enter a department name.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                if (NameTaken(conn, cleanName, departmentId))
                {
                    message = "A department with that name already exists.";
                    return false;
                }

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Departments SET Name = @name, Description = @description, ManagerEmployeeId = @manager " +
                    "WHERE DepartmentId = @id", conn);
                cmd.Parameters.AddWithValue("@name", cleanName);
                cmd.Parameters.AddWithValue("@description", description.Trim());
                cmd.Parameters.AddWithValue("@manager", ManagerValue(managerId));
                cmd.Parameters.AddWithValue("@id", departmentId);
                cmd.ExecuteNonQuery();
            }

            message = "Department updated.";
            return true;
        }

        // Turns a department off. Departments are never deleted (A1 section 2.1).
        // A department that still has active staff cannot be turned off.
        public static bool Deactivate(int departmentId, out string message)
        {
            message = "";

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand count = new SqlCommand(
                    "SELECT COUNT(*) FROM Employees WHERE DepartmentId = @id AND Status = 'Active'", conn);
                count.Parameters.AddWithValue("@id", departmentId);

                if ((int)count.ExecuteScalar() > 0)
                {
                    message = "This department still has active employees. Move them first.";
                    return false;
                }

                SqlCommand update = new SqlCommand(
                    "UPDATE Departments SET IsActive = 0 WHERE DepartmentId = @id", conn);
                update.Parameters.AddWithValue("@id", departmentId);
                update.ExecuteNonQuery();
            }

            message = "Department deactivated.";
            return true;
        }

        // True when another department already has this name.
        // Pass 0 when adding. Pass the department's own id when updating.
        private static bool NameTaken(SqlConnection conn, string name, int exceptId)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Departments WHERE Name = @name AND DepartmentId <> @id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", exceptId);
            return (int)cmd.ExecuteScalar() > 0;
        }

        // SQL Server stores "no manager" as NULL, not as 0.
        private static object ManagerValue(int managerId)
        {
            if (managerId == 0)
            {
                return DBNull.Value;
            }
            return managerId;
        }
    }
}