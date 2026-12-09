using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class EmployeeView
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvEmployees;
        private Panel pnlEntry;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDepartment;
        private ComboBox cboDepartment;
        private Label lblType;
        private ComboBox cboType;
        private Label lblSalary;
        private TextBox txtSalary;
        private Label lblHireDate;
        private DateTimePicker dtpHireDate;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnimportdata;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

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
            this.dgvEmployees = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblCode = new Label();
            this.txtCode = new TextBox();
            this.lblFirstName = new Label();
            this.txtFirstName = new TextBox();
            this.lblLastName = new Label();
            this.txtLastName = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblDepartment = new Label();
            this.cboDepartment = new ComboBox();
            this.lblType = new Label();
            this.cboType = new ComboBox();
            this.lblSalary = new Label();
            this.txtSalary = new TextBox();
            this.lblHireDate = new Label();
            this.dtpHireDate = new DateTimePicker();
            this.lblStatus = new Label();
            this.cboStatus = new ComboBox();
            this.btnSave = new Button();
            this.btnClear = new Button();
            this.btnDelete = new Button();
            this.btnimportdata = new Button();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.pnlEntry.SuspendLayout();
            this.SuspendLayout();

            // dgvEmployees (grid, fills the area below the form)
            this.dataGridViewTextBoxColumn1.HeaderText = "Employee code";
            this.dataGridViewTextBoxColumn1.Name = "colCode";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.HeaderText = "Full name";
            this.dataGridViewTextBoxColumn2.Name = "colFullName";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.HeaderText = "Email";
            this.dataGridViewTextBoxColumn3.Name = "colEmail";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.HeaderText = "Department";
            this.dataGridViewTextBoxColumn4.Name = "colDepartment";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.HeaderText = "Employment type";
            this.dataGridViewTextBoxColumn5.Name = "colType";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.HeaderText = "Salary / rate (AED)";
            this.dataGridViewTextBoxColumn6.Name = "colRate";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.HeaderText = "Hire date";
            this.dataGridViewTextBoxColumn7.Name = "colHireDate";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.HeaderText = "Status";
            this.dataGridViewTextBoxColumn8.Name = "colStatus";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;

            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            this.dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.BackgroundColor = Color.White;
            this.dgvEmployees.BorderStyle = BorderStyle.None;
            this.dgvEmployees.ColumnHeadersHeight = 34;
            this.dgvEmployees.Columns.AddRange(new DataGridViewColumn[] {
                this.dataGridViewTextBoxColumn1,
                this.dataGridViewTextBoxColumn2,
                this.dataGridViewTextBoxColumn3,
                this.dataGridViewTextBoxColumn4,
                this.dataGridViewTextBoxColumn5,
                this.dataGridViewTextBoxColumn6,
                this.dataGridViewTextBoxColumn7,
                this.dataGridViewTextBoxColumn8});
            this.dgvEmployees.Dock = DockStyle.Fill;
            this.dgvEmployees.Location = new Point(0, 300);
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.RowHeadersVisible = false;
            this.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.Size = new Size(1052, 400);

            // Row 1
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new Point(20, 18);
            this.lblCode.Name = "lblCode";
            this.lblCode.Text = "Employee code";
            this.txtCode.Location = new Point(20, 42);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new Size(324, 29);

            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new Point(362, 18);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Text = "First name";
            this.txtFirstName.Location = new Point(362, 42);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new Size(324, 29);

            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new Point(705, 18);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Text = "Last name";
            this.txtLastName.Location = new Point(705, 42);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new Size(324, 29);

            // Row 2
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(20, 90);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            this.txtEmail.Location = new Point(20, 115);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(324, 29);

            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new Point(362, 90);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Text = "Department";
            this.cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDepartment.Items.AddRange(new object[] {
                "Human Resources",
                "Finance",
                "Operations",
                "Information Technology"});
            this.cboDepartment.Location = new Point(362, 115);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new Size(324, 29);

            this.lblType.AutoSize = true;
            this.lblType.Location = new Point(705, 90);
            this.lblType.Name = "lblType";
            this.lblType.Text = "Employment type";
            this.cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboType.Items.AddRange(new object[] {
                "Full-time",
                "Part-time"});
            this.cboType.Location = new Point(705, 115);
            this.cboType.Name = "cboType";
            this.cboType.Size = new Size(324, 29);

            // Row 3
            this.lblSalary.AutoSize = true;
            this.lblSalary.Location = new Point(20, 162);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Text = "Salary or hourly rate (AED)";
            this.txtSalary.Location = new Point(20, 188);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new Size(324, 29);

            this.lblHireDate.AutoSize = true;
            this.lblHireDate.Location = new Point(362, 162);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Text = "Hire date";
            this.dtpHireDate.CustomFormat = "dd/MM/yyyy";
            this.dtpHireDate.Format = DateTimePickerFormat.Custom;
            this.dtpHireDate.Location = new Point(362, 188);
            this.dtpHireDate.Name = "dtpHireDate";
            this.dtpHireDate.Size = new Size(324, 29);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(705, 162);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status";
            this.cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[] {
                "Active",
                "Inactive"});
            this.cboStatus.Location = new Point(705, 188);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new Size(324, 29);

            // Buttons
            this.btnSave.BackColor = Color.FromArgb(0, 150, 136);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(20, 245);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(150, 42);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;

            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(182, 245);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(150, 42);
            this.btnClear.Text = "Clear";

            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Location = new Point(345, 245);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(150, 42);
            this.btnDelete.Text = "Delete";

            this.btnimportdata.FlatStyle = FlatStyle.Flat;
            this.btnimportdata.Location = new Point(512, 245);
            this.btnimportdata.Name = "btnimportdata";
            this.btnimportdata.Size = new Size(150, 42);
            this.btnimportdata.Text = "Import data";

            // pnlEntry (form area at the top)
            this.pnlEntry.BackColor = Color.White;
            this.pnlEntry.Controls.Add(this.btnimportdata);
            this.pnlEntry.Controls.Add(this.lblCode);
            this.pnlEntry.Controls.Add(this.txtCode);
            this.pnlEntry.Controls.Add(this.lblFirstName);
            this.pnlEntry.Controls.Add(this.txtFirstName);
            this.pnlEntry.Controls.Add(this.lblLastName);
            this.pnlEntry.Controls.Add(this.txtLastName);
            this.pnlEntry.Controls.Add(this.lblEmail);
            this.pnlEntry.Controls.Add(this.txtEmail);
            this.pnlEntry.Controls.Add(this.lblDepartment);
            this.pnlEntry.Controls.Add(this.cboDepartment);
            this.pnlEntry.Controls.Add(this.lblType);
            this.pnlEntry.Controls.Add(this.cboType);
            this.pnlEntry.Controls.Add(this.lblSalary);
            this.pnlEntry.Controls.Add(this.txtSalary);
            this.pnlEntry.Controls.Add(this.lblHireDate);
            this.pnlEntry.Controls.Add(this.dtpHireDate);
            this.pnlEntry.Controls.Add(this.lblStatus);
            this.pnlEntry.Controls.Add(this.cboStatus);
            this.pnlEntry.Controls.Add(this.btnSave);
            this.pnlEntry.Controls.Add(this.btnClear);
            this.pnlEntry.Controls.Add(this.btnDelete);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Location = new Point(0, 0);
            this.pnlEntry.Name = "pnlEntry";
            this.pnlEntry.Size = new Size(1052, 300);

            // UserControl
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Name = "EmployeeView";
            this.Size = new Size(1052, 700);
            this.Controls.Add(this.dgvEmployees);
            this.Controls.Add(this.pnlEntry);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.pnlEntry.ResumeLayout(false);
            this.pnlEntry.PerformLayout();
            this.ResumeLayout(false);

            // Employee state (screenshot only).
            // Comment out this line to show the HR view.
            //ApplyEmployeeState();
        }

        // Shows Priya Nair's own details, read only. Used for the My details screen.
        private void ApplyEmployeeState()
        {
            // Hide the HR-only actions
            btnSave.Visible = false;
            btnClear.Visible = false;
            btnDelete.Visible = false;
            btnimportdata.Visible = false;

            // Show the details, not the list
            dgvEmployees.Visible = false;

            // Own details, read only
            txtCode.Text = "EMP-003";
            txtCode.ReadOnly = true;

            txtFirstName.Text = "Priya";
            txtFirstName.ReadOnly = true;

            txtLastName.Text = "Nair";
            txtLastName.ReadOnly = true;

            txtEmail.Text = "priya.nair@example.com";
            txtEmail.ReadOnly = true;

            cboDepartment.Items.Clear();
            cboDepartment.Items.Add("Operations");
            cboDepartment.SelectedIndex = 0;
            cboDepartment.Enabled = false;

            // Row 2, right slot: annual leave left
            lblType.Text = "Annual leave left";
            cboType.Items.Clear();
            cboType.Items.Add("28 of 30 days");
            cboType.SelectedIndex = 0;
            cboType.Enabled = false;

            // Row 3, left slot: job title
            lblSalary.Text = "Job title";
            txtSalary.Text = "Operations Assistant";
            txtSalary.ReadOnly = true;

            dtpHireDate.Value = new DateTime(2024, 1, 15);
            dtpHireDate.Enabled = false;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("Active");
            cboStatus.SelectedIndex = 0;
            cboStatus.Enabled = false;

            // Note under the details
            Label lblNote = new Label();
            lblNote.AutoSize = true;
            lblNote.Font = new Font("Segoe UI", 9.5F);
            lblNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblNote.Location = new Point(20, 320);
            lblNote.Text = "To change your details, contact HR.";
            this.Controls.Add(lblNote);
        }
    }
}