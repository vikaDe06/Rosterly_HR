using System;
using System.Windows.Forms;
using Rosterly_HR.Services;

namespace Rosterly_HR
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();

            btnCreateAccount.Click += btnCreateAccount_Click;
            lnkBackToLogin.Click += lnkBackToLogin_Click;

            LoadDepartments();
        }

        // Fills the Department drop-down with the active departments.
        private void LoadDepartments()
        {
            cboDepartment.DataSource = null;
            cboDepartment.Items.Clear();                    // removes the sample items from the Designer
            cboDepartment.DataSource = DepartmentService.GetActiveDepartments();
            cboDepartment.DisplayMember = "Name";           // what the user sees
            cboDepartment.ValueMember = "DepartmentId";     // what the program uses
            cboDepartment.SelectedIndex = -1;               // nothing selected at first
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Step 1: check the boxes on this form.
            if (txtFullName.Text.Trim() == "" || txtUsername.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" || txtJobTitle.Text.Trim() == "")
            {
                ShowError("Fill in every field marked with *.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowError("Passwords do not match.");
                return;
            }

            if (cboDepartment.SelectedIndex < 0)
            {
                ShowError("Choose a department.");
                return;
            }

            // Step 2: ask AuthService to save the account.
            int departmentId = (int)cboDepartment.SelectedValue;
            string message;
            bool created = AuthService.Register(
                txtFullName.Text,
                txtUsername.Text,
                txtEmail.Text,
                txtPassword.Text,
                txtJobTitle.Text,
                departmentId,
                out message);

            // Step 3: show the result.
            if (!created)
            {
                ShowError(message);
                return;
            }

            MessageBox.Show(message, "ROSTERLY", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void lnkBackToLogin_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowError(string message)
        {
            lblFormMessage.ForeColor = AppTheme.Danger;
            lblFormMessage.Text = message;
        }
    }
}