using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    public partial class MainForm : Form
    {
        // Where the next menu button goes. Each button is 46 pixels below the one before it.
        private int nextButtonTop = 150;

        public MainForm()
        {
            InitializeComponent();

            RemoveOldDesignerControls();

            lblUserInfo.Text = Session.CurrentUser.Username + Environment.NewLine +
                               (Session.IsAdmin() ? "HR Admin" : "Employee");

            btnLogout.Click += btnLogout_Click;

            // The menu depends on the role (A1 section 6).
            if (Session.IsAdmin())
            {
                AddMenuButton("Employees");
                AddMenuButton("Departments");
                AddMenuButton("Leave requests");
                AddMenuButton("Leave approvals");
                AddMenuButton("Attendance");
                AddMenuButton("Payroll");
                ShowScreen("Employees");
            }
            else
            {
                AddMenuButton("My details");
                AddMenuButton("Leave requests");
                AddMenuButton("Attendance");
                AddMenuButton("Payroll");
                ShowScreen("My details");
            }
        }

        // Removes the old menu buttons and any user controls sitting on the form. Keeps Log out.
        private void RemoveOldDesignerControls()
        {
            for (int i = pnlSidebar.Controls.Count - 1; i >= 0; i--)
            {
                Control c = pnlSidebar.Controls[i];
                if (c is Button && c != btnLogout)
                {
                    pnlSidebar.Controls.RemoveAt(i);
                }
            }

            for (int i = Controls.Count - 1; i >= 0; i--)
            {
                if (Controls[i] is UserControl)
                {
                    Controls.RemoveAt(i);
                }
            }
        }

        // Makes one menu button in the sidebar.
        private void AddMenuButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Left = 0;
            button.Top = nextButtonTop;
            button.Width = pnlSidebar.Width;
            button.Height = 44;
            button.BackColor = Color.FromArgb(31, 41, 55);   // the navy from your design
            button.ForeColor = Color.White;                  // white text
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Click += (sender, args) => ShowScreen(text);

            pnlSidebar.Controls.Add(button);
            nextButtonTop = nextButtonTop + 46;
        }

        // Shows the screen for one menu item in the main area.
        private void ShowScreen(string title)
        {
            lblPageTitle.Text = title;
            pnlContent.Controls.Clear();

            UserControl screen = CreateScreen(title);

            if (screen == null)
            {
                Label note = new Label();
                note.Text = title + " is built in Part 3.";
                note.AutoSize = true;
                note.Location = new Point(20, 20);
                pnlContent.Controls.Add(note);
                return;
            }

            screen.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(screen);
        }

        // Picks the designer view for each HR menu item. Employee items return null for now.
        // Picks the view for each menu item. The same view class works for HR and for employees.
        private UserControl CreateScreen(string title)
        {
            if (Session.IsAdmin())
            {
                if (title == "Employees") return new EmployeeView();
                if (title == "Departments") return new DepartmentView();
                if (title == "Leave requests") return new LeaveRequestView();
                if (title == "Leave approvals") return new LeaveApprovalView();
                if (title == "Attendance") return new AttendanceView();
                if (title == "Payroll") return new PayrollView();
            }
            else
            {
                if (title == "My details") return new EmployeeView();
                if (title == "Leave requests") return new LeaveRequestView();
                if (title == "Attendance") return new AttendanceView();
                if (title == "Payroll") return new PayrollView();
            }

            return null;
        }

        private void btnLogout_Click(object sender, EventArgs args)
        {
            Session.CurrentUser = null;
            DialogResult = DialogResult.Retry;   // Program.cs shows the login form again
        }
    }
}