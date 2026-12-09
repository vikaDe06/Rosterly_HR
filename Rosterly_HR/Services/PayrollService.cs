using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Rosterly_HR.Data;
using Rosterly_HR.Models;

namespace Rosterly_HR.Services
{
    // Payroll rules and queries. A1 section 4.1.7 and the Run Payroll use case.
    public static class PayrollService
    {
        // Pays every active employee for one month. Anyone already paid that month is skipped.
        // Everything runs in one transaction, so a failure saves nothing.
        public static bool RunPayroll(int year, int month, out string message)
        {
            message = "";
            int created = 0;
            int skipped = 0;

            using (SqlConnection conn = Db.GetConnection())
            {
                // Step 1: read the active staff into a table first.
                // Filling the table closes its reader, so we can run more commands afterwards.
                DataTable staff = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT EmployeeId, MonthlySalary FROM Employees WHERE Status = 'Active'", conn);
                adapter.Fill(staff);

                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    foreach (DataRow row in staff.Rows)
                    {
                        int employeeId = (int)row["EmployeeId"];
                        decimal salary = (decimal)row["MonthlySalary"];

                        // Step 2: skip anyone who already has a payslip for this month.
                        SqlCommand check = new SqlCommand(
                            "SELECT COUNT(*) FROM PayrollRecords WHERE EmployeeId = @emp AND PayYear = @y AND PayMonth = @m",
                            conn, tx);
                        check.Parameters.AddWithValue("@emp", employeeId);
                        check.Parameters.AddWithValue("@y", year);
                        check.Parameters.AddWithValue("@m", month);

                        if ((int)check.ExecuteScalar() > 0)
                        {
                            skipped = skipped + 1;
                        }
                        else
                        {
                            // Step 3: work out the pay (A1 section 1.2 rules).
                            int lateMinutes;
                            double overtimeHours;
                            AttendanceService.GetMonthTotals(conn, tx, employeeId, year, month,
                                out lateMinutes, out overtimeHours);

                            decimal hourly = BusinessRules.HourlyRate(salary);
                            decimal overtimePay = Math.Round((decimal)overtimeHours * hourly * BusinessRules.OvertimeMultiplier, 2);
                            decimal lateDeduction = Math.Round(lateMinutes / 60m * hourly, 2);
                            decimal net = Math.Round(salary + overtimePay - lateDeduction, 2);

                            // Step 4: save the payslip.
                            SqlCommand insert = new SqlCommand(
                                "INSERT INTO PayrollRecords (EmployeeId, PayYear, PayMonth, BaseSalary, OvertimeHours, " +
                                "OvertimePay, LateMinutes, LateDeduction, NetSalary) " +
                                "VALUES (@emp, @y, @m, @base, @hours, @otpay, @late, @latepay, @net)", conn, tx);
                            insert.Parameters.AddWithValue("@emp", employeeId);
                            insert.Parameters.AddWithValue("@y", year);
                            insert.Parameters.AddWithValue("@m", month);
                            insert.Parameters.AddWithValue("@base", salary);
                            insert.Parameters.AddWithValue("@hours", (decimal)overtimeHours);
                            insert.Parameters.AddWithValue("@otpay", overtimePay);
                            insert.Parameters.AddWithValue("@late", lateMinutes);
                            insert.Parameters.AddWithValue("@latepay", lateDeduction);
                            insert.Parameters.AddWithValue("@net", net);
                            insert.ExecuteNonQuery();

                            created = created + 1;
                        }
                    }

                    tx.Commit();
                }
                catch (Exception)
                {
                    tx.Rollback();
                    message = "Payroll failed. Nothing was saved.";
                    return false;
                }
            }

            message = "Payroll done: " + created + " created, " + skipped + " already paid.";
            return true;
        }

        // The payroll list for one month. EmployeeId is included, so a grid click can find the employee.
        public static DataTable GetMonthGrid(int year, int month)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                string sql =
                    "SELECT e.EmployeeId, e.FirstName + ' ' + e.LastName AS Employee, " +
                    "p.BaseSalary, p.OvertimePay, p.LateDeduction, p.NetSalary " +
                    "FROM PayrollRecords p " +
                    "JOIN Employees e ON e.EmployeeId = p.EmployeeId " +
                    "WHERE p.PayYear = @y AND p.PayMonth = @m " +
                    "ORDER BY e.FirstName";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@y", year);
                adapter.SelectCommand.Parameters.AddWithValue("@m", month);

                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // One employee's payslip for one month. Returns null if they have not been paid for that month.
        public static PayrollRecord GetPayslip(int employeeId, int year, int month)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT PayrollRecordId, EmployeeId, PayYear, PayMonth, BaseSalary, OvertimeHours, " +
                    "OvertimePay, LateMinutes, LateDeduction, NetSalary " +
                    "FROM PayrollRecords WHERE EmployeeId = @emp AND PayYear = @y AND PayMonth = @m", conn);
                cmd.Parameters.AddWithValue("@emp", employeeId);
                cmd.Parameters.AddWithValue("@y", year);
                cmd.Parameters.AddWithValue("@m", month);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    PayrollRecord slip = new PayrollRecord();
                    slip.PayrollRecordId = reader.GetInt32(0);
                    slip.EmployeeId = reader.GetInt32(1);
                    slip.PayYear = reader.GetInt32(2);
                    slip.PayMonth = reader.GetInt32(3);
                    slip.BaseSalary = reader.GetDecimal(4);
                    slip.OvertimeHours = reader.GetDecimal(5);
                    slip.OvertimePay = reader.GetDecimal(6);
                    slip.LateMinutes = reader.GetInt32(7);
                    slip.LateDeduction = reader.GetDecimal(8);
                    slip.NetSalary = reader.GetDecimal(9);
                    return slip;
                }
            }
        }
    }
}