using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;
using Rosterly_HR.Models;
using System.Collections.Generic;
using System.Globalization;

namespace Rosterly_HR.Services
{
    // Employee rules and queries. A1 sections 4.1.2 and 4.1.3.
    public static class EmployeeService
    {
        // All employees for the grid. An empty search text shows everyone.
        public static DataTable GetAll(string search)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT e.EmployeeId, e.FirstName + ' ' + e.LastName AS FullName, e.Email, " +
                    "d.Name AS Department, e.JobTitle, e.HireDate, e.MonthlySalary, e.Status " +
                    "FROM Employees e " +
                    "JOIN Departments d ON d.DepartmentId = e.DepartmentId " +
                    "WHERE (e.FirstName + ' ' + e.LastName LIKE @search OR e.Email LIKE @search) " +
                    "ORDER BY e.FirstName";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Active employees, for the manager and payroll drop-downs.
        public static DataTable GetActiveEmployees()
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT EmployeeId, FirstName + ' ' + LastName AS FullName " +
                    "FROM Employees WHERE Status = 'Active' ORDER BY FirstName";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // The attendance drop-down. "All employees" (id 0) comes first, then the active employees.
        public static DataTable GetEmployeeChoices()
        {
            DataTable table = new DataTable();
            table.Columns.Add("EmployeeId", typeof(int));
            table.Columns.Add("FullName", typeof(string));
            table.Rows.Add(0, "All employees");

            DataTable active = GetActiveEmployees();
            foreach (DataRow row in active.Rows)
            {
                table.Rows.Add(row["EmployeeId"], row["FullName"]);
            }

            return table;
        }

        // Reads one employee. Returns null if the id does not exist.
        public static Employee GetById(int employeeId)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT EmployeeId, FirstName, LastName, Email, JobTitle, DepartmentId, " +
                    "HireDate, MonthlySalary, AnnualLeaveBalance, Status " +
                    "FROM Employees WHERE EmployeeId = @id", conn);
                cmd.Parameters.AddWithValue("@id", employeeId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Employee emp = new Employee();
                    emp.EmployeeId = reader.GetInt32(0);
                    emp.FirstName = reader.GetString(1);
                    emp.LastName = reader.GetString(2);
                    emp.Email = reader.GetString(3);
                    emp.JobTitle = reader.GetString(4);
                    emp.DepartmentId = reader.GetInt32(5);
                    emp.HireDate = reader.GetDateTime(6);
                    emp.MonthlySalary = reader.GetDecimal(7);
                    emp.AnnualLeaveBalance = reader.GetInt32(8);
                    emp.Status = reader.GetString(9);
                    return emp;
                }
            }
        }

        // Adds a new employee (isNew = true) or saves changes (isNew = false).
        // The leave balance is not changed here.
        public static bool Save(Employee emp, bool isNew, out string message)
        {
            message = "";

            if (emp.FirstName.Trim() == "" || emp.LastName.Trim() == "")
            {
                message = "Enter the first name and the last name.";
                return false;
            }

            if (!BusinessRules.IsValidEmail(emp.Email))
            {
                message = "Enter a valid email address.";
                return false;
            }

            if (emp.JobTitle.Trim() == "")
            {
                message = "Enter the job title.";
                return false;
            }

            if (emp.MonthlySalary < 0)
            {
                message = "The salary cannot be negative.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                // The email must not belong to a different employee.
                SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM Employees WHERE Email = @email AND EmployeeId <> @id", conn);
                check.Parameters.AddWithValue("@email", emp.Email.Trim());
                check.Parameters.AddWithValue("@id", emp.EmployeeId);

                if ((int)check.ExecuteScalar() > 0)
                {
                    message = "That email is already used by another employee.";
                    return false;
                }

                if (isNew)
                {
                    SqlCommand insert = new SqlCommand(
                        "INSERT INTO Employees (FirstName, LastName, Email, JobTitle, DepartmentId, " +
                        "HireDate, MonthlySalary, AnnualLeaveBalance, Status) " +
                        "VALUES (@first, @last, @email, @title, @dept, @hire, @salary, 30, @status)", conn);
                    AddEmployeeParameters(insert, emp);
                    insert.ExecuteNonQuery();
                    message = "Employee added.";
                }
                else
                {
                    SqlCommand update = new SqlCommand(
                        "UPDATE Employees SET FirstName = @first, LastName = @last, Email = @email, " +
                        "JobTitle = @title, DepartmentId = @dept, HireDate = @hire, " +
                        "MonthlySalary = @salary, Status = @status WHERE EmployeeId = @id", conn);
                    AddEmployeeParameters(update, emp);
                    update.Parameters.AddWithValue("@id", emp.EmployeeId);
                    update.ExecuteNonQuery();
                    message = "Employee updated.";
                }
            }

            return true;
        }

        // Approves a Pending account. The employee must have a salary first.
        public static bool Approve(int employeeId, out string message)
        {
            message = "";
            string status = "";
            decimal salary = 0;

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand read = new SqlCommand(
                    "SELECT Status, MonthlySalary FROM Employees WHERE EmployeeId = @id", conn);
                read.Parameters.AddWithValue("@id", employeeId);

                using (SqlDataReader reader = read.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        status = reader.GetString(0);
                        salary = reader.GetDecimal(1);
                    }
                }

                if (status != "Pending")
                {
                    message = "Only pending accounts can be approved.";
                    return false;
                }

                if (salary <= 0)
                {
                    message = "Set a monthly salary before you approve this account.";
                    return false;
                }

                SqlCommand update = new SqlCommand(
                    "UPDATE Employees SET Status = 'Active' WHERE EmployeeId = @id", conn);
                update.Parameters.AddWithValue("@id", employeeId);
                update.ExecuteNonQuery();
            }

            message = "Account approved.";
            return true;
        }

        // Turns an employee off. Employees are never deleted (A1 section 2.1).
        public static bool Deactivate(int employeeId, out string message)
        {
            message = "";

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand update = new SqlCommand(
                    "UPDATE Employees SET Status = 'Inactive' WHERE EmployeeId = @id", conn);
                update.Parameters.AddWithValue("@id", employeeId);
                update.ExecuteNonQuery();
            }

            message = "Employee deactivated.";
            return true;
        }

        // The same values are used for INSERT and UPDATE, so we write them once here.
        private static void AddEmployeeParameters(SqlCommand cmd, Employee emp)
        {
            cmd.Parameters.AddWithValue("@first", emp.FirstName.Trim());
            cmd.Parameters.AddWithValue("@last", emp.LastName.Trim());
            cmd.Parameters.AddWithValue("@email", emp.Email.Trim());
            cmd.Parameters.AddWithValue("@title", emp.JobTitle.Trim());
            cmd.Parameters.AddWithValue("@dept", emp.DepartmentId);
            cmd.Parameters.AddWithValue("@hire", emp.HireDate);
            cmd.Parameters.AddWithValue("@salary", emp.MonthlySalary);
            cmd.Parameters.AddWithValue("@status", emp.Status);
        }

        // Imports employees from a CSV file saved from Excel.
        // The first row must be the headings. All rows are checked first.
        // If any row has a problem, nothing is saved.
        public static bool ImportCsv(string path, out string message)
        {
            message = "";

            string[] lines = System.IO.File.ReadAllLines(path);
            if (lines.Length < 2)
            {
                message = "The file has no employee rows. The first row must be the headings.";
                return false;
            }

            // Step 1: find the position of each column by its heading.
            string[] headings = lines[0].Split(',');
            int cFirst = FindColumn(headings, "FirstName");
            int cLast = FindColumn(headings, "LastName");
            int cEmail = FindColumn(headings, "Email");
            int cTitle = FindColumn(headings, "JobTitle");
            int cDept = FindColumn(headings, "Department");
            int cHire = FindColumn(headings, "HireDate");
            int cSalary = FindColumn(headings, "MonthlySalary");

            string missing = "";
            if (cFirst < 0) missing = missing + " FirstName";
            if (cLast < 0) missing = missing + " LastName";
            if (cEmail < 0) missing = missing + " Email";
            if (cTitle < 0) missing = missing + " JobTitle";
            if (cDept < 0) missing = missing + " Department";
            if (cHire < 0) missing = missing + " HireDate";
            if (cSalary < 0) missing = missing + " MonthlySalary";

            if (missing != "")
            {
                message = "These headings are missing from the first row:" + missing;
                return false;
            }

            // Step 2: check each row. Nothing is saved yet.
            DataTable departments = DepartmentService.GetActiveDepartments();
            List<Employee> people = new List<Employee>();
            List<string> errors = new List<string>();
            List<string> emailsInFile = new List<string>();

            for (int i = 1; i < lines.Length; i++)
            {
                // Skip empty lines.
                if (lines[i].Trim() == "")
                {
                    continue;
                }

                // Excel row number: the headings are row 1, so the first data row is row 2.
                string where = "Row " + (i + 1) + ": ";
                string[] fields = lines[i].Split(',');

                if (fields.Length < headings.Length)
                {
                    errors.Add(where + "not all columns are filled in.");
                    continue;
                }

                string first = fields[cFirst].Trim();
                string last = fields[cLast].Trim();
                string email = fields[cEmail].Trim();
                string title = fields[cTitle].Trim();
                string deptName = fields[cDept].Trim();
                string hireText = fields[cHire].Trim();
                string salaryText = fields[cSalary].Trim();

                if (first == "" || last == "" || title == "")
                {
                    errors.Add(where + "first name, last name and job title are required.");
                    continue;
                }

                if (!BusinessRules.IsValidEmail(email))
                {
                    errors.Add(where + "the email is not valid: " + email);
                    continue;
                }

                if (emailsInFile.Contains(email.ToLower()) || EmailExists(email))
                {
                    errors.Add(where + "the email is already used: " + email);
                    continue;
                }

                int departmentId = FindDepartmentId(departments, deptName);
                if (departmentId == 0)
                {
                    errors.Add(where + "department not found or not active: " + deptName);
                    continue;
                }

                DateTime hireDate;
                if (!DateTime.TryParseExact(hireText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out hireDate))
                {
                    errors.Add(where + "the hire date must look like 2023-04-10.");
                    continue;
                }

                decimal salary;
                if (!decimal.TryParse(salaryText, NumberStyles.Number, CultureInfo.InvariantCulture, out salary)
                    || salary <= 0)
                {
                    errors.Add(where + "the monthly salary must be a number above 0.");
                    continue;
                }

                // The row is valid. Keep it until every row has been checked.
                Employee person = new Employee();
                person.FirstName = first;
                person.LastName = last;
                person.Email = email;
                person.JobTitle = title;
                person.DepartmentId = departmentId;
                person.HireDate = hireDate;
                person.MonthlySalary = salary;
                people.Add(person);
                emailsInFile.Add(email.ToLower());
            }

            // Step 3: if there are problems, show up to 10 of them and save nothing.
            if (errors.Count > 0)
            {
                message = "Nothing was imported. Fix these rows in Excel and try again:" + Environment.NewLine;
                int shown = 0;
                foreach (string error in errors)
                {
                    if (shown == 10)
                    {
                        message = message + "...and " + (errors.Count - 10) + " more.";
                        break;
                    }
                    message = message + error + Environment.NewLine;
                    shown = shown + 1;
                }
                return false;
            }

            if (people.Count == 0)
            {
                message = "The file has headings but no employee rows.";
                return false;
            }

            // Step 4: save every employee in one transaction. If one insert fails, none are saved.
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    foreach (Employee person in people)
                    {
                        SqlCommand insert = new SqlCommand(
                            "INSERT INTO Employees (FirstName, LastName, Email, JobTitle, DepartmentId, " +
                            "HireDate, MonthlySalary, AnnualLeaveBalance, Status) " +
                            "VALUES (@first, @last, @email, @title, @dept, @hire, @salary, 30, 'Active')", conn, tx);
                        insert.Parameters.AddWithValue("@first", person.FirstName);
                        insert.Parameters.AddWithValue("@last", person.LastName);
                        insert.Parameters.AddWithValue("@email", person.Email);
                        insert.Parameters.AddWithValue("@title", person.JobTitle);
                        insert.Parameters.AddWithValue("@dept", person.DepartmentId);
                        insert.Parameters.AddWithValue("@hire", person.HireDate);
                        insert.Parameters.AddWithValue("@salary", person.MonthlySalary);
                        insert.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (Exception)
                {
                    tx.Rollback();
                    message = "The import failed while saving. Nothing was saved.";
                    return false;
                }
            }

            message = "Imported " + people.Count + " employees. They are Active with 30 days of annual leave.";
            return true;
        }

        // Returns the column position of a heading, or -1 if the heading is not there.
        private static int FindColumn(string[] headings, string name)
        {
            for (int i = 0; i < headings.Length; i++)
            {
                if (headings[i].Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        // Returns the id of an active department with this name, or 0 if there is none.
        private static int FindDepartmentId(DataTable departments, string name)
        {
            foreach (DataRow row in departments.Rows)
            {
                if (row["Name"].ToString().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return (int)row["DepartmentId"];
                }
            }
            return 0;
        }

        // True when this email is already in the database.
        private static bool EmailExists(string email)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Employees WHERE Email = @email", conn);
                cmd.Parameters.AddWithValue("@email", email);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}