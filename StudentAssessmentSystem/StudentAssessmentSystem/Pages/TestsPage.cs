using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class TestsPage : BasePage
    {
        private readonly BindingList<TestInfo> tests;

        public TestsPage() : base("Tests", "Create and manage your quizzes and exams.")
        {
            tests = new BindingList<TestInfo>(SampleDataLoader.Tests());

            var grid = new DataGridView { Dock = DockStyle.Fill, DataSource = tests };
            Theme.StyleGrid(grid);

            var bar = new Panel { Dock = DockStyle.Top, Height = 54 };
            var add = new Button { Text = "+ Create test", Width = 160, Location = new Point(0, 2) };
            Theme.StyleButton(add);
            add.Click += (s, e) =>
            {
                using (var f = new CreateTestForm())
                {
                    if (f.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        tests.Insert(0, f.Result);
                        MessageBox.Show("Done! Your test was added to the list.", "Test created",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };
            bar.Controls.Add(add);

            Body.Controls.Add(grid);
            Body.Controls.Add(bar);
        }
    }
}
