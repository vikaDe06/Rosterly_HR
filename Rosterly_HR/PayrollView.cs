using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Models;
using Rosterly_HR.Services;

namespace Rosterly_HR
{
    // The HR Payroll screen (A1 section 6.3.6).
    public partial class PayrollView : UserControl
    {
        public PayrollView()
        {
            InitializeComponent();

            // Employees see only their own pay.
            if (!Session.IsAdmin())
            {
                SetupEmployeeMode();
                return;
            }
            // The Designer has sample rows. Remove them.
            dgvPayroll.Rows.Clear();

            // The summary boxes only show results. Nobody types in them.
            txtHourlyRate.ReadOnly = true;
            txtBasePay.ReadOnly = true;
            txtOvertimePay.ReadOnly = true;
            txtLateDeductions.ReadOnly = true;
            txtLate.ReadOnly = true;

            FillMonthsAndYears();
            LoadEmployees();

            btnRunPayroll.Click += btnRunPayroll_Click;
            btnGeneratePayslip.Click += btnGeneratePayslip_Click;
            dgvPayroll.CellClick += dgvPayroll_CellClick;
            cboMonth.SelectedIndexChanged += cboMonthOrYear_Changed;
            cboYear.SelectedIndexChanged += cboMonthOrYear_Changed;
            cboEmployee.SelectedIndexChanged += cboEmployee_SelectedIndexChanged;

            RefreshGrid();
            UpdateBoxes();
        }

        // Fills the month and year drop-downs. The month is set to last month, which is usual for payroll.
        private void FillMonthsAndYears()
        {
            cboMonth.Items.Clear();
            for (int m = 1; m <= 12; m++)
            {
                cboMonth.Items.Add(m);
            }

            cboYear.Items.Clear();
            for (int y = DateTime.Today.Year - 1; y <= DateTime.Today.Year + 1; y++)
            {
                cboYear.Items.Add(y);
            }

            DateTime lastMonth = DateTime.Today.AddMonths(-1);
            cboMonth.SelectedItem = lastMonth.Month;
            cboYear.SelectedItem = lastMonth.Year;
        }

        // Fills the employee drop-down with the active employees.
        private void LoadEmployees()
        {
            cboEmployee.DataSource = null;
            cboEmployee.Items.Clear();
            cboEmployee.DataSource = EmployeeService.GetActiveEmployees();
            cboEmployee.DisplayMember = "FullName";
            cboEmployee.ValueMember = "EmployeeId";
            cboEmployee.SelectedIndex = -1;
        }

        // Fills the grid with everyone's pay for the chosen month.
        private void RefreshGrid()
        {
            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            DataTable table = PayrollService.GetMonthGrid(year, month);

            dgvPayroll.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                int rowIndex = dgvPayroll.Rows.Add(
                    row["Employee"],
                    Money(row["BaseSalary"]),
                    Money(row["OvertimePay"]),
                    Money(row["LateDeduction"]),
                    Money(row["NetSalary"]),
                    "Ready");

                dgvPayroll.Rows[rowIndex].Tag = Convert.ToInt32(row["EmployeeId"]);
            }
        }

        // Fills the summary boxes for the chosen employee and month.
        private void UpdateBoxes()
        {
            txtHourlyRate.Clear();
            txtBasePay.Clear();
            txtOvertimePay.Clear();
            txtLateDeductions.Clear();
            txtLate.Clear();

            if (cboEmployee.SelectedIndex < 0 || cboMonth.SelectedItem == null || cboYear.SelectedItem == null)
            {
                return;
            }

            int employeeId = (int)cboEmployee.SelectedValue;
            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            Employee emp = EmployeeService.GetById(employeeId);
            if (emp != null)
            {
                txtHourlyRate.Text = BusinessRules.HourlyRate(emp.MonthlySalary).ToString("N2");
            }

            PayrollRecord slip = PayrollService.GetPayslip(employeeId, year, month);
            if (slip == null)
            {
                return;
            }

            txtBasePay.Text = slip.BaseSalary.ToString("N2");
            txtOvertimePay.Text = slip.OvertimePay.ToString("N2");
            txtLateDeductions.Text = slip.LateDeduction.ToString("N2");
            txtLate.Text = slip.LateMinutes.ToString();
        }

        // Changing the month or year reloads the list and the boxes.
        private void cboMonthOrYear_Changed(object sender, EventArgs e)
        {
            RefreshGrid();
            UpdateBoxes();
        }

        private void cboEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBoxes();
        }

        // Clicking a row chooses that employee in the drop-down.
        private void dgvPayroll_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int employeeId = (int)dgvPayroll.Rows[e.RowIndex].Tag;
            SelectEmployee(employeeId);
            UpdateBoxes();
        }

        private void SelectEmployee(int employeeId)
        {
            for (int i = 0; i < cboEmployee.Items.Count; i++)
            {
                DataRowView item = (DataRowView)cboEmployee.Items[i];
                if ((int)item["EmployeeId"] == employeeId)
                {
                    cboEmployee.SelectedIndex = i;
                    return;
                }
            }
        }

        // Runs pay for the chosen month. Anyone already paid is skipped.
        private void btnRunPayroll_Click(object sender, EventArgs e)
        {
            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            string message;
            PayrollService.RunPayroll(year, month, out message);
            MessageBox.Show(message, "ROSTERLY");

            RefreshGrid();
            UpdateBoxes();
        }

        // Shows one employee's payslip as a message box. There is no PDF, because A1 lists PDF payslips as future work.
        private void btnGeneratePayslip_Click(object sender, EventArgs e)
        {
            if (cboEmployee.SelectedIndex < 0)
            {
                MessageBox.Show("Choose an employee first.", "ROSTERLY");
                return;
            }

            int employeeId = (int)cboEmployee.SelectedValue;
            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            PayrollRecord slip = PayrollService.GetPayslip(employeeId, year, month);
            if (slip == null)
            {
                MessageBox.Show("There is no payslip for this month yet. Run payroll first.", "ROSTERLY");
                return;
            }

            string text =
                "Employee: " + cboEmployee.Text + Environment.NewLine +
                "Base pay: " + slip.BaseSalary.ToString("N2") + " AED" + Environment.NewLine +
                "Overtime pay: " + slip.OvertimePay.ToString("N2") + " AED" + Environment.NewLine +
                "Late deduction: " + slip.LateDeduction.ToString("N2") + " AED" + Environment.NewLine +
                "Net pay: " + slip.NetSalary.ToString("N2") + " AED";

            MessageBox.Show(text, "Payslip");
        }

        // Formats a money value with two decimal places.
        private static string Money(object value)
        {
            return Convert.ToDecimal(value).ToString("N2");
        }

        // The logged-in employee's id.
        private int myId;

        // Employee view: own pay for one month (A1 section 6.4.4).
        private void SetupEmployeeMode()
        {
            myId = Session.CurrentUser.EmployeeId ?? 0;

            // Employees do not run payroll, and they do not need the payslip column.
            btnRunPayroll.Visible = false;
            btnGeneratePayslip.Visible = false;
            cboEmployee.Visible = false;
            colPayslip.Visible = false;

            // The top-right box shows the hourly rate, as in the design.
            lblEmployee.Text = "Hourly rate (AED)";
            txtHourlyRate.Visible = true;

            txtHourlyRate.ReadOnly = true;
            txtBasePay.ReadOnly = true;
            txtOvertimePay.ReadOnly = true;
            txtLateDeductions.ReadOnly = true;
            txtLate.ReadOnly = true;

            FillMonthsAndYears();

            // Changing the month or year reloads only this employee's pay.
            cboMonth.SelectedIndexChanged += myMonthOrYearChanged;
            cboYear.SelectedIndexChanged += myMonthOrYearChanged;

            RefreshMyPay();
        }

        private void myMonthOrYearChanged(object sender, EventArgs e)
        {
            RefreshMyPay();
        }

        // Fills the grid row and the summary boxes for this employee and the chosen month.
        private void RefreshMyPay()
        {
            int month = (int)cboMonth.SelectedItem;
            int year = (int)cboYear.SelectedItem;

            // Show only this employee's row from the month's list.
            dgvPayroll.Rows.Clear();
            DataTable table = PayrollService.GetMonthGrid(year, month);
            foreach (DataRow row in table.Rows)
            {
                if (Convert.ToInt32(row["EmployeeId"]) == myId)
                {
                    dgvPayroll.Rows.Add(
                        row["Employee"],
                        Money(row["BaseSalary"]),
                        Money(row["OvertimePay"]),
                        Money(row["LateDeduction"]),
                        Money(row["NetSalary"]),
                        "Ready");
                }
            }

            // The hourly rate comes from the employee's salary.
            Employee me = EmployeeService.GetById(myId);
            if (me != null)
            {
                txtHourlyRate.Text = BusinessRules.HourlyRate(me.MonthlySalary).ToString("N2");
            }

            // The summary boxes. Empty when the month has not been paid yet.
            PayrollRecord slip = PayrollService.GetPayslip(myId, year, month);
            if (slip == null)
            {
                txtBasePay.Clear();
                txtOvertimePay.Clear();
                txtLateDeductions.Clear();
                txtLate.Clear();
                return;
            }

            txtBasePay.Text = slip.BaseSalary.ToString("N2");
            txtOvertimePay.Text = slip.OvertimePay.ToString("N2");
            txtLateDeductions.Text = slip.LateDeduction.ToString("N2");
            txtLate.Text = slip.LateMinutes.ToString();
        }
    }
}