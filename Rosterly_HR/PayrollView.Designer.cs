using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class PayrollView
    {
        // true = employee screenshot (Priya Nair), false = HR screenshot
        private const bool ShowEmployeeState = true;

        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvPayroll;
        private Panel pnlEntry;
        private Label lblMonth;
        private ComboBox cboMonth;
        private Label lblYear;
        private ComboBox cboYear;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private TextBox txtHourlyRate;
        private Label lblBasePay;
        private TextBox txtBasePay;
        private Label lblOvertimePay;
        private TextBox txtOvertimePay;
        private Label lblLateDeductions;
        private TextBox txtLateDeductions;
        private Label lblLate;
        private TextBox txtLate;
        private Button btnRunPayroll;
        private Button btnGeneratePayslip;
        private DataGridViewTextBoxColumn colEmployee;
        private DataGridViewTextBoxColumn colBasePay;
        private DataGridViewTextBoxColumn colOvertime;
        private DataGridViewTextBoxColumn colLate;
        private DataGridViewTextBoxColumn colNet;
        private DataGridViewTextBoxColumn colPayslip;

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
            this.dgvPayroll = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblMonth = new Label();
            this.cboMonth = new ComboBox();
            this.lblYear = new Label();
            this.cboYear = new ComboBox();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.txtHourlyRate = new TextBox();
            this.lblBasePay = new Label();
            this.txtBasePay = new TextBox();
            this.lblOvertimePay = new Label();
            this.txtOvertimePay = new TextBox();
            this.lblLateDeductions = new Label();
            this.txtLateDeductions = new TextBox();
            this.lblLate = new Label();
            this.txtLate = new TextBox();
            this.btnRunPayroll = new Button();
            this.btnGeneratePayslip = new Button();
            this.colEmployee = new DataGridViewTextBoxColumn();
            this.colBasePay = new DataGridViewTextBoxColumn();
            this.colOvertime = new DataGridViewTextBoxColumn();
            this.colLate = new DataGridViewTextBoxColumn();
            this.colNet = new DataGridViewTextBoxColumn();
            this.colPayslip = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).BeginInit();
            this.pnlEntry.SuspendLayout();
            this.SuspendLayout();

            // Grid columns (named, so the code never looks them up by text)
            this.colEmployee.HeaderText = "Employee";
            this.colEmployee.Name = "colEmployee";
            this.colEmployee.ReadOnly = true;

            this.colBasePay.HeaderText = "Base pay (AED)";
            this.colBasePay.Name = "colBasePay";
            this.colBasePay.ReadOnly = true;

            this.colOvertime.HeaderText = "Overtime pay (AED)";
            this.colOvertime.Name = "colOvertime";
            this.colOvertime.ReadOnly = true;

            this.colLate.HeaderText = "Late deductions (AED)";
            this.colLate.Name = "colLate";
            this.colLate.ReadOnly = true;

            this.colNet.HeaderText = "Net pay (AED)";
            this.colNet.Name = "colNet";
            this.colNet.ReadOnly = true;

            this.colPayslip.HeaderText = "Payslip";
            this.colPayslip.Name = "colPayslip";
            this.colPayslip.ReadOnly = true;

            // dgvPayroll (fills the area below the form)
            this.dgvPayroll.AllowUserToAddRows = false;
            this.dgvPayroll.AllowUserToDeleteRows = false;
            this.dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayroll.BackgroundColor = Color.White;
            this.dgvPayroll.BorderStyle = BorderStyle.None;
            this.dgvPayroll.ColumnHeadersHeight = 34;
            this.dgvPayroll.Columns.AddRange(new DataGridViewColumn[] {
                this.colEmployee,
                this.colBasePay,
                this.colOvertime,
                this.colLate,
                this.colNet,
                this.colPayslip});
            this.dgvPayroll.Dock = DockStyle.Fill;
            this.dgvPayroll.MultiSelect = false;
            this.dgvPayroll.Name = "dgvPayroll";
            this.dgvPayroll.ReadOnly = true;
            this.dgvPayroll.RowHeadersVisible = false;
            this.dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Row 1
            this.lblMonth.AutoSize = true;
            this.lblMonth.Location = new Point(20, 18);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Text = "Month";

            this.cboMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboMonth.Items.AddRange(new object[] {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"});
            this.cboMonth.Location = new Point(20, 42);
            this.cboMonth.Name = "cboMonth";
            this.cboMonth.SelectedIndex = 10;
            this.cboMonth.Size = new Size(324, 29);

            this.lblYear.AutoSize = true;
            this.lblYear.Location = new Point(362, 18);
            this.lblYear.Name = "lblYear";
            this.lblYear.Text = "Year";

            this.cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboYear.Items.AddRange(new object[] { "2026", "2025" });
            this.cboYear.Location = new Point(362, 42);
            this.cboYear.Name = "cboYear";
            this.cboYear.SelectedIndex = 0;
            this.cboYear.Size = new Size(324, 29);

            // Top right: employee dropdown for HR, hourly rate box for employee
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new Point(705, 18);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Text = "Employee (for single payslip)";

            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboEmployee.Items.AddRange(new object[] {
                "Amina Al Mansoori",
                "Rashid Khan",
                "Priya Nair",
                "Omar Saeed"});
            this.cboEmployee.Location = new Point(705, 42);
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Size = new Size(324, 29);

            this.txtHourlyRate.Location = new Point(705, 42);
            this.txtHourlyRate.Name = "txtHourlyRate";
            this.txtHourlyRate.ReadOnly = true;
            this.txtHourlyRate.Size = new Size(324, 29);
            this.txtHourlyRate.Visible = false;

            // Row 2
            this.lblBasePay.AutoSize = true;
            this.lblBasePay.Location = new Point(20, 90);
            this.lblBasePay.Name = "lblBasePay";
            this.lblBasePay.Text = "Base pay (AED)";

            this.txtBasePay.Location = new Point(20, 115);
            this.txtBasePay.Name = "txtBasePay";
            this.txtBasePay.ReadOnly = true;
            this.txtBasePay.Size = new Size(324, 29);

            this.lblOvertimePay.AutoSize = true;
            this.lblOvertimePay.Location = new Point(362, 90);
            this.lblOvertimePay.Name = "lblOvertimePay";
            this.lblOvertimePay.Text = "Overtime pay (AED)";

            this.txtOvertimePay.Location = new Point(362, 115);
            this.txtOvertimePay.Name = "txtOvertimePay";
            this.txtOvertimePay.ReadOnly = true;
            this.txtOvertimePay.Size = new Size(324, 29);

            this.lblLateDeductions.AutoSize = true;
            this.lblLateDeductions.Location = new Point(705, 90);
            this.lblLateDeductions.Name = "lblLateDeductions";
            this.lblLateDeductions.Text = "Late deductions (AED)";

            this.txtLateDeductions.Location = new Point(705, 115);
            this.txtLateDeductions.Name = "txtLateDeductions";
            this.txtLateDeductions.ReadOnly = true;
            this.txtLateDeductions.Size = new Size(324, 29);

            // Row 3, employee only (sits in the space the HR buttons leave free)
            this.lblLate.AutoSize = true;
            this.lblLate.Location = new Point(20, 162);
            this.lblLate.Name = "lblLate";
            this.lblLate.Text = "Late minutes";
            this.lblLate.Visible = false;

            this.txtLate.Location = new Point(20, 188);
            this.txtLate.Name = "txtLate";
            this.txtLate.ReadOnly = true;
            this.txtLate.Size = new Size(324, 29);
            this.txtLate.Visible = false;

            // HR buttons
            this.btnRunPayroll.BackColor = Color.FromArgb(0, 150, 136);
            this.btnRunPayroll.FlatStyle = FlatStyle.Flat;
            this.btnRunPayroll.ForeColor = Color.White;
            this.btnRunPayroll.Location = new Point(20, 175);
            this.btnRunPayroll.Name = "btnRunPayroll";
            this.btnRunPayroll.Size = new Size(188, 42);
            this.btnRunPayroll.Text = "Run payroll";
            this.btnRunPayroll.UseVisualStyleBackColor = false;

            this.btnGeneratePayslip.FlatStyle = FlatStyle.Flat;
            this.btnGeneratePayslip.Location = new Point(220, 175);
            this.btnGeneratePayslip.Name = "btnGeneratePayslip";
            this.btnGeneratePayslip.Size = new Size(188, 42);
            this.btnGeneratePayslip.Text = "Generate payslip";

            // pnlEntry (form area at the top)
            this.pnlEntry.BackColor = Color.White;
            this.pnlEntry.Controls.Add(this.lblMonth);
            this.pnlEntry.Controls.Add(this.cboMonth);
            this.pnlEntry.Controls.Add(this.lblYear);
            this.pnlEntry.Controls.Add(this.cboYear);
            this.pnlEntry.Controls.Add(this.lblEmployee);
            this.pnlEntry.Controls.Add(this.cboEmployee);
            this.pnlEntry.Controls.Add(this.txtHourlyRate);
            this.pnlEntry.Controls.Add(this.lblBasePay);
            this.pnlEntry.Controls.Add(this.txtBasePay);
            this.pnlEntry.Controls.Add(this.lblOvertimePay);
            this.pnlEntry.Controls.Add(this.txtOvertimePay);
            this.pnlEntry.Controls.Add(this.lblLateDeductions);
            this.pnlEntry.Controls.Add(this.txtLateDeductions);
            this.pnlEntry.Controls.Add(this.lblLate);
            this.pnlEntry.Controls.Add(this.txtLate);
            this.pnlEntry.Controls.Add(this.btnRunPayroll);
            this.pnlEntry.Controls.Add(this.btnGeneratePayslip);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Location = new Point(0, 0);
            this.pnlEntry.Name = "pnlEntry";
            this.pnlEntry.Size = new Size(1052, 238);

            // UserControl
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "PayrollView";
            this.Size = new Size(1052, 700);
            this.Controls.Add(this.dgvPayroll);
            this.Controls.Add(this.pnlEntry);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPayroll)).EndInit();
            this.pnlEntry.ResumeLayout(false);
            this.pnlEntry.PerformLayout();
            this.ResumeLayout(false);

            // Data for the HR screenshot, then the employee state on top of it if enabled
            LoadHrRows();
            //if (ShowEmployeeState)
            //{
              //  ApplyEmployeeState();
            //}
        }

        // HR view: all staff for November 2026 (matches Section 6.9 of the report)
        private void LoadHrRows()
        {
            dgvPayroll.Rows.Clear();
            dgvPayroll.Rows.Add("Amina Al Mansoori", "12,000.00", "43.27", "0.00", "12,043.27", "Ready");
            dgvPayroll.Rows.Add("Rashid Khan", "9,500.00", "0.00", "34.25", "9,465.75", "Ready");
            dgvPayroll.Rows.Add("Priya Nair", "7,000.00", "0.00", "12.34", "6,987.66", "Ready");
            dgvPayroll.Rows.Add("Omar Saeed", "15,000.00", "36.06", "48.08", "14,987.98", "Ready");
        }

        // Employee view: Priya Nair's own pay only (screenshot only)
        private void ApplyEmployeeState()
        {
            // Period fixed to November 2026
            cboMonth.Items.Clear();
            cboMonth.Items.Add("November");
            cboMonth.SelectedIndex = 0;
            cboMonth.Enabled = false;

            cboYear.Items.Clear();
            cboYear.Items.Add("2026");
            cboYear.SelectedIndex = 0;
            cboYear.Enabled = false;

            // Top right: hourly rate box replaces the employee dropdown
            lblEmployee.Text = "Hourly rate (AED)";
            cboEmployee.Visible = false;
            txtHourlyRate.Text = "33.65";
            txtHourlyRate.Visible = true;

            // Pay figures for Priya Nair
            txtBasePay.Text = "7,000.00";
            txtOvertimePay.Text = "0.00";
            txtLateDeductions.Text = "12.34";

            // Late minutes row
            lblLate.Visible = true;
            txtLate.Text = "22";
            txtLate.Visible = true;

            // Employees do not run payroll
            btnRunPayroll.Visible = false;
            btnGeneratePayslip.Visible = false;

            // Own row only, without the payslip column
            colPayslip.Visible = false;
            dgvPayroll.Rows.Clear();
            dgvPayroll.Rows.Add("Priya Nair", "7,000.00", "0.00", "12.34", "6,987.66", "Ready");
        }
    }
}