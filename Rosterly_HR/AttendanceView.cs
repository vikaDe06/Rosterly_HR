using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Services;
using System.Drawing;
using Rosterly_HR.Models;

namespace Rosterly_HR
{
    // The HR Attendance screen (A1 section 6.3.5). HR only displays records.
    public partial class AttendanceView : UserControl
    {
        public AttendanceView()
        {
            InitializeComponent();

            // Employees check in and out. HR only sees the list.
            if (!Session.IsAdmin())
            {
                SetupEmployeeMode();
                return;
            }

            // The check-in fields belong to employees, so HR does not see them.
            lblShiftStart.Visible = false;
            cboShiftStart.Visible = false;
            lblCheckIn.Visible = false;
            dtpCheckIn.Visible = false;
            lblCheckOut.Visible = false;
            dtpCheckOut.Visible = false;
            lblLateMinutes.Visible = false;
            txtLateMinutes.Visible = false;
            btnDelete.Visible = false;

            // The top panel now filters the list: one employee or everyone, and one month.
            btnSave.Text = "Show";
            btnClear.Text = "Clear";
            btnSave.Click += btnShow_Click;
            btnClear.Click += btnClearFilter_Click;

            LoadEmployees();
            dtpDate.Value = DateTime.Today;
            RefreshGrid();
        }

        // Fills the employee drop-down. The first row is "All employees" (id 0).
        private void LoadEmployees()
        {
            cboEmployee.DataSource = null;
            cboEmployee.Items.Clear();
            cboEmployee.DataSource = EmployeeService.GetEmployeeChoices();
            cboEmployee.DisplayMember = "FullName";
            cboEmployee.ValueMember = "EmployeeId";
            cboEmployee.SelectedIndex = 0;
        }

        // Fills the grid for the chosen employee and month.
        private void RefreshGrid()
        {
            int employeeId = (int)cboEmployee.SelectedValue;
            int year = dtpDate.Value.Year;
            int month = dtpDate.Value.Month;

            DataTable table = AttendanceService.GetHistory(employeeId, year, month);

            dgvAttendance.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                dgvAttendance.Rows.Add(
                    row["Employee"],
                    row["Date"],
                    row["Shift start"],
                    row["Check-in"],
                    row["Check-out"],
                    row["Hours worked"],
                    row["Late (min)"],
                    row["Overtime (h)"]);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cboEmployee.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            RefreshGrid();
        }

        // The logged-in employee's id.
        private int myId;

        // Employee view: check in, check out, and own history (A1 section 6.4.3).
        private void SetupEmployeeMode()
        {
            myId = Session.CurrentUser.EmployeeId ?? 0;

            // Hide the HR filter controls. The status line shows instead.
            cboEmployee.Visible = false;
            lblDate.Visible = false;
            dtpDate.Visible = false;
            lblShiftStart.Visible = false;
            cboShiftStart.Visible = false;
            btnDelete.Visible = false;

            lblEmployee.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmployee.Size = new Size(500, 20);

            // Times are shown but cannot be typed in.
            dtpCheckIn.Enabled = false;
            dtpCheckOut.Enabled = false;
            txtLateMinutes.ReadOnly = true;
            lblLateMinutes.Text = "Late minutes (calculated)";

            // Save becomes Check in, and Clear becomes Check out.
            btnSave.Text = "Check in";
            btnClear.Text = "Check out";
            btnSave.Click += btnCheckIn_Click;
            btnClear.Click += btnCheckOut_Click;

            // The grid shows this employee's history only.
            dgvAttendance.Columns["Employee"].Visible = false;
            dgvAttendance.Columns["Shift"].Visible = false;

            RefreshToday();
            RefreshHistory();
        }

        // Updates the status line, the times, and the buttons for today.
        private void RefreshToday()
        {
            Attendance today = AttendanceService.GetToday(myId, DateTime.Today);

            if (today == null)
            {
                lblEmployee.Text = "Not checked in yet";
                dtpCheckIn.Value = DateTime.Now;
                dtpCheckOut.Value = DateTime.Now;
                txtLateMinutes.Text = "";
                btnSave.Enabled = true;
                btnClear.Enabled = false;
                return;
            }

            dtpCheckIn.Value = DateTime.Today.Add(today.CheckInTime);
            txtLateMinutes.Text = BusinessRules.LateMinutes(today.CheckInTime).ToString();

            if (today.CheckOutTime == null)
            {
                lblEmployee.Text = "Checked in at " + today.CheckInTime.ToString(@"hh\:mm");
                dtpCheckOut.Value = dtpCheckIn.Value;
                btnSave.Enabled = false;
                btnClear.Enabled = true;
            }
            else
            {
                lblEmployee.Text = "Checked out at " + today.CheckOutTime.Value.ToString(@"hh\:mm");
                dtpCheckOut.Value = DateTime.Today.Add(today.CheckOutTime.Value);
                btnSave.Enabled = false;
                btnClear.Enabled = false;
            }
        }

        // Fills the grid with this employee's attendance for the current month.
        private void RefreshHistory()
        {
            DataTable table = AttendanceService.GetHistory(myId, DateTime.Today.Year, DateTime.Today.Month);

            dgvAttendance.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                dgvAttendance.Rows.Add(
                    row["Employee"],
                    row["Date"],
                    row["Shift start"],
                    row["Check-in"],
                    row["Check-out"],
                    row["Hours worked"],
                    row["Late (min)"],
                    row["Overtime (h)"]);
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            string message;
            AttendanceService.CheckIn(myId, DateTime.Now, out message);
            MessageBox.Show(message, "ROSTERLY");

            RefreshToday();
            RefreshHistory();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            string message;
            AttendanceService.CheckOut(myId, DateTime.Now, out message);
            MessageBox.Show(message, "ROSTERLY");

            RefreshToday();
            RefreshHistory();
        }
    }
}