using System;
using System.Data;
using System.Windows.Forms;
using Rosterly_HR.Services;

namespace Rosterly_HR
{
    // The HR leave approval screen (A1 section 6.3.4).
    public partial class LeaveApprovalView : UserControl
    {
        // The pending requests from the database.
        private DataTable pending;

        // The request chosen on the screen. 0 means none.
        private int selectedId = 0;

        // True while we change the drop-down ourselves, so the change event does not run twice.
        private bool updating = false;

        public LeaveApprovalView()
        {
            InitializeComponent();

            txtDays.ReadOnly = true;
            dgvPending.CellClick += dgvPending_CellClick;
            cboRequestId.SelectedIndexChanged += cboRequestId_SelectedIndexChanged;
            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnClear.Click += btnClear_Click;

            RefreshGrid();
        }

        // Loads the pending requests into the grid and the Request ID drop-down.
        private void RefreshGrid()
        {
            pending = LeaveService.GetByStatus("Pending");

            dgvPending.Rows.Clear();
            foreach (DataRow row in pending.Rows)
            {
                int id = (int)row["LeaveRequestId"];
                DateTime start = Convert.ToDateTime(row["StartDate"]);
                DateTime end = Convert.ToDateTime(row["EndDate"]);
                DateTime submitted = Convert.ToDateTime(row["CreatedAt"]);

                int rowIndex = dgvPending.Rows.Add(
                    "LR-" + id.ToString("000"),
                    row["Employee"],
                    row["LeaveType"],
                    start.ToString("dd/MM/yyyy") + " to " + end.ToString("dd/MM/yyyy"),
                    row["WorkingDays"],
                    submitted.ToString("dd/MM/yyyy"));

                dgvPending.Rows[rowIndex].Tag = id;
            }

            // The Request ID drop-down shows "LR-001" but stores the number.
            DataTable choices = new DataTable();
            choices.Columns.Add("LeaveRequestId", typeof(int));
            choices.Columns.Add("Code", typeof(string));
            foreach (DataRow row in pending.Rows)
            {
                int id = (int)row["LeaveRequestId"];
                choices.Rows.Add(id, "LR-" + id.ToString("000"));
            }

            updating = true;
            cboRequestId.DataSource = null;
            cboRequestId.Items.Clear();
            cboRequestId.DataSource = choices;
            cboRequestId.DisplayMember = "Code";
            cboRequestId.ValueMember = "LeaveRequestId";
            cboRequestId.SelectedIndex = -1;
            updating = false;

            ClearDetails();
        }

        private void dgvPending_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id = (int)dgvPending.Rows[e.RowIndex].Tag;
            SelectRequest(id);
        }

        private void cboRequestId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (updating || cboRequestId.SelectedIndex < 0)
            {
                return;
            }

            int id = (int)cboRequestId.SelectedValue;
            SelectRequest(id);
        }

        // Shows the chosen request in the boxes below the grid.
        private void SelectRequest(int id)
        {
            DataRow[] found = pending.Select("LeaveRequestId = " + id);
            if (found.Length == 0)
            {
                return;
            }

            DataRow row = found[0];
            selectedId = id;

            // Choose the same request in the drop-down, without starting another change.
            updating = true;
            for (int i = 0; i < cboRequestId.Items.Count; i++)
            {
                DataRowView item = (DataRowView)cboRequestId.Items[i];
                if ((int)item["LeaveRequestId"] == id)
                {
                    cboRequestId.SelectedIndex = i;
                    break;
                }
            }
            updating = false;

            cboEmployee.Items.Clear();
            cboEmployee.Items.Add(row["Employee"].ToString());
            cboEmployee.SelectedIndex = 0;

            cboLeaveType.Items.Clear();
            cboLeaveType.Items.Add(row["LeaveType"].ToString());
            cboLeaveType.SelectedIndex = 0;

            txtDays.Text = row["WorkingDays"].ToString();
        }

        private void ClearDetails()
        {
            selectedId = 0;
            cboEmployee.Items.Clear();
            cboLeaveType.Items.Clear();
            txtDays.Clear();
            txtComment.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            updating = true;
            cboRequestId.SelectedIndex = -1;
            updating = false;
            ClearDetails();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Choose a request first.", "ROSTERLY");
                return;
            }

            // The admin id is saved with the decision, so we know who approved it.
            int adminId = Session.CurrentUser.AdminId ?? 0;

            string message;
            bool ok = LeaveService.Approve(selectedId, adminId, out message);
            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                RefreshGrid();
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Choose a request first.", "ROSTERLY");
                return;
            }

            int adminId = Session.CurrentUser.AdminId ?? 0;

            string message;
            bool ok = LeaveService.Reject(selectedId, adminId, txtComment.Text, out message);
            MessageBox.Show(message, "ROSTERLY");

            if (ok)
            {
                RefreshGrid();
            }
        }
    }
}