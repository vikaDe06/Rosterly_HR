using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rosterly_HR
{
    partial class MainForm
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblMenuHeader = new System.Windows.Forms.Label();
            this.lblSidebarSub = new System.Windows.Forms.Label();
            this.lblSidebarName = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 64);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(870, 616);
            this.pnlContent.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.pnlTopLine);
            this.pnlTop.Controls.Add(this.lblUserInfo);
            this.pnlTop.Controls.Add(this.lblPageTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(230, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(870, 64);
            this.pnlTop.TabIndex = 1;
            // 
            // pnlTopLine
            // 
            this.pnlTopLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 63);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(870, 1);
            this.pnlTopLine.TabIndex = 0;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUserInfo.Location = new System.Drawing.Point(1270, 22);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(240, 22);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "Signed in as HR Admin";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 14);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(500, 36);
            this.lblPageTitle.TabIndex = 2;
            this.lblPageTitle.Text = "Employees";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSidebar.Controls.Add(this.pictureBox1);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblMenuHeader);
            this.pnlSidebar.Controls.Add(this.lblSidebarSub);
            this.pnlSidebar.Controls.Add(this.lblSidebarName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 680);
            this.pnlSidebar.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(18, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 56);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnLogout.Location = new System.Drawing.Point(0, 636);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(230, 44);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Log out";
            // 
            // lblMenuHeader
            // 
            this.lblMenuHeader.AutoSize = true;
            this.lblMenuHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblMenuHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblMenuHeader.Location = new System.Drawing.Point(24, 96);
            this.lblMenuHeader.Name = "lblMenuHeader";
            this.lblMenuHeader.Size = new System.Drawing.Size(50, 19);
            this.lblMenuHeader.TabIndex = 8;
            this.lblMenuHeader.Text = "MENU";
            // 
            // lblSidebarSub
            // 
            this.lblSidebarSub.AutoSize = true;
            this.lblSidebarSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSidebarSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSidebarSub.Location = new System.Drawing.Point(86, 48);
            this.lblSidebarSub.Name = "lblSidebarSub";
            this.lblSidebarSub.Size = new System.Drawing.Size(121, 20);
            this.lblSidebarSub.TabIndex = 9;
            this.lblSidebarSub.Text = "HR Management";
            // 
            // lblSidebarName
            // 
            this.lblSidebarName.AutoSize = true;
            this.lblSidebarName.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblSidebarName.ForeColor = System.Drawing.Color.White;
            this.lblSidebarName.Location = new System.Drawing.Point(84, 22);
            this.lblSidebarName.Name = "lblSidebarName";
            this.lblSidebarName.Size = new System.Drawing.Size(124, 32);
            this.lblSidebarName.TabIndex = 10;
            this.lblSidebarName.Text = "ROSTERLY";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ROSTERLY";
            this.pnlTop.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }
        // Employee state for the dashboard (screenshot only)
        private void ApplyEmployeeState()
        {
            //btnEmployees.Text = "My details";
            //btnDepartments.Visible = false;
            //btnLeaveApprovals.Visible = false;

            //btnLeaveRequests.Location = new Point(12, 165);
            //btnAttendance.Location = new Point(12, 210);
            //btnPayroll.Location = new Point(12, 255);

            lblPageTitle.Text = "My details";

            Label lblUserInfo = new Label();
            lblUserInfo.AutoSize = false;
            lblUserInfo.Font = new Font("Segoe UI", 8.5F);
            lblUserInfo.ForeColor = Color.FromArgb(156, 163, 175);
            lblUserInfo.Location = new Point(16, 596);
            lblUserInfo.Size = new Size(206, 36);
            lblUserInfo.Text = "Priya Nair" + Environment.NewLine + "Employee";
            pnlSidebar.Controls.Add(lblUserInfo);
        }

        private Panel pnlContent;
        private Panel pnlTop;
        private Label lblPageTitle;
        private Label lblUserInfo;
        private Panel pnlTopLine;
        private Panel pnlSidebar;
        private Label lblSidebarName;
        private Label lblSidebarSub;
        private Label lblMenuHeader;
        private Button btnLogout;
        private PictureBox pictureBox1;
    }
}