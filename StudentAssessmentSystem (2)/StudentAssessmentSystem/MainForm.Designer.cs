namespace StudentAssessmentSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnTakeTest = new System.Windows.Forms.Button();
            this.btnItemAnalysis = new System.Windows.Forms.Button();
            this.btnTestAdmin = new System.Windows.Forms.Button();
            this.btnQuestionBank = new System.Windows.Forms.Button();
            this.btnCreateTest = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Size = new System.Drawing.Size(980, 670);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Size = new System.Drawing.Size(980, 50);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Name = "pnlTop";
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblWelcome.Location = new System.Drawing.Point(15, 14);
            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.Name = "lblWelcome";
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(220, 720);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            //
            // btnLogout
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.Location = new System.Drawing.Point(0, 0);
            this.btnLogout.Size = new System.Drawing.Size(220, 46);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.btnLogout.Name = "btnLogout";
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnReports.Location = new System.Drawing.Point(0, 0);
            this.btnReports.Size = new System.Drawing.Size(220, 46);
            this.btnReports.Text = "   Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            this.btnReports.Name = "btnReports";
            //
            // btnTakeTest
            //
            this.btnTakeTest.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTakeTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTakeTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakeTest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTakeTest.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnTakeTest.Location = new System.Drawing.Point(0, 0);
            this.btnTakeTest.Size = new System.Drawing.Size(220, 46);
            this.btnTakeTest.Text = "   Take Test";
            this.btnTakeTest.UseVisualStyleBackColor = false;
            this.btnTakeTest.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTakeTest.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTakeTest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTakeTest.FlatAppearance.BorderSize = 0;
            this.btnTakeTest.Click += new System.EventHandler(this.btnTakeTest_Click);
            this.btnTakeTest.Name = "btnTakeTest";
            //
            // btnItemAnalysis
            //
            this.btnItemAnalysis.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnItemAnalysis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnItemAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnItemAnalysis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnItemAnalysis.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnItemAnalysis.Location = new System.Drawing.Point(0, 0);
            this.btnItemAnalysis.Size = new System.Drawing.Size(220, 46);
            this.btnItemAnalysis.Text = "   Item Analysis";
            this.btnItemAnalysis.UseVisualStyleBackColor = false;
            this.btnItemAnalysis.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnItemAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnItemAnalysis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnItemAnalysis.FlatAppearance.BorderSize = 0;
            this.btnItemAnalysis.Click += new System.EventHandler(this.btnItemAnalysis_Click);
            this.btnItemAnalysis.Name = "btnItemAnalysis";
            //
            // btnTestAdmin
            //
            this.btnTestAdmin.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTestAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestAdmin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestAdmin.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnTestAdmin.Location = new System.Drawing.Point(0, 0);
            this.btnTestAdmin.Size = new System.Drawing.Size(220, 46);
            this.btnTestAdmin.Text = "   Test Administration";
            this.btnTestAdmin.UseVisualStyleBackColor = false;
            this.btnTestAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTestAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTestAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestAdmin.FlatAppearance.BorderSize = 0;
            this.btnTestAdmin.Click += new System.EventHandler(this.btnTestAdmin_Click);
            this.btnTestAdmin.Name = "btnTestAdmin";
            //
            // btnQuestionBank
            //
            this.btnQuestionBank.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnQuestionBank.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuestionBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuestionBank.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuestionBank.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnQuestionBank.Location = new System.Drawing.Point(0, 0);
            this.btnQuestionBank.Size = new System.Drawing.Size(220, 46);
            this.btnQuestionBank.Text = "   Question Bank";
            this.btnQuestionBank.UseVisualStyleBackColor = false;
            this.btnQuestionBank.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQuestionBank.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuestionBank.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuestionBank.FlatAppearance.BorderSize = 0;
            this.btnQuestionBank.Click += new System.EventHandler(this.btnQuestionBank_Click);
            this.btnQuestionBank.Name = "btnQuestionBank";
            //
            // btnCreateTest
            //
            this.btnCreateTest.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCreateTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateTest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateTest.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnCreateTest.Location = new System.Drawing.Point(0, 0);
            this.btnCreateTest.Size = new System.Drawing.Size(220, 46);
            this.btnCreateTest.Text = "   Create Test";
            this.btnCreateTest.UseVisualStyleBackColor = false;
            this.btnCreateTest.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCreateTest.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreateTest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateTest.FlatAppearance.BorderSize = 0;
            this.btnCreateTest.Click += new System.EventHandler(this.btnCreateTest_Click);
            this.btnCreateTest.Name = "btnCreateTest";
            //
            // btnCourses
            //
            this.btnCourses.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCourses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCourses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCourses.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCourses.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnCourses.Location = new System.Drawing.Point(0, 0);
            this.btnCourses.Size = new System.Drawing.Size(220, 46);
            this.btnCourses.Text = "   Subjects & Sections";
            this.btnCourses.UseVisualStyleBackColor = false;
            this.btnCourses.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCourses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCourses.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCourses.FlatAppearance.BorderSize = 0;
            this.btnCourses.Click += new System.EventHandler(this.btnCourses_Click);
            this.btnCourses.Name = "btnCourses";
            //
            // btnUsers
            //
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnUsers.Location = new System.Drawing.Point(0, 0);
            this.btnUsers.Size = new System.Drawing.Size(220, 46);
            this.btnUsers.Text = "   User Management";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            this.btnUsers.Name = "btnUsers";
            //
            // btnDashboard
            //
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(220, 46);
            this.btnDashboard.Text = "   Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnDashboard.Name = "btnDashboard";
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = false;
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblLogo.Size = new System.Drawing.Size(220, 60);
            this.lblLogo.Text = "SAS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogo.Name = "lblLogo";
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTop);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pnlSidebar);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnTakeTest);
            this.pnlSidebar.Controls.Add(this.btnItemAnalysis);
            this.pnlSidebar.Controls.Add(this.btnTestAdmin);
            this.pnlSidebar.Controls.Add(this.btnQuestionBank);
            this.pnlSidebar.Controls.Add(this.btnCreateTest);
            this.pnlSidebar.Controls.Add(this.btnCourses);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            //
            // MainForm
            //
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Assessment System";
            this.Name = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnTakeTest;
        private System.Windows.Forms.Button btnItemAnalysis;
        private System.Windows.Forms.Button btnTestAdmin;
        private System.Windows.Forms.Button btnQuestionBank;
        private System.Windows.Forms.Button btnCreateTest;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label lblLogo;
    }
}
