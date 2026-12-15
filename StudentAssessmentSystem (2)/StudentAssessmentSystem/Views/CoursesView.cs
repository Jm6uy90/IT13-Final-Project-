using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class CoursesView : UserControl
    {
        public CoursesView()
        {
            InitializeComponent();
            gridSubjects.Rows.Add("IC217", "Data Structures", "3", "Maria Santos");
            gridSubjects.Rows.Add("CCE105", "Data Structures 2", "3", "Maria Santos");
            gridSections.Rows.Add("BSCpE 2A", "IC217", "Maria Santos", "35");
            gridSections.Rows.Add("BSCpE 2B", "IC217", "Maria Santos", "32");
            gridStudents.Rows.Add("2024-0001", "Juan Dela Cruz", "BSCpE 2A", "juan@school.edu");
            gridStudents.Rows.Add("2024-0002", "Ana Reyes", "BSCpE 2A", "ana@school.edu");
            gridTerms.Rows.Add("1st Semester", "2026-2027", "Aug 2026", "Dec 2026");
            gridTerms.Rows.Add("2nd Semester", "2026-2027", "Jan 2027", "May 2027");
        }

        // Parehas ang buttons sa tanang tabs, ang selected tab ang gamiton
        private DataGridView CurrentGrid()
        {
            return tabMain.SelectedTab.Controls.OfType<DataGridView>().First();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TabPage tp = tabMain.SelectedTab;
            List<string> values = tp.Controls.OfType<TextBox>().OrderBy(t => t.Top).Select(t => t.Text).ToList();
            if (values.Any(v => v == ""))
            {
                MessageBox.Show("Fill in all fields.");
                return;
            }
            DataGridView g = CurrentGrid();
            object[] row = new object[g.Columns.Count];
            for (int i = 0; i < row.Length; i++) row[i] = i < values.Count ? values[i] : "";
            g.Rows.Add(row);
            foreach (TextBox t in tp.Controls.OfType<TextBox>()) t.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Ui.UiOnly("Update record");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataGridView g = CurrentGrid();
            if (g.CurrentRow != null) g.Rows.Remove(g.CurrentRow);
        }
    }
}
