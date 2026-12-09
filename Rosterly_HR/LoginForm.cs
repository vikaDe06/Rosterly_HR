using System;
using System.Windows.Forms;
using Rosterly_HR.Models;
using Rosterly_HR.Services;

namespace Rosterly_HR
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            AcceptButton = btnLogin;                      // pressing Enter clicks Log in
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
            lnkCreateAccount.Click += lnkCreateAccount_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Step 1: read the two boxes.
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Step 2: ask AuthService whether the login works.
            string message;
            User user = AuthService.Login(username, password, out message);

            // Step 3: if it failed, show the message and clear the password box.
            if (user == null)
            {
                lblMessage.ForeColor = AppTheme.Danger;
                lblMessage.Text = message;
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Step 4: remember the user, and close this form with OK.
            Session.CurrentUser = user;
            DialogResult = DialogResult.OK;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lnkCreateAccount_Click(object sender, EventArgs e)
        {
            SignUpForm form = new SignUpForm();
            form.ShowDialog(this);
            form.Dispose();
        }

        // The Designer still connects this handler, so keep it, even though it does nothing.
        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
    }
}