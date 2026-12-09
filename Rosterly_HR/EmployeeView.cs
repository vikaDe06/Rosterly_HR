using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Models;
using Rosterly_HR.Services;
using System.Drawing;

namespace Rosterly_HR
{
    
    public partial class EmployeeView : UserControl
    {
        
        private int selectedId = 0;

        private string currentJobTitle = "";

        public EmployeeView()
        {
            InitializeComponent();

           
            if (!Session.IsAdmin())
            {
                SetupEmployeeMode();
                return;
            }

           
            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
            btnDelete.Click += btnDelete_Click;
            btnimportdata.Click += btnImport_Click;
            dgvEmployees.CellClick += dgvEmployees_CellClick;

            cboType.Items.Clear();
            cboType.Items.Add("Full-time");
            cboType.SelectedIndex = 0;
            cboType.Enabled = false;

          
            cboStatus.Items.Clear();
            cboStatus.Items.Add("Pending");
            cboStatus.Items.Add("Active");
            cboStatus.Items.Add("Inactive");

            txtCode.ReadOnly = true;

            LoadDepartments();
            RefreshGrid();
            ClearForm();
        }

        private void LoadDepartments()
        {
            cboDepartment.DataSource = null;
            cboDepartment.Items.Clear();
            cboDepartment.DataSource = DepartmentService.GetActiveDepartments();
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
            cboDepartment.SelectedIndex = -1;
        }

        // Fills the grid with all employees. The columns are in the same order as the designer.
        private void RefreshGrid()
        {
            DataTable table = EmployeeService.GetAll("");

            dgvEmployees.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                int id = (int)row["EmployeeId"];
                string salary = Convert.ToDecimal(row["MonthlySalary"]).ToString("N2");
                string hire = Convert.ToDateTime(row["HireDate"]).ToString("dd/MM/yyyy");

                int rowIndex = dgvEmployees.Rows.Add(
                    "EMP-" + id.ToString("000"),
                    row["FullName"],
                    row["Email"],
                    row["Department"],
                    "Full-time",
                    salary,
                    hire,
                    row["Status"]);

                // Tag keeps the employee id hidden in the row, so we can find it on click.
                dgvEmployees.Rows[rowIndex].Tag = id;
            }
        }

        // Copies the clicked employee into the boxes.
        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id = (int)dgvEmployees.Rows[e.RowIndex].Tag;
            Employee emp = EmployeeService.GetById(id);
            if (emp == null)
            {
                return;
            }

            selectedId = emp.EmployeeId;
            currentJobTitle = emp.JobTitle;
            txtCode.Text = "EMP-" + emp.EmployeeId.ToString("000");
            txtFirstName.Text = emp.FirstName;
            txtLastName.Text = emp.LastName;
            txtEmail.Text = emp.Email;
            txtSalary.Text = emp.MonthlySalary.ToString("0.00");
            dtpHireDate.Value = emp.HireDate;
            SelectDepartment(emp.DepartmentId);
            cboStatus.SelectedItem = emp.Status;
        }

        // Finds the department in the drop-down by its id.
        private void SelectDepartment(int departmentId)
        {
            cboDepartment.SelectedIndex = -1;
            for (int i = 0; i < cboDepartment.Items.Count; i++)
            {
                DataRowView item = (DataRowView)cboDepartment.Items[i];
                if ((int)item["DepartmentId"] == departmentId)
                {
                    cboDepartment.SelectedIndex = i;
                    return;
                }
            }
        }

        // Empties the boxes, ready for a new employee.
        private void ClearForm()
        {
            selectedId = 0;
            currentJobTitle = "";
            txtCode.Text = "(new)";
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtSalary.Clear();
            dtpHireDate.Value = DateTime.Today;
            cboDepartment.SelectedIndex = -1;
            cboStatus.SelectedItem = "Active";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Step 1: check the boxes.
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" || txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Fill in the first name, last name and email.", "ROSTERLY");
                return;
            }

            if (cboDepartment.SelectedIndex < 0)
            {
                MessageBox.Show("Choose a department.", "ROSTERLY");
                return;
            }

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text.Trim(), out salary))
            {
                MessageBox.Show("The salary must be a number.", "ROSTERLY");
                return;
            }

            bool isNew = (selectedId == 0);
            string newStatus = cboStatus.SelectedItem.ToString();

            // Step 2: if HR sets a Pending account to Active, approve it first.
            // The approve step checks that a salary has been set.
            if (!isNew && newStatus == "Active")
            {
                Employee before = EmployeeService.GetById(selectedId);
                if (before != null && before.Status == "Pending")
                {
                    string approveMessage;
                    if (!EmployeeService.Approve(selectedId, out approveMessage))
                    {
                        MessageBox.Show(approveMessage, "ROSTERLY");
                        return;
                    }
                }
            }

            // Step 3: copy the boxes into an Employee object.
            Employee emp = new Employee();
            emp.EmployeeId = selectedId;
            emp.FirstName = txtFirstName.Text.Trim();
            emp.LastName = txtLastName.Text.Trim();
            emp.Email = txtEmail.Text.Trim();
            emp.JobTitle = isNew ? "Not set yet" : currentJobTitle;
            emp.DepartmentId = (int)cboDepartment.SelectedValue;
            emp.HireDate = dtpHireDate.Value;
            emp.MonthlySalary = salary;
            emp.Status = newStatus;

            // Step 4: save and show the message.
            string message;
            bool ok = EmployeeService.Save(emp, isNew, out message);
            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                ClearForm();
                RefreshGrid();
            }
        }

        // The Delete button deactivates the employee. Records are never deleted (A1 section 2.1).
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click an employee in the grid first.", "ROSTERLY");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Deactivate this employee? Records are never deleted, so they can log in no more.",
                "ROSTERLY", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            string message;
            EmployeeService.Deactivate(selectedId, out message);
            MessageBox.Show(message, "ROSTERLY");

            ClearForm();
            RefreshGrid();
        }

       
        // Import data: choose a CSV file saved from Excel, then import the employees in it.
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Choose the employee file saved from Excel";
            dialog.Filter = "CSV files (*.csv)|*.csv";

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string message;
            bool ok = EmployeeService.ImportCsv(dialog.FileName, out message);
            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                ClearForm();
                RefreshGrid();
            }
        }

        // Employee view: own details only, read only (A1 section 6.4.1).
        private void SetupEmployeeMode()
        {
            // Hide the HR-only buttons and the list.
            btnSave.Visible = false;
            btnClear.Visible = false;
            btnDelete.Visible = false;
            btnimportdata.Visible = false;
            dgvEmployees.Visible = false;

            int myId = Session.CurrentUser.EmployeeId ?? 0;
            Employee me = EmployeeService.GetById(myId);
            if (me == null)
            {
                MessageBox.Show("Your employee record was not found.", "ROSTERLY");
                return;
            }

            txtCode.Text = "EMP-" + me.EmployeeId.ToString("000");
            txtCode.ReadOnly = true;
            txtFirstName.Text = me.FirstName;
            txtFirstName.ReadOnly = true;
            txtLastName.Text = me.LastName;
            txtLastName.ReadOnly = true;
            txtEmail.Text = me.Email;
            txtEmail.ReadOnly = true;

            // Department name in the department box.
            cboDepartment.Items.Clear();
            cboDepartment.Items.Add(DepartmentName(me.DepartmentId));
            cboDepartment.SelectedIndex = 0;
            cboDepartment.Enabled = false;

            // The right-hand box shows the annual leave left.
            lblType.Text = "Annual leave left";
            cboType.Items.Clear();
            cboType.Items.Add(me.AnnualLeaveBalance + " of " + BusinessRules.AnnualLeaveDays + " days");
            cboType.SelectedIndex = 0;
            cboType.Enabled = false;

            // The salary box shows the job title in employee mode.
            lblSalary.Text = "Job title";
            txtSalary.Text = me.JobTitle;
            txtSalary.ReadOnly = true;

            dtpHireDate.Value = me.HireDate;
            dtpHireDate.Enabled = false;

            cboStatus.Items.Clear();
            cboStatus.Items.Add(me.Status);
            cboStatus.SelectedIndex = 0;
            cboStatus.Enabled = false;

            // The note under the details.
            Label note = new Label();
            note.AutoSize = true;
            note.Location = new Point(20, 320);
            note.Text = "To change your details, contact HR.";
            this.Controls.Add(note);
        }

        // Finds a department name by its id.
        private string DepartmentName(int departmentId)
        {
            DataTable departments = DepartmentService.GetActiveDepartments();
            foreach (DataRow row in departments.Rows)
            {
                if ((int)row["DepartmentId"] == departmentId)
                {
                    return row["Name"].ToString();
                }
            }
            return "";
        }
    }
}