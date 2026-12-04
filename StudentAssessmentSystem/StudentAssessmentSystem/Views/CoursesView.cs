using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class CoursesView : BaseView
    {
        public CoursesView() : base("Subjects, Sections & Students")
        {
            TabControl tabs = new TabControl { Location = new Point(20, 60), Size = new Size(1060, 540) };
            tabs.TabPages.Add(MakeTab("Subjects", new[] { "Code", "Subject Name", "Units", "Teacher" },
                new object[][] {
                    new object[] { "IC217", "Data Structures", "3", "Maria Santos" },
                    new object[] { "CCE105", "Data Structures 2", "3", "Maria Santos" } },
                new[] { "Code", "Subject Name", "Units" }));
            tabs.TabPages.Add(MakeTab("Sections", new[] { "Section", "Subject", "Teacher", "Students" },
                new object[][] {
                    new object[] { "BSCpE 2A", "IC217", "Maria Santos", "35" },
                    new object[] { "BSCpE 2B", "IC217", "Maria Santos", "32" } },
                new[] { "Section Name", "Subject", "Teacher" }));
            tabs.TabPages.Add(MakeTab("Students", new[] { "Student ID", "Name", "Section", "Email" },
                new object[][] {
                    new object[] { "2024-0001", "Juan Dela Cruz", "BSCpE 2A", "juan@school.edu" },
                    new object[] { "2024-0002", "Ana Reyes", "BSCpE 2A", "ana@school.edu" } },
                new[] { "Student ID", "Full Name", "Section", "Email" }));
            tabs.TabPages.Add(MakeTab("Academic Terms", new[] { "Term", "School Year", "Start", "End" },
                new object[][] {
                    new object[] { "1st Semester", "2026-2027", "Aug 2026", "Dec 2026" },
                    new object[] { "2nd Semester", "2026-2027", "Jan 2027", "May 2027" } },
                new[] { "Term", "School Year", "Start Date" }));
            Controls.Add(tabs);
        }

        // Generic nga tab: grid sa wala, form sa tuo
        private TabPage MakeTab(string name, string[] cols, object[][] rows, string[] fields)
        {
            TabPage page = new TabPage(name) { BackColor = Color.White };
            DataGridView g = Ui.Grid(10, 10, 620, 440, cols);
            foreach (object[] r in rows) g.Rows.Add(r);
            page.Controls.Add(g);

            int y = 10;
            foreach (string f in fields)
            {
                page.Controls.Add(Ui.Lbl(f, 660, y, true));
                page.Controls.Add(Ui.Txt(660, y + 22, 300));
                y += 62;
            }
            page.Controls.Add(Ui.Btn("Add", Ui.Good, 660, y + 10, 95));
            page.Controls.Add(Ui.Btn("Update", Ui.Primary, 765, y + 10, 95));
            page.Controls.Add(Ui.Btn("Delete", Ui.Bad, 870, y + 10, 95));
            return page;
        }
    }
}
