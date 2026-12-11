using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class QuestionsPage : BasePage
    {
        private readonly List<QuestionInfo> all;
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill };
        private readonly ComboBox filter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Font = Theme.Body };

        public QuestionsPage() : base("Question Bank", "Keep all your questions in one tidy place and reuse them anytime.")
        {
            all = SampleDataLoader.Questions();
            Theme.StyleGrid(grid);

            filter.Items.AddRange(new object[] { "All", "Easy", "Average", "Difficult" });
            filter.SelectedIndex = 0;
            filter.SelectedIndexChanged += (s, e) => Reload();

            var add = new Button { Text = "+ Add question", Width = 170, Margin = new Padding(30, 0, 0, 0) };
            Theme.StyleButton(add);
            add.Click += (s, e) =>
            {
                string nextId = "Q" + (all.Count + 1).ToString("000");
                var topics = all.Select(q => q.Topic).Distinct();
                using (var f = new AddQuestionForm(nextId, topics))
                {
                    if (f.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        all.Add(f.Result);
                        Reload();
                        MessageBox.Show("Nice! Your question was added to the bank.", "Question saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, WrapContents = false };
            bar.Controls.Add(new Label { Text = "Show:", AutoSize = true, Margin = new Padding(0, 9, 8, 0) });
            bar.Controls.Add(filter);
            bar.Controls.Add(add);

            Body.Controls.Add(grid);
            Body.Controls.Add(bar);
            Reload();
        }

        private void Reload()
        {
            string pick = filter.SelectedItem.ToString();
            grid.DataSource = (pick == "All" ? all : all.Where(q => q.Difficulty == pick)).ToList();
            if (grid.Columns["Text"] != null)
            {
                grid.Columns["Text"].HeaderText = "Question";
                grid.Columns["Text"].FillWeight = 300;
            }
        }
    }
}
