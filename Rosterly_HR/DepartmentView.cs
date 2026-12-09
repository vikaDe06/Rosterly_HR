using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Services;

namespace Rosterly_HR
{
    // The HR Departments screen (A1 section 6.3.2). The layout is in the Designer.
    public partial class DepartmentView : UserControl
    {
        // 0 means "new department".
        private int selectedId = 0;

        // The rows behind the grid. We keep them so a click can find the manager.
        private DataTable departments;

        public DepartmentView()
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
            btnDelete.Click += btnDelete_Click;
            dgvDepartments.CellClick += dgvDepartments_CellClick;

            // The program makes the code, so the user cannot type it.
            txtDeptCode.ReadOnly = true;

            LoadManagers();
            RefreshGrid();
            ClearForm();
        }

        // Fills the Manager drop-down with the active employees.
        private void LoadManagers()
        {
            cboManager.DataSource = null;
            cboManager.Items.Clear();
            cboManager.DataSource = EmployeeService.GetActiveEmployees();
            cboManager.DisplayMember = "FullName";
            cboManager.ValueMember = "EmployeeId";
            cboManager.SelectedIndex = -1;
        }

        // Fills the grid. The columns are: code, name, manager, active employees, description.
        private void RefreshGrid()
        {
            departments = DepartmentService.GetAllForGrid();

            dgvDepartments.Rows.Clear();
            foreach (DataRow row in departments.Rows)
            {
                int id = (int)row["DepartmentId"];
                int rowIndex = dgvDepartments.Rows.Add(
                    "DEP-" + id.ToString("00"),
                    ToText(row["Name"]),
                    ToText(row["Manager"]),
                    ToText(row["ActiveEmployees"]),
                    ToText(row["Description"]));

                dgvDepartments.Rows[rowIndex].Tag = id;
            }
        }

        // Copies the clicked department into the boxes.
        private void dgvDepartments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id = (int)dgvDepartments.Rows[e.RowIndex].Tag;
            DataRow[] found = departments.Select("DepartmentId = " + id);
            if (found.Length == 0)
            {
                return;
            }

            DataRow row = found[0];
            selectedId = id;
            txtDeptCode.Text = "DEP-" + id.ToString("00");
            txtDeptName.Text = ToText(row["Name"]);
            txtDescription.Text = ToText(row["Description"]);
            SelectManager(row["ManagerEmployeeId"]);
        }

        // Finds the manager in the drop-down. A department with no manager shows an empty box.
        private void SelectManager(object managerValue)
        {
            cboManager.SelectedIndex = -1;
            if (managerValue == null || managerValue is DBNull)
            {
                return;
            }

            int managerId = Convert.ToInt32(managerValue);
            for (int i = 0; i < cboManager.Items.Count; i++)
            {
                DataRowView item = (DataRowView)cboManager.Items[i];
                if ((int)item["EmployeeId"] == managerId)
                {
                    cboManager.SelectedIndex = i;
                    return;
                }
            }
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtDeptCode.Text = "(new)";
            txtDeptName.Clear();
            txtDescription.Clear();
            cboManager.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // No manager chosen means managerId 0.
            int managerId = 0;
            if (cboManager.SelectedIndex >= 0)
            {
                managerId = (int)cboManager.SelectedValue;
            }

            string message;
            bool ok;

            if (selectedId == 0)
            {
                ok = DepartmentService.Add(txtDeptName.Text, txtDescription.Text, managerId, out message);
            }
            else
            {
                ok = DepartmentService.Update(selectedId, txtDeptName.Text, txtDescription.Text, managerId, out message);
            }

            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                ClearForm();
                RefreshGrid();
            }
        }

        // The Delete button turns the department off. It is never deleted (A1 section 2.1).
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Click a department in the grid first.", "ROSTERLY");
                return;
            }

            DialogResult answer = MessageBox.Show("Deactivate this department?", "ROSTERLY", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            string message;
            DepartmentService.Deactivate(selectedId, out message);
            MessageBox.Show(message, "ROSTERLY");

            ClearForm();
            RefreshGrid();
        }

        // Turns any value into text. An empty database value becomes an empty string.
        // (The name is not "Text" because that would clash with the Text property of the control.)
        private string ToText(object value)
        {
            if (value == null || value is DBNull)
            {
                return "";
            }
            return value.ToString();
        }
    }
}