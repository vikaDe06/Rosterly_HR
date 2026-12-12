using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;

namespace Rosterly_HR.Services
{
    // Leave rules and queries. A1 section 4.1.5.
    public static class LeaveService
    {
        // Leave requests for the grid. Pass "All" to see every status.
        public static DataTable GetByStatus(string status)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT lr.LeaveRequestId, e.FirstName + ' ' + e.LastName AS Employee, d.Name AS Department, " +
                    "lr.LeaveType, lr.StartDate, lr.EndDate, lr.WorkingDays, lr.Reason, lr.Status, lr.CreatedAt " +
                    "FROM LeaveRequests lr " +
                    "JOIN Employees e ON e.EmployeeId = lr.EmployeeId " +
                    "JOIN Departments d ON d.DepartmentId = e.DepartmentId " +
                    "WHERE (@status = 'All' OR lr.Status = @status) " +
                    "ORDER BY lr.CreatedAt DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@status", status);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // The HR admin approves a pending request.
        // For Annual leave, the days come out of the balance. Both changes are saved together.
        public static bool Approve(int leaveRequestId, int adminId, out string message)
        {
            message = "";

            if (adminId <= 0)
            {
                message = "Only an HR admin can approve leave.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                // Step 1: read the request. Close the reader before we run more commands.
                int employeeId = 0;
                string leaveType = "";
                int days = 0;
                string status = "";

                SqlCommand read = new SqlCommand(
                    "SELECT EmployeeId, LeaveType, WorkingDays, Status FROM LeaveRequests WHERE LeaveRequestId = @id", conn);
                read.Parameters.AddWithValue("@id", leaveRequestId);

                using (SqlDataReader reader = read.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        message = "That request does not exist.";
                        return false;
                    }

                    employeeId = reader.GetInt32(0);
                    leaveType = reader.GetString(1);
                    days = reader.GetInt32(2);
                    status = reader.GetString(3);
                }

                // Step 2: only pending requests can be approved.
                if (status != "Pending")
                {
                    message = "This request has already been decided.";
                    return false;
                }

                // Step 3: save the changes together, or not at all.
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    if (leaveType == "Annual")
                    {
                        // Check the balance again. It may have changed since the request was made.
                        SqlCommand balance = new SqlCommand(
                            "SELECT AnnualLeaveBalance FROM Employees WHERE EmployeeId = @emp", conn, tx);
                        balance.Parameters.AddWithValue("@emp", employeeId);
                        int daysLeft = (int)balance.ExecuteScalar();

                        if (daysLeft < days)
                        {
                            tx.Rollback();
                            message = "The employee does not have enough annual leave for this request.";
                            return false;
                        }

                        SqlCommand take = new SqlCommand(
                            "UPDATE Employees SET AnnualLeaveBalance = AnnualLeaveBalance - @days WHERE EmployeeId = @emp",
                            conn, tx);
                        take.Parameters.AddWithValue("@days", days);
                        take.Parameters.AddWithValue("@emp", employeeId);
                        take.ExecuteNonQuery();
                    }

                    SqlCommand mark = new SqlCommand(
                        "UPDATE LeaveRequests SET Status = 'Approved', ReviewedByAdminId = @admin, " +
                        "ReviewedAt = GETDATE() WHERE LeaveRequestId = @id AND Status = 'Pending'", conn, tx);
                    mark.Parameters.AddWithValue("@admin", adminId);
                    mark.Parameters.AddWithValue("@id", leaveRequestId);
                    mark.ExecuteNonQuery();

                    tx.Commit();
                }
                catch (Exception)
                {
                    tx.Rollback();
                    message = "Could not approve the request. Nothing was saved.";
                    return false;
                }
            }

            message = "Leave approved and the balance was updated.";
            return true;
        }

        // The HR admin rejects a pending request. A reason is required.
        public static bool Reject(int leaveRequestId, int adminId, string reason, out string message)
        {
            message = "";

            if (reason.Trim() == "")
            {
                message = "Write a reason for rejecting this request.";
                return false;
            }

            if (adminId <= 0)
            {
                message = "Only an HR admin can reject leave.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE LeaveRequests SET Status = 'Rejected', ReviewedByAdminId = @admin, " +
                    "ReviewedAt = GETDATE(), ReviewNote = @note " +
                    "WHERE LeaveRequestId = @id AND Status = 'Pending'", conn);
                cmd.Parameters.AddWithValue("@admin", adminId);
                cmd.Parameters.AddWithValue("@note", reason.Trim());
                cmd.Parameters.AddWithValue("@id", leaveRequestId);

                // If no row changed, the request was already decided.
                if (cmd.ExecuteNonQuery() == 0)
                {
                    message = "This request has already been decided.";
                    return false;
                }
            }

            message = "Leave request rejected.";
            return true;
        }

        // The employee asks for leave. The request starts as Pending, and HR decides later.
        public static bool Submit(int employeeId, string leaveType, DateTime start, DateTime end,
            string reason, out string message)
        {
            message = "";

            if (reason.Trim() == "")
            {
                message = "Write a reason for the leave.";
                return false;
            }

            if (end < start)
            {
                message = "The end date cannot be before the start date.";
                return false;
            }

            if (start.Date < DateTime.Today)
            {
                message = "You cannot ask for leave in the past.";
                return false;
            }

            int days = BusinessRules.WorkingDays(start, end);
            if (days == 0)
            {
                message = "Those dates contain no working days.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                // Annual leave: the balance minus days already waiting for approval must cover this request.
                if (leaveType == "Annual")
                {
                    SqlCommand balanceQuery = new SqlCommand(
                        "SELECT AnnualLeaveBalance FROM Employees WHERE EmployeeId = @emp", conn);
                    balanceQuery.Parameters.AddWithValue("@emp", employeeId);
                    int annualBalance = (int)balanceQuery.ExecuteScalar();

                    SqlCommand pendingQuery = new SqlCommand(
                        "SELECT ISNULL(SUM(WorkingDays), 0) FROM LeaveRequests " +
                        "WHERE EmployeeId = @emp AND LeaveType = 'Annual' AND Status = 'Pending'", conn);
                    pendingQuery.Parameters.AddWithValue("@emp", employeeId);
                    int pendingDays = (int)pendingQuery.ExecuteScalar();

                    int available = annualBalance - pendingDays;
                    if (days > available)
                    {
                        message = "You do not have enough annual leave. Days available: " + available + ".";
                        return false;
                    }
                }

                // The dates must not overlap a pending or approved request.
                SqlCommand overlap = new SqlCommand(
                    "SELECT COUNT(*) FROM LeaveRequests WHERE EmployeeId = @emp " +
                    "AND Status IN ('Pending', 'Approved') AND StartDate <= @end AND EndDate >= @start", conn);
                overlap.Parameters.AddWithValue("@emp", employeeId);
                overlap.Parameters.AddWithValue("@start", start.Date);
                overlap.Parameters.AddWithValue("@end", end.Date);

                if ((int)overlap.ExecuteScalar() > 0)
                {
                    message = "These dates overlap another leave request.";
                    return false;
                }

                SqlCommand insert = new SqlCommand(
                    "INSERT INTO LeaveRequests (EmployeeId, LeaveType, StartDate, EndDate, WorkingDays, Reason, Status) " +
                    "VALUES (@emp, @type, @start, @end, @days, @reason, 'Pending')", conn);
                insert.Parameters.AddWithValue("@emp", employeeId);
                insert.Parameters.AddWithValue("@type", leaveType);
                insert.Parameters.AddWithValue("@start", start.Date);
                insert.Parameters.AddWithValue("@end", end.Date);
                insert.Parameters.AddWithValue("@days", days);
                insert.Parameters.AddWithValue("@reason", reason.Trim());
                insert.ExecuteNonQuery();
            }

            message = "Leave request sent. It is waiting for HR approval.";
            return true;
        }

        // The employee's own leave requests, newest first.
        public static DataTable GetMine(int employeeId)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT lr.LeaveRequestId, e.FirstName + ' ' + e.LastName AS Employee, lr.LeaveType, " +
                    "lr.StartDate, lr.EndDate, lr.WorkingDays, lr.Reason, lr.Status " +
                    "FROM LeaveRequests lr " +
                    "JOIN Employees e ON e.EmployeeId = lr.EmployeeId " +
                    "WHERE lr.EmployeeId = @emp " +
                    "ORDER BY lr.StartDate DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@emp", employeeId);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}