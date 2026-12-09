using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Services;
using System.Drawing;
using Rosterly_HR.Models;

namespace Rosterly_HR
{
    // The HR leave list (A1 section 6.3.3). HR only displays requests.
    // Employees use the same screen with the form visible. That comes in Part 3.
    public partial class LeaveRequestView : UserControl
    {
        public LeaveRequestView()
        {
            InitializeComponent();

            // Employees use this screen to submit leave. HR only sees the list.
            if (!Session.IsAdmin())
            {
                SetupEmployeeMode();
                return;
            }

            // The form at the top is for employees to submit leave, so HR does not see it.
            pnlEntry.Visible = false;

            RefreshGrid();
        }

        // Fills the grid with every request, newest first.
        // The columns are: request ID, employee, leave type, start, end, working days, status.
        private void RefreshGrid()
        {
            DataTable table = LeaveService.GetByStatus("All");

            dgvLeaveRequests.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                int id = (int)row["LeaveRequestId"];
                DateTime start = Convert.ToDateTime(row["StartDate"]);
                DateTime end = Convert.ToDateTime(row["EndDate"]);

                int rowIndex = dgvLeaveRequests.Rows.Add(
                    "LR-" + id.ToString("000"),
                    row["Employee"],
                    row["LeaveType"],
                    start.ToString("dd/MM/yyyy"),
                    end.ToString("dd/MM/yyyy"),
                    row["WorkingDays"],
                    row["Status"]);

                dgvLeaveRequests.Rows[rowIndex].Tag = id;
            }
        }

        // Employee mode: the logged-in employee's id and the two extra boxes from the design.
        private int myId;
        private TextBox workingDaysBox;
        private TextBox annualLeftBox;

        // Employee view: submit leave and see own requests (A1 section 6.4.2).
        private void SetupEmployeeMode()
        {
            myId = Session.CurrentUser.EmployeeId ?? 0;
            pnlEntry.Visible = true;
            btnDelete.Visible = false;

            // The employee is fixed to the logged-in person.
            Employee me = EmployeeService.GetById(myId);
            if (me == null)
            {
                MessageBox.Show("Your employee record was not found.", "ROSTERLY");
                return;
            }

            cboEmployee.Items.Clear();
            cboEmployee.Items.Add(me.FirstName + " " + me.LastName);
            cboEmployee.SelectedIndex = 0;
            cboEmployee.Enabled = false;

            cboLeaveType.Items.Clear();
            cboLeaveType.Items.Add("Annual");
            cboLeaveType.Items.Add("Sick");
            cboLeaveType.Items.Add("Unpaid");
            cboLeaveType.Items.Add("Emergency");
            cboLeaveType.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            txtReason.Size = new Size(260, 28);

            // Working days box (read only).
            Label lblDays = new Label();
            lblDays.Text = "Working days (weekends excluded)";
            lblDays.Location = new Point(564, 72);
            lblDays.AutoSize = true;
            pnlEntry.Controls.Add(lblDays);

            workingDaysBox = new TextBox();
            workingDaysBox.Location = new Point(564, 92);
            workingDaysBox.Size = new Size(260, 28);
            workingDaysBox.ReadOnly = true;
            pnlEntry.Controls.Add(workingDaysBox);

            // Annual leave left box (read only).
            Label lblBalance = new Label();
            lblBalance.Text = "Annual leave left";
            lblBalance.Location = new Point(16, 130);
            lblBalance.AutoSize = true;
            pnlEntry.Controls.Add(lblBalance);

            annualLeftBox = new TextBox();
            annualLeftBox.Location = new Point(16, 150);
            annualLeftBox.Size = new Size(260, 28);
            annualLeftBox.ReadOnly = true;
            pnlEntry.Controls.Add(annualLeftBox);

            // Move the buttons below the new boxes, as in the design.
            btnSubmit.Location = new Point(16, 196);
            btnClear.Location = new Point(146, 196);
            pnlEntry.Size = new Size(842, 240);

            // Hide the Employee column, because the employee is always the same person.
            dgvLeaveRequests.Columns["Employee"].Visible = false;

            // Connect the buttons and the date boxes.
            dtpStartDate.ValueChanged += dtpDates_ValueChanged;
            dtpEndDate.ValueChanged += dtpDates_ValueChanged;
            btnSubmit.Click += btnSubmit_Click;
            btnClear.Click += btnClearRequest_Click;

            annualLeftBox.Text = me.AnnualLeaveBalance + " of " + BusinessRules.AnnualLeaveDays + " days";
            UpdateWorkingDays();
            RefreshMyRequests();
        }

        // Recalculates the working days when a date changes.
        private void dtpDates_ValueChanged(object sender, EventArgs e)
        {
            UpdateWorkingDays();
        }

        private void UpdateWorkingDays()
        {
            int days = BusinessRules.WorkingDays(dtpStartDate.Value, dtpEndDate.Value);
            workingDaysBox.Text = days.ToString();
        }

        // Sends the leave request. The service checks the balance, dates and overlaps.
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string leaveType = cboLeaveType.SelectedItem.ToString();
            string message;

            bool ok = LeaveService.Submit(myId, leaveType, dtpStartDate.Value, dtpEndDate.Value, txtReason.Text, out message);
            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                txtReason.Clear();
                RefreshMyRequests();

                Employee me = EmployeeService.GetById(myId);
                if (me != null)
                {
                    annualLeftBox.Text = me.AnnualLeaveBalance + " of " + BusinessRules.AnnualLeaveDays + " days";
                }
            }
        }

        // Clears the form back to today's dates.
        private void btnClearRequest_Click(object sender, EventArgs e)
        {
            txtReason.Clear();
            cboLeaveType.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
        }

        // Fills the grid with this employee's requests.
        private void RefreshMyRequests()
        {
            DataTable table = LeaveService.GetMine(myId);

            dgvLeaveRequests.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                int id = (int)row["LeaveRequestId"];
                int rowIndex = dgvLeaveRequests.Rows.Add(
                    "LR-" + id.ToString("000"),
                    row["Employee"],
                    row["LeaveType"],
                    Convert.ToDateTime(row["StartDate"]).ToString("dd/MM/yyyy"),
                    Convert.ToDateTime(row["EndDate"]).ToString("dd/MM/yyyy"),
                    row["WorkingDays"],
                    row["Status"]);

                dgvLeaveRequests.Rows[rowIndex].Tag = id;
            }
        }
    }
}