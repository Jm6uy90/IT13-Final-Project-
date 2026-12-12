using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class MainForm : Form
    {
        private Button activeButton;

        public MainForm(string role, string userName)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + userName + "  (" + role + ")";

            // Ang menu depende sa role
            bool admin = role == "Admin";
            bool teacher = role == "Teacher";
            bool student = role == "Student";

            btnUsers.Visible = admin;
            btnCourses.Visible = admin;
            btnCreateTest.Visible = admin || teacher;
            btnQuestionBank.Visible = admin || teacher;
            btnTestAdmin.Visible = admin || teacher;
            btnItemAnalysis.Visible = admin || teacher;
            btnTakeTest.Visible = student;

            Navigate(btnDashboard, new DashboardView());
        }

        // Ipakita ang view sa content panel
        private void Navigate(Button clicked, UserControl view)
        {
            if (activeButton != null) activeButton.BackColor = Ui.Dark;
            activeButton = clicked;
            activeButton.BackColor = Ui.Primary;

            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.RemoveAt(0);
                old.Dispose();
            }
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }

        private void btnDashboard_Click(object sender, EventArgs e) { Navigate((Button)sender, new DashboardView()); }
        private void btnUsers_Click(object sender, EventArgs e) { Navigate((Button)sender, new UsersView()); }
        private void btnCourses_Click(object sender, EventArgs e) { Navigate((Button)sender, new CoursesView()); }
        private void btnCreateTest_Click(object sender, EventArgs e) { Navigate((Button)sender, new TestCreationView()); }
        private void btnQuestionBank_Click(object sender, EventArgs e) { Navigate((Button)sender, new QuestionBankView()); }
        private void btnTestAdmin_Click(object sender, EventArgs e) { Navigate((Button)sender, new TestAdminView()); }
        private void btnItemAnalysis_Click(object sender, EventArgs e) { Navigate((Button)sender, new ItemAnalysisView()); }
        private void btnTakeTest_Click(object sender, EventArgs e) { Navigate((Button)sender, new TakeTestView()); }
        private void btnReports_Click(object sender, EventArgs e) { Navigate((Button)sender, new ReportsView()); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
