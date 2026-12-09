using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class LeaveApprovalView
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvPending;
        private Panel pnlEntry;
        private Label lblRequestId;
        private ComboBox cboRequestId;
        private Label lblEmployee;
        private ComboBox cboEmployee;
        private Label lblLeaveType;
        private ComboBox cboLeaveType;
        private Label lblDays;
        private TextBox txtDays;
        private Label lblComment;
        private TextBox txtComment;
        private Button btnApprove;
        private Button btnReject;
        private Button btnClear;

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
            this.dgvPending = new DataGridView();
            this.pnlEntry = new Panel();
            this.lblRequestId = new Label();
            this.cboRequestId = new ComboBox();
            this.lblEmployee = new Label();
            this.cboEmployee = new ComboBox();
            this.lblLeaveType = new Label();
            this.cboLeaveType = new ComboBox();
            this.lblDays = new Label();
            this.txtDays = new TextBox();
            this.lblComment = new Label();
            this.txtComment = new TextBox();
            this.btnApprove = new Button();
            this.btnReject = new Button();
            this.btnClear = new Button();

            // UserControl
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5F);
            this.Size = new Size(842, 560);

            // Row 1
            this.lblRequestId.AutoSize = true;
            this.lblRequestId.Location = new Point(16, 14);
            this.lblRequestId.Text = "Request ID";
            this.cboRequestId.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRequestId.Items.AddRange(new object[] { "LR-001", "LR-002" });
            this.cboRequestId.Location = new Point(16, 34);
            this.cboRequestId.Size = new Size(260, 28);

            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new Point(290, 14);
            this.lblEmployee.Text = "Employee";
            this.cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboEmployee.Items.AddRange(new object[] { "Rashid Khan", "Amina Al Mansoori" });
            this.cboEmployee.Location = new Point(290, 34);
            this.cboEmployee.Size = new Size(260, 28);

            this.lblLeaveType.AutoSize = true;
            this.lblLeaveType.Location = new Point(564, 14);
            this.lblLeaveType.Text = "Leave type";
            this.cboLeaveType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLeaveType.Items.AddRange(new object[] { "Sick", "Annual", "Unpaid", "Emergency" });
            this.cboLeaveType.Location = new Point(564, 34);
            this.cboLeaveType.Size = new Size(260, 28);

            // Row 2
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new Point(16, 72);
            this.lblDays.Text = "Working days (calculated)";
            this.txtDays.Location = new Point(16, 92);
            this.txtDays.ReadOnly = true;
            this.txtDays.Size = new Size(260, 28);

            this.lblComment.AutoSize = true;
            this.lblComment.Location = new Point(290, 72);
            this.lblComment.Text = "Approver comment";
            this.txtComment.Location = new Point(290, 92);
            this.txtComment.Size = new Size(534, 28);

            // Buttons
            this.btnApprove.BackColor = Color.FromArgb(0, 150, 136);
            this.btnApprove.FlatStyle = FlatStyle.Flat;
            this.btnApprove.ForeColor = Color.White;
            this.btnApprove.Location = new Point(16, 140);
            this.btnApprove.Size = new Size(120, 34);
            this.btnApprove.Text = "Approve";

            this.btnReject.FlatStyle = FlatStyle.Flat;
            this.btnReject.Location = new Point(146, 140);
            this.btnReject.Size = new Size(120, 34);
            this.btnReject.Text = "Reject";

            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Location = new Point(276, 140);
            this.btnClear.Size = new Size(120, 34);
            this.btnClear.Text = "Clear";

            // Input panel (top)
            this.pnlEntry.BackColor = Color.White;
            this.pnlEntry.Controls.Add(this.lblRequestId);
            this.pnlEntry.Controls.Add(this.cboRequestId);
            this.pnlEntry.Controls.Add(this.lblEmployee);
            this.pnlEntry.Controls.Add(this.cboEmployee);
            this.pnlEntry.Controls.Add(this.lblLeaveType);
            this.pnlEntry.Controls.Add(this.cboLeaveType);
            this.pnlEntry.Controls.Add(this.lblDays);
            this.pnlEntry.Controls.Add(this.txtDays);
            this.pnlEntry.Controls.Add(this.lblComment);
            this.pnlEntry.Controls.Add(this.txtComment);
            this.pnlEntry.Controls.Add(this.btnApprove);
            this.pnlEntry.Controls.Add(this.btnReject);
            this.pnlEntry.Controls.Add(this.btnClear);
            this.pnlEntry.Dock = DockStyle.Top;
            this.pnlEntry.Size = new Size(842, 190);

            // Grid: pending requests (fills the rest)
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPending.BackgroundColor = Color.White;
            this.dgvPending.BorderStyle = BorderStyle.None;
            this.dgvPending.ColumnHeadersHeight = 34;
            this.dgvPending.Dock = DockStyle.Fill;
            this.dgvPending.MultiSelect = false;
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersVisible = false;
            this.dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Columns.Add("Id", "Request ID");
            this.dgvPending.Columns.Add("Employee", "Employee");
            this.dgvPending.Columns.Add("Type", "Leave type");
            this.dgvPending.Columns.Add("Period", "Period");
            this.dgvPending.Columns.Add("Days", "Working days");
            this.dgvPending.Columns.Add("Submitted", "Submitted on");

            this.Controls.Add(this.dgvPending);
            this.Controls.Add(this.pnlEntry);
        }
    }
}