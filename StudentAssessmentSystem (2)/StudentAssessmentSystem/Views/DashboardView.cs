using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();

            // sample data lang (design)
            gridUpcoming.Rows.Add("Midterm Exam", "Data Structures", "Dec 12, 2026");
            gridUpcoming.Rows.Add("Quiz 3", "Programming 2", "Dec 14, 2026");
            gridUpcoming.Rows.Add("Diagnostic Test", "Networking", "Dec 15, 2026");

            gridResults.Rows.Add("Quiz 2", "82%", "40 / 45");
            gridResults.Rows.Add("Prelim Exam", "75%", "35 / 45");
            gridResults.Rows.Add("Quiz 1", "88%", "43 / 45");

            gridAlerts.Rows.Add("Prelim Exam", "7", "What is polymorphism?", "0.15", "Too difficult");
            gridAlerts.Rows.Add("Quiz 2", "3", "Define encapsulation.", "0.92", "Too easy");
            gridAlerts.Rows.Add("Quiz 2", "9", "Which is a SOLID principle?", "0.88", "Too easy");
            foreach (DataGridViewRow r in gridAlerts.Rows)
                r.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
        }
    }
}
