using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class AttendanceView
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvAttendance;
        private Panel pnlEntry;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblShiftStart;
        private ComboBox cboShiftStart;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblLateMinutes;
        private TextBox txtLateMinutes;
        private Button btnSave;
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
            this.dgvAttendance = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblDate = new Label();
            this.dtpDate = new DateTimePicker();
            this.lblShiftStart = new Label();
            this.cboShiftStart = new ComboBox();
            this.lblCheckIn = new Label();
            this.dtpCheckIn = new DateTimePicker();
            this.lblCheckOut = new Label();
            this.dtpCheckOut = new DateTimePicker();
            this.lblLateMinutes = new Label();
            this.txtLateMinutes = new TextBox();
            this.btnSave = new Button();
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
            this.cboEmployee.Items.AddRange(new object[] { "Amina Al Mansoori", "Rashid Khan", "Priya Nair", "Omar Saeed" });
            this.cboEmployee.Location = new Point(16, 34);
            this.cboEmployee.Size = new Size(260, 28);

            this.lblDate.AutoSize = true;
            this.lblDate.Location = new Point(290, 14);
            this.lblDate.Text = "Date";
            this.dtpDate.Format = DateTimePickerFormat.Custom;
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Location = new Point(290, 34);
            this.dtpDate.Size = new Size(260, 28);

            this.lblShiftStart.AutoSize = true;
            this.lblShiftStart.Location = new Point(564, 14);
            this.lblShiftStart.Text = "Shift start";
            this.cboShiftStart.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboShiftStart.Items.AddRange(new object[] { "08:00", "09:00" });
            this.cboShiftStart.Location = new Point(564, 34);
            this.cboShiftStart.Size = new Size(260, 28);

            // Row 2
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new Point(16, 72);
            this.lblCheckIn.Text = "Check-in time";
            this.dtpCheckIn.Format = DateTimePickerFormat.Custom;
            this.dtpCheckIn.CustomFormat = "HH:mm";
            this.dtpCheckIn.ShowUpDown = true;
            this.dtpCheckIn.Location = new Point(16, 92);
            this.dtpCheckIn.Size = new Size(260, 28);

            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new Point(290, 72);
            this.lblCheckOut.Text = "Check-out time";
            this.dtpCheckOut.Format = DateTimePickerFormat.Custom;
            this.dtpCheckOut.CustomFormat = "HH:mm";
            this.dtpCheckOut.ShowUpDown = true;
            this.dtpCheckOut.Location = new Point(290, 92);
            this.dtpCheckOut.Size = new Size(260, 28);

            this.lblLateMinutes.AutoSize = true;
            this.lblLateMinutes.Location = new Point(564, 72);
            this.lblLateMinutes.Text = "Late minutes (calculated)";
            this.txtLateMinutes.Location = new Point(564, 92);
            this.txtLateMinutes.ReadOnly = true;
            this.txtLateMinutes.Size = new Size(260, 28);

            // Buttons
            this.btnSave.BackColor = Color.FromArgb(0, 150, 136);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(16, 140);
            this.btnSave.Size = new Size(120, 34);
            this.btnSave.Text = "Save";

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
            this.pnlEntry.Controls.Add(this.lblDate);
            this.pnlEntry.Controls.Add(this.dtpDate);
            this.pnlEntry.Controls.Add(this.lblShiftStart);
            this.pnlEntry.Controls.Add(this.cboShiftStart);
            this.pnlEntry.Controls.Add(this.lblCheckIn);
            this.pnlEntry.Controls.Add(this.dtpCheckIn);
            this.pnlEntry.Controls.Add(this.lblCheckOut);
            this.pnlEntry.Controls.Add(this.dtpCheckOut);
            this.pnlEntry.Controls.Add(this.lblLateMinutes);
            this.pnlEntry.Controls.Add(this.txtLateMinutes);
            this.pnlEntry.Controls.Add(this.btnSave);
            this.pnlEntry.Controls.Add(this.btnClear);
            this.pnlEntry.Controls.Add(this.btnDelete);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Size = new Size(842, 190);

            // Grid (fills the rest)
            this.dgvAttendance.AllowUserToAddRows = false;
            this.dgvAttendance.AllowUserToDeleteRows = false;
            this.dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttendance.BackgroundColor = Color.White;
            this.dgvAttendance.BorderStyle = BorderStyle.None;
            this.dgvAttendance.ColumnHeadersHeight = 34;
            this.dgvAttendance.Dock = DockStyle.Fill;
            this.dgvAttendance.MultiSelect = false;
            this.dgvAttendance.ReadOnly = true;
            this.dgvAttendance.RowHeadersVisible = false;
            this.dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendance.Columns.Add("Employee", "Employee");
            this.dgvAttendance.Columns.Add("Date", "Date");
            this.dgvAttendance.Columns.Add("Shift", "Shift start");
            this.dgvAttendance.Columns.Add("In", "Check-in");
            this.dgvAttendance.Columns.Add("Out", "Check-out");
            this.dgvAttendance.Columns.Add("Hours", "Hours worked");
            this.dgvAttendance.Columns.Add("Late", "Late (min)");
            this.dgvAttendance.Columns.Add("Overtime", "Overtime (h)");

            this.Controls.Add(this.dgvAttendance);
            this.Controls.Add(this.pnlEntry);
           
        }
        // Employee state for the attendance screen (screenshot only)
        private void ApplyEmployeeState()
        {
            // Status line in the top left slot
            lblEmployee.Text = "Checked out at 17:10";
            lblEmployee.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmployee.Size = new Size(500, 20);
            cboEmployee.Visible = false;

            // Date and shift are not shown to the employee
            lblDate.Visible = false;
            dtpDate.Visible = false;
            lblShiftStart.Visible = false;
            cboShiftStart.Visible = false;

            // Own times, read only
            dtpCheckIn.Value = new DateTime(2026, 11, 9, 9, 22, 0);
            dtpCheckIn.Enabled = false;
            dtpCheckOut.Value = new DateTime(2026, 11, 20, 17, 10, 0);
            dtpCheckOut.Enabled = false;
            lblLateMinutes.Text = "Late minutes (calculated)";
            txtLateMinutes.Text = "22";
            txtLateMinutes.ReadOnly = true;

            // Save becomes Check in, Clear becomes Check out (both disabled in this state)
            btnSave.Text = "Check in";
            btnSave.Enabled = false;
            btnClear.Text = "Check out";
            btnClear.Enabled = false;
            btnDelete.Visible = false;

            // Grid: Priya's history only
            dgvAttendance.Columns["Employee"].Visible = false;
            dgvAttendance.Columns["Shift"].Visible = false;
            dgvAttendance.Rows.Clear();
            dgvAttendance.Rows.Add("Priya Nair", "16/11/2026", "09:00", "09:05", "17:00", "7.92", 0, "0.00");
            dgvAttendance.Rows.Add("Priya Nair", "17/11/2026", "09:00", "09:00", "17:00", "8.00", 0, "0.00");
            dgvAttendance.Rows.Add("Priya Nair", "18/11/2026", "09:00", "09:22", "17:10", "7.80", 22, "0.00");
        }
    }
}