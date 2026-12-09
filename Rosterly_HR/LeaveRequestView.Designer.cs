using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class LeaveRequestView
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvLeaveRequests;
        private Panel pnlEntry;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblLeaveType;
        private ComboBox cboLeaveType;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblReason;
        private TextBox txtReason;
        private Button btnSubmit;
        private Button btnClear;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvLeaveRequests = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblLeaveType = new Label();
            this.cboLeaveType = new ComboBox();
            this.lblStartDate = new Label();
            this.dtpStartDate = new DateTimePicker();
            this.lblEndDate = new Label();
            this.dtpEndDate = new DateTimePicker();
            this.lblReason = new Label();
            this.txtReason = new TextBox();
            this.btnSubmit = new Button();
            this.btnClear = new Button();
            this.btnDelete = new Button();

            // UserControl
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Size = new Size(842, 560);

            // Row 1
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new Point(16, 14);
            this.lblEmployee.Text = "Employee";
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboEmployee.Items.AddRange(new object[] { "Amina Al Mansoori", "Rashid Khan", "Priya Nair", "Omar Saeed", "Layla Ibrahim" });
            this.cboEmployee.Location = new Point(16, 34);
            this.cboEmployee.Size = new Size(260, 28);

            this.lblLeaveType.AutoSize = true;
            this.lblLeaveType.Location = new Point(290, 14);
            this.lblLeaveType.Text = "Leave type";
            this.cboLeaveType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLeaveType.Items.AddRange(new object[] { "Annual", "Sick", "Unpaid", "Emergency" });
            this.cboLeaveType.Location = new Point(290, 34);
            this.cboLeaveType.Size = new Size(260, 28);

            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new Point(564, 14);
            this.lblStartDate.Text = "Start date";
            this.dtpStartDate.Format = DateTimePickerFormat.Custom;
            this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
            this.dtpStartDate.Location = new Point(564, 34);
            this.dtpStartDate.Size = new Size(260, 28);

            // Row 2
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new Point(16, 72);
            this.lblEndDate.Text = "End date";
            this.dtpEndDate.Format = DateTimePickerFormat.Custom;
            this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
            this.dtpEndDate.Location = new Point(16, 92);
            this.dtpEndDate.Size = new Size(260, 28);

            this.lblReason.AutoSize = true;
            this.lblReason.Location = new Point(290, 72);
            this.lblReason.Text = "Reason";
            this.txtReason.Location = new Point(290, 92);
            this.txtReason.Size = new Size(534, 28);

            // Buttons
            this.btnSubmit.BackColor = Color.FromArgb(0, 150, 136);
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.Location = new Point(16, 140);
            this.btnSubmit.Size = new Size(120, 34);
            this.btnSubmit.Text = "Submit";

            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(146, 140);
            this.btnClear.Size = new Size(120, 34);
            this.btnClear.Text = "Clear";

            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Location = new Point(276, 140);
            this.btnDelete.Size = new Size(120, 34);
            this.btnDelete.Text = "Delete";

            // Input panel (top)
            this.pnlEntry.BackColor = Color.White;
            this.pnlEntry.Controls.Add(this.lblEmployee);
            this.pnlEntry.Controls.Add(this.cboEmployee);
            this.pnlEntry.Controls.Add(this.lblLeaveType);
            this.pnlEntry.Controls.Add(this.cboLeaveType);
            this.pnlEntry.Controls.Add(this.lblStartDate);
            this.pnlEntry.Controls.Add(this.dtpStartDate);
            this.pnlEntry.Controls.Add(this.lblEndDate);
            this.pnlEntry.Controls.Add(this.dtpEndDate);
            this.pnlEntry.Controls.Add(this.lblReason);
            this.pnlEntry.Controls.Add(this.txtReason);
            this.pnlEntry.Controls.Add(this.btnSubmit);
            this.pnlEntry.Controls.Add(this.btnClear);
            this.pnlEntry.Controls.Add(this.btnDelete);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Size = new Size(842, 190);

            // Grid (fills the rest)
            this.dgvLeaveRequests.AllowUserToAddRows = false;
            this.dgvLeaveRequests.AllowUserToDeleteRows = false;
            this.dgvLeaveRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLeaveRequests.BackgroundColor = Color.White;
            this.dgvLeaveRequests.BorderStyle = BorderStyle.None;
            this.dgvLeaveRequests.ColumnHeadersHeight = 34;
            this.dgvLeaveRequests.Dock = DockStyle.Fill;
            this.dgvLeaveRequests.MultiSelect = false;
            this.dgvLeaveRequests.ReadOnly = true;
            this.dgvLeaveRequests.RowHeadersVisible = false;
            this.dgvLeaveRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLeaveRequests.Columns.Add("Id", "Request ID");
            this.dgvLeaveRequests.Columns.Add("Employee", "Employee");
            this.dgvLeaveRequests.Columns.Add("Type", "Leave type");
            this.dgvLeaveRequests.Columns.Add("Start", "Start date");
            this.dgvLeaveRequests.Columns.Add("End", "End date");
            this.dgvLeaveRequests.Columns.Add("Days", "Working days");
            this.dgvLeaveRequests.Columns.Add("Status", "Status");

            this.Controls.Add(this.dgvLeaveRequests);
            this.Controls.Add(this.pnlEntry);
            //this.ApplyEmployeeState();
        }
        // Employee state for the leave request screen (screenshot only)
        private void ApplyEmployeeState()
        {
            btnDelete.Visible = false;

            cboEmployee.Items.Clear();
            cboEmployee.Items.Add("Priya Nair");
            cboEmployee.SelectedIndex = 0;
            cboEmployee.Enabled = false;

            cboLeaveType.Items.Clear();
            cboLeaveType.Items.Add("Annual");
            cboLeaveType.Items.Add("Sick");
            cboLeaveType.Items.Add("Unpaid");
            cboLeaveType.Items.Add("Emergency");
            cboLeaveType.SelectedIndex = 0;

            dtpStartDate.Value = new DateTime(2026, 12, 7);
            dtpEndDate.Value = new DateTime(2026, 12, 8);

            // Shorten the reason box to make room for working days
            txtReason.Clear();
            txtReason.Size = new Size(260, 28);

            Label lblDays = new Label { Text = "Working days (weekends excluded)", Location = new Point(564, 72), AutoSize = true };
            TextBox txtDays = new TextBox { Text = "2", Location = new Point(564, 92), Size = new Size(260, 28), ReadOnly = true };

            Label lblBalance = new Label { Text = "Annual leave left", Location = new Point(16, 130), AutoSize = true };
            TextBox txtBalance = new TextBox { Text = "28 of 30 days", Location = new Point(16, 150), Size = new Size(260, 28), ReadOnly = true };

            pnlEntry.Controls.Add(lblDays);
            pnlEntry.Controls.Add(txtDays);
            pnlEntry.Controls.Add(lblBalance);
            pnlEntry.Controls.Add(txtBalance);

            // Move the buttons down to make room for the new row
            btnSubmit.Location = new Point(16, 196);
            btnClear.Location = new Point(146, 196);
            pnlEntry.Size = new Size(842, 240);

            // Grid: Priya's requests only
            dgvLeaveRequests.Columns["Employee"].Visible = false;
            dgvLeaveRequests.Rows.Clear();
            dgvLeaveRequests.Rows.Add("LR-001", "Priya Nair", "Annual", "30/11/2026", "02/12/2026", 3, "Pending");
            dgvLeaveRequests.Rows.Add("LR-002", "Priya Nair", "Annual", "23/11/2026", "27/11/2026", 5, "Pending");
            dgvLeaveRequests.Rows.Add("LR-006", "Priya Nair", "Annual", "02/11/2026", "03/11/2026", 2, "Approved");
        }
    }
}