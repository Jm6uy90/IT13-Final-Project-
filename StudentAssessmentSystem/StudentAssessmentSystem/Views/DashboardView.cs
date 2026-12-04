using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class DashboardView : BaseView
    {
        public DashboardView() : base("Dashboard")
        {
            Controls.Add(Ui.Card("Total Tests", "12", Ui.Primary, 20, 60));
            Controls.Add(Ui.Card("Students", "148", Ui.Good, 240, 60));
            Controls.Add(Ui.Card("Avg. Score", "78.5%", Ui.Warn, 460, 60));
            Controls.Add(Ui.Card("Poor Items", "5", Ui.Bad, 680, 60));

            Controls.Add(Ui.Lbl("Upcoming Tests", 20, 165, true));
            DataGridView g1 = Ui.Grid(20, 190, 520, 170, "Test", "Subject", "Date");
            g1.Rows.Add("Midterm Exam", "Data Structures", "Dec 12, 2026");
            g1.Rows.Add("Quiz 3", "Programming 2", "Dec 14, 2026");
            g1.Rows.Add("Diagnostic Test", "Networking", "Dec 15, 2026");
            Controls.Add(g1);

            Controls.Add(Ui.Lbl("Recent Test Results", 560, 165, true));
            DataGridView g2 = Ui.Grid(560, 190, 520, 170, "Test", "Average", "Passed");
            g2.Rows.Add("Quiz 2", "82%", "40 / 45");
            g2.Rows.Add("Prelim Exam", "75%", "35 / 45");
            g2.Rows.Add("Quiz 1", "88%", "43 / 45");
            Controls.Add(g2);

            Controls.Add(Ui.Lbl("Item Analysis Alerts (Poor Items)", 20, 385, true));
            DataGridView g3 = Ui.Grid(20, 410, 1060, 170, "Test", "Item #", "Question", "P-value", "Issue");
            g3.Rows.Add("Prelim Exam", "7", "What is polymorphism?", "0.15", "Too difficult");
            g3.Rows.Add("Quiz 2", "3", "Define encapsulation.", "0.92", "Too easy");
            g3.Rows.Add("Quiz 2", "9", "Which is a SOLID principle?", "0.88", "Too easy");
            foreach (DataGridViewRow r in g3.Rows) r.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
            Controls.Add(g3);
        }
    }
}
