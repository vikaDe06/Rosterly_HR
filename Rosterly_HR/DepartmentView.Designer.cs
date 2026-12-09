using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class DepartmentView
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvDepartments;
        private Panel pnlEntry;
        private Label lblDeptCode;
        private TextBox txtDeptCode;
        private Label lblDeptName;
        private TextBox txtDeptName;
        private Label lblManager;
        private ComboBox cboManager;
        private Label lblDescription;
        private TextBox txtDescription;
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
            this.dgvDepartments = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblDeptCode = new Label();
            this.txtDeptCode = new TextBox();
            this.lblDeptName = new Label();
            this.txtDeptName = new TextBox();
            this.lblManager = new Label();
            this.cboManager = new ComboBox();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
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
            this.lblDeptCode.AutoSize = true;
            this.lblDeptCode.Location = new Point(16, 14);
            this.lblDeptCode.Text = "Department code";
            this.txtDeptCode.Location = new Point(16, 34);
            this.txtDeptCode.Size = new Size(260, 28);

            this.lblDeptName.AutoSize = true;
            this.lblDeptName.Location = new Point(290, 14);
            this.lblDeptName.Text = "Department name";
            this.txtDeptName.Location = new Point(290, 34);
            this.txtDeptName.Size = new Size(260, 28);

            this.lblManager.AutoSize = true;
            this.lblManager.Location = new Point(564, 14);
            this.lblManager.Text = "Manager";
            this.cboManager.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboManager.Items.AddRange(new object[] { "Amina Al Mansoori", "Rashid Khan", "Priya Nair", "Omar Saeed" });
            this.cboManager.Location = new Point(564, 34);
            this.cboManager.Size = new Size(260, 28);

            // Row 2
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new Point(16, 72);
            this.lblDescription.Text = "Description";
            this.txtDescription.Location = new Point(16, 92);
            this.txtDescription.Size = new Size(808, 28);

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
            this.pnlEntry.Controls.Add(this.lblDeptCode);
            this.pnlEntry.Controls.Add(this.txtDeptCode);
            this.pnlEntry.Controls.Add(this.lblDeptName);
            this.pnlEntry.Controls.Add(this.txtDeptName);
            this.pnlEntry.Controls.Add(this.lblManager);
            this.pnlEntry.Controls.Add(this.cboManager);
            this.pnlEntry.Controls.Add(this.lblDescription);
            this.pnlEntry.Controls.Add(this.txtDescription);
            this.pnlEntry.Controls.Add(this.btnSave);
            this.pnlEntry.Controls.Add(this.btnClear);
            this.pnlEntry.Controls.Add(this.btnDelete);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Size = new Size(842, 190);

            // Grid (fills the rest)
            this.dgvDepartments.AllowUserToAddRows = false;
            this.dgvDepartments.AllowUserToDeleteRows = false;
            this.dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDepartments.BackgroundColor = Color.White;
            this.dgvDepartments.BorderStyle = BorderStyle.None;
            this.dgvDepartments.ColumnHeadersHeight = 34;
            this.dgvDepartments.Dock = DockStyle.Fill;
            this.dgvDepartments.MultiSelect = false;
            this.dgvDepartments.ReadOnly = true;
            this.dgvDepartments.RowHeadersVisible = false;
            this.dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDepartments.Columns.Add("Code", "Department code");
            this.dgvDepartments.Columns.Add("Name", "Department name");
            this.dgvDepartments.Columns.Add("Manager", "Manager");
            this.dgvDepartments.Columns.Add("Active", "Active employees");
            this.dgvDepartments.Columns.Add("Description", "Description");

            this.Controls.Add(this.dgvDepartments);
            this.Controls.Add(this.pnlEntry);
        }
    }
}