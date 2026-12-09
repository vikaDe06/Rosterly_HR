using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;
using Rosterly_HR.Models;

namespace Rosterly_HR.Services
{
    
    public static class AttendanceService
    {
        
        public static DataTable GetHistory(int employeeId, int year, int month)
        {
            DateTime from = new DateTime(year, month, 1);
            DateTime to = from.AddMonths(1);

            DataTable result = new DataTable();
            result.Columns.Add("Employee", typeof(string));
            result.Columns.Add("Date", typeof(string));
            result.Columns.Add("Shift start", typeof(string));
            result.Columns.Add("Check-in", typeof(string));
            result.Columns.Add("Check-out", typeof(string));
            result.Columns.Add("Hours worked", typeof(string));
            result.Columns.Add("Late (min)", typeof(string));
            result.Columns.Add("Overtime (h)", typeof(string));

            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT e.FirstName + ' ' + e.LastName AS FullName, a.WorkDate, a.CheckInTime, a.CheckOutTime " +
                    "FROM Attendance a " +
                    "JOIN Employees e ON e.EmployeeId = a.EmployeeId " +
                    "WHERE a.WorkDate >= @from AND a.WorkDate < @to " +
                    "AND (@emp = 0 OR a.EmployeeId = @emp) " +
                    "ORDER BY a.WorkDate DESC, e.FirstName";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                cmd.Parameters.AddWithValue("@emp", employeeId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader.GetString(0);
                        DateTime workDate = reader.GetDateTime(1);
                        TimeSpan checkIn = (TimeSpan)reader.GetValue(2);

                        string checkOutText = "";
                        string hoursText = "";
                        string overtimeText = "0.00";

                        // If the employee has not checked out yet, these stay blank.
                        if (!reader.IsDBNull(3))
                        {
                            TimeSpan checkOut = (TimeSpan)reader.GetValue(3);
                            checkOutText = checkOut.ToString(@"hh\:mm");
                            hoursText = (checkOut - checkIn).TotalHours.ToString("0.00");
                            overtimeText = BusinessRules.OvertimeHours(checkIn, checkOut).ToString("0.00");
                        }

                        result.Rows.Add(
                            name,
                            workDate.ToString("dd/MM/yyyy"),
                            BusinessRules.ShiftStart.ToString(@"hh\:mm"),
                            checkIn.ToString(@"hh\:mm"),
                            checkOutText,
                            hoursText,
                            BusinessRules.LateMinutes(checkIn).ToString(),
                            overtimeText);
                    }
                }
            }

            return result;
        }

        // Adds up the late minutes and overtime hours for one employee in one month.
        // Payroll passes in its own connection and transaction, so the whole run is saved together.
        public static void GetMonthTotals(SqlConnection conn, SqlTransaction tx, int employeeId,
            int year, int month, out int lateMinutes, out double overtimeHours)
        {
            lateMinutes = 0;
            overtimeHours = 0;

            DateTime from = new DateTime(year, month, 1);
            DateTime to = from.AddMonths(1);

            SqlCommand cmd = new SqlCommand(
                "SELECT CheckInTime, CheckOutTime FROM Attendance " +
                "WHERE EmployeeId = @emp AND WorkDate >= @from AND WorkDate < @to", conn, tx);
            cmd.Parameters.AddWithValue("@emp", employeeId);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    TimeSpan checkIn = (TimeSpan)reader.GetValue(0);
                    lateMinutes = lateMinutes + BusinessRules.LateMinutes(checkIn);

                    if (!reader.IsDBNull(1))
                    {
                        TimeSpan checkOut = (TimeSpan)reader.GetValue(1);
                        overtimeHours = overtimeHours + BusinessRules.OvertimeHours(checkIn, checkOut);
                    }
                }
            }
        }

        // Today's attendance row for one employee, or null if they have not checked in.
        public static Attendance GetToday(int employeeId, DateTime day)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT AttendanceId, EmployeeId, WorkDate, CheckInTime, CheckOutTime " +
                    "FROM Attendance WHERE EmployeeId = @emp AND WorkDate = @day", conn);
                cmd.Parameters.AddWithValue("@emp", employeeId);
                cmd.Parameters.AddWithValue("@day", day.Date);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Attendance record = new Attendance();
                    record.AttendanceId = reader.GetInt32(0);
                    record.EmployeeId = reader.GetInt32(1);
                    record.WorkDate = reader.GetDateTime(2);
                    record.CheckInTime = (TimeSpan)reader.GetValue(3);
                    if (!reader.IsDBNull(4))
                    {
                        record.CheckOutTime = (TimeSpan)reader.GetValue(4);
                    }
                    return record;
                }
            }
        }

        // Records the start of the working day. Only one check-in per day.
        public static bool CheckIn(int employeeId, DateTime now, out string message)
        {
            message = "";

            if (GetToday(employeeId, now) != null)
            {
                message = "You have already checked in today.";
                return false;
            }

            // Keep hours and minutes only, so seconds do not change the late count.
            TimeSpan time = new TimeSpan(now.Hour, now.Minute, 0);

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Attendance (EmployeeId, WorkDate, CheckInTime) VALUES (@emp, @day, @time)", conn);
                cmd.Parameters.AddWithValue("@emp", employeeId);
                cmd.Parameters.AddWithValue("@day", now.Date);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.ExecuteNonQuery();
            }

            int late = BusinessRules.LateMinutes(time);
            if (late > 0)
            {
                message = "Checked in. You are " + late + " minute(s) late.";
            }
            else
            {
                message = "Checked in.";
            }
            return true;
        }

        // Records the end of the working day. Needs a check-in first, and only one check-out.
        public static bool CheckOut(int employeeId, DateTime now, out string message)
        {
            message = "";

            Attendance today = GetToday(employeeId, now);
            if (today == null)
            {
                message = "Check in first.";
                return false;
            }

            if (today.CheckOutTime != null)
            {
                message = "You have already checked out today.";
                return false;
            }

            TimeSpan outTime = new TimeSpan(now.Hour, now.Minute, 0);
            if (outTime <= today.CheckInTime)
            {
                message = "Check-out must be after check-in.";
                return false;
            }

            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Attendance SET CheckOutTime = @out WHERE EmployeeId = @emp AND WorkDate = @day", conn);
                cmd.Parameters.AddWithValue("@out", outTime);
                cmd.Parameters.AddWithValue("@emp", employeeId);
                cmd.Parameters.AddWithValue("@day", now.Date);
                cmd.ExecuteNonQuery();
            }

            double overtime = BusinessRules.OvertimeHours(today.CheckInTime, outTime);
            message = "Checked out. Overtime today: " + overtime.ToString("0.00") + " hour(s).";
            return true;
        }
    }
}