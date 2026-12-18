using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;
using Rosterly_HR.Models;
using Rosterly_HR.Security;

namespace Rosterly_HR.Services
{

    public static class AuthService
    {

        public static User Login(string username, string password, out string message)
        {
            message = "";

            try
            {
                User user = FindUser(username);
                if (user == null)
                {
                    message = "Username or password is incorrect.";
                    return null;
                }


                if (user.LockedUntil.HasValue && user.LockedUntil.Value > DateTime.Now) //lockout method codes
                {
                    message = "Account locked. Try again after " + user.LockedUntil.Value.ToString("HH:mm") + ".";
                    return null;
                }


                if (!PasswordHasher.Verify(password, user.PasswordHash))
                {
                    user.FailedAttempts = user.FailedAttempts + 1;
                    DateTime? lockUntil = null;

                    if (user.FailedAttempts >= BusinessRules.MaxFailedAttempts)
                    {
                        lockUntil = DateTime.Now.AddMinutes(BusinessRules.LockMinutes);
                        user.FailedAttempts = 0;
                        message = "Too many failed attempts. Account locked until " + lockUntil.Value.ToString("HH:mm") + ".";
                    }
                    else
                    {
                        message = "Username or password is incorrect.";
                    }

                    SaveLockState(user.UserId, user.FailedAttempts, lockUntil);
                    return null;
                }


                if (user.EmployeeId.HasValue)
                {
                    string status = GetEmployeeStatus(user.EmployeeId.Value);

                    if (status == "Pending")
                    {
                        message = "Your account is waiting for approval.";
                        return null;
                    }
                    if (status == "Inactive")
                    {
                        message = "This account is inactive.";
                        return null;
                    }
                }


                SaveLockState(user.UserId, 0, null);
                user.FailedAttempts = 0;
                user.LockedUntil = null;
                return user;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("Login failed: " + ex.Message);
                message = "Could not sign in. Please try again.";
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Login failed: " + ex.Message);
                message = "An unexpected error occurred. Please try again.";
                return null;
            }
        }

        //a new method for checking details of sign up
        // Checks the sign up fields. Returns the first problem found, or an empty string when all are valid.
        private static string CheckSignUpDetails(string name, string user, string mail, string title, string password)
        {
            if (name == "" || user == "" || mail == "" || title == "")
            {
                return "Fill in every field marked with *.";
            }

            if (user.Length < BusinessRules.MinUsernameLength)
            {
                return "Username must be at least 3 characters.";
            }

            if (!BusinessRules.IsValidEmail(mail))
            {
                return "Enter a valid email address.";
            }

            if (password.Length < BusinessRules.MinPasswordLength || !HasDigit(password))
            {
                return "Password must be at least 8 characters and include one number.";
            }

            return "";
        }

        // Creates a Pending employee and a login for them. HR must approve the account.
        public static bool Register(string fullName, string username, string email, string password,
            string jobTitle, int departmentId, out string message)
        {
            message = "";

            try
            {
                string name = fullName.Trim();
                string user = username.Trim();
                string mail = email.Trim();
                string title = jobTitle.Trim();

                // Step 1: check the form fields. The checks are in CheckSignUpDetails.
                string problem = CheckSignUpDetails(name, user, mail, title, password);
                if (problem != "")
                {
                    message = problem;
                    return false;
                }

                using (SqlConnection conn = Db.GetConnection())
                {
                    // Step 2: the username and the email must not exist yet.
                    SqlCommand checkUser = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @name", conn);
                    checkUser.Parameters.AddWithValue("@name", user);
                    if ((int)checkUser.ExecuteScalar() > 0)
                    {
                        message = "That username is already taken.";
                        return false;
                    }

                    SqlCommand checkEmail = new SqlCommand("SELECT COUNT(*) FROM Employees WHERE Email = @mail", conn);
                    checkEmail.Parameters.AddWithValue("@mail", mail);
                    if ((int)checkEmail.ExecuteScalar() > 0)
                    {
                        message = "That email is already registered.";
                        return false;
                    }

                    // Step 3: the department must be active.
                    SqlCommand checkDept = new SqlCommand(
                        "SELECT COUNT(*) FROM Departments WHERE DepartmentId = @dept AND IsActive = 1", conn);
                    checkDept.Parameters.AddWithValue("@dept", departmentId);
                    if ((int)checkDept.ExecuteScalar() == 0)
                    {
                        message = "Choose an active department.";
                        return false;
                    }

                    // Step 4: split the full name into first name and last name.
                    string firstName = name;
                    string lastName = "";
                    int space = name.IndexOf(' ');
                    if (space > 0)
                    {
                        firstName = name.Substring(0, space);
                        lastName = name.Substring(space + 1).Trim();
                    }

                    // Step 5: save the employee and the login together. If one fails, neither is saved.
                    SqlTransaction tx = conn.BeginTransaction();
                    try
                    {
                        SqlCommand addEmployee = new SqlCommand(
                            "INSERT INTO Employees (FirstName, LastName, Email, JobTitle, DepartmentId, HireDate, MonthlySalary, AnnualLeaveBalance, Status) " +
                            "VALUES (@first, @last, @mail, @title, @dept, GETDATE(), 0, @leave, 'Pending'); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx);
                        addEmployee.Parameters.AddWithValue("@leave", BusinessRules.AnnualLeaveDays);
                        addEmployee.Parameters.AddWithValue("@first", firstName);
                        addEmployee.Parameters.AddWithValue("@last", lastName);
                        addEmployee.Parameters.AddWithValue("@mail", mail);
                        addEmployee.Parameters.AddWithValue("@title", title);
                        addEmployee.Parameters.AddWithValue("@dept", departmentId);
                        int newEmployeeId = (int)addEmployee.ExecuteScalar();

                        SqlCommand addUser = new SqlCommand(
                            "INSERT INTO Users (Username, PasswordHash, Role, EmployeeId) " +
                            "VALUES (@name, @hash, 'Employee', @employeeId)", conn, tx);
                        addUser.Parameters.AddWithValue("@name", user);
                        addUser.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                        addUser.Parameters.AddWithValue("@employeeId", newEmployeeId);
                        addUser.ExecuteNonQuery();

                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        tx.Rollback();
                        message = "Could not save the account. Please try again.";
                        return false;
                    }
                }

                message = "Account created. An HR admin must approve it before you can sign in.";
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("Register failed: " + ex.Message);
                message = "Could not connect to the database. Please try again.";
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Register failed: " + ex.Message);
                message = "An unexpected error occurred. Nothing was saved.";
                return false;
            }
        }

        // Reads one user from the database. Returns null if there is no such username.
        private static User FindUser(string username)
        {
            User user = null;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT UserId, Username, PasswordHash, Role, EmployeeId, FailedAttempts, LockedUntil " +
                        "FROM Users WHERE Username = @name", conn);
                    cmd.Parameters.AddWithValue("@name", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User();
                            user.UserId = reader.GetInt32(0);
                            user.Username = reader.GetString(1);
                            user.PasswordHash = reader.GetString(2);
                            user.Role = reader.GetString(3);
                            if (!reader.IsDBNull(4))
                            {
                                user.EmployeeId = reader.GetInt32(4);
                            }
                            user.FailedAttempts = reader.GetInt32(5);
                            if (!reader.IsDBNull(6))
                            {
                                user.LockedUntil = reader.GetDateTime(6);
                            }
                        }
                    }

                    // HR admins also need their AdminId.
                    if (user != null && user.Role == "HRAdmin")
                    {
                        user.AdminId = GetAdminId(conn, user.UserId);
                    }
                }
            }
            catch (Exception ex)
            {
                // Rethrown so Login shows one message to the user.
                System.Diagnostics.Debug.WriteLine("FindUser failed: " + ex.Message);
                throw;
            }

            return user;
        }

        private static int? GetAdminId(SqlConnection conn, int userId)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT AdminId FROM Admins WHERE UserId = @id", conn);
                cmd.Parameters.AddWithValue("@id", userId);

                object result = cmd.ExecuteScalar();
                if (result == null)
                {
                    return null;
                }
                return (int)result;
            }
            catch (Exception ex)
            {
                // Rethrown so Login shows one message to the user.
                System.Diagnostics.Debug.WriteLine("GetAdminId failed: " + ex.Message);
                throw;
            }
        }

        private static string GetEmployeeStatus(int employeeId)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("SELECT Status FROM Employees WHERE EmployeeId = @id", conn);
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    return (string)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                // Rethrown so Login shows one message to the user.
                System.Diagnostics.Debug.WriteLine("GetEmployeeStatus failed: " + ex.Message);
                throw;
            }
        }

        // Saves the failed-attempt count and the lock time for one user.
        private static void SaveLockState(int userId, int failedAttempts, DateTime? lockedUntil)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET FailedAttempts = @failed, LockedUntil = @locked WHERE UserId = @id", conn);
                    cmd.Parameters.AddWithValue("@failed", failedAttempts);
                    cmd.Parameters.AddWithValue("@id", userId);

                    if (lockedUntil.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@locked", lockedUntil.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@locked", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Rethrown so Login shows one message to the user.
                System.Diagnostics.Debug.WriteLine("SaveLockState failed: " + ex.Message);
                throw;
            }
        }

        private static bool HasDigit(string text)
        {
            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    return true;
                }
            }
            return false;
        }
    }
}