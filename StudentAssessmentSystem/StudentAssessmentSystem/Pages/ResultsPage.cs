using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ResultsPage : BasePage
    {
        private readonly Label lblCard = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14f), ForeColor = Theme.TextDark, TextAlign = ContentAlignment.MiddleLeft };
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill };

        public ResultsPage() : base("Results", "See how everyone did. Click a student to see their score card.")
        {
            var students = SampleDataLoader.Students();
            grid.DataSource = students;
            Theme.StyleGrid(grid);
            grid.SelectionChanged += (s, e) => UpdateCard();
            grid.CellFormatting += Grid_CellFormatting;

            var card = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(24, 0, 24, 0) };
            card.Controls.Add(lblCard);
            var gap = new Panel { Dock = DockStyle.Top, Height = 16 };

            Body.Controls.Add(grid);
            Body.Controls.Add(gap);
            Body.Controls.Add(card);
            UpdateCard();
        }

        private void UpdateCard()
        {
            if (grid.CurrentRow == null) { lblCard.Text = "Pick a student below."; return; }
            var s = grid.CurrentRow.DataBoundItem as Student;
            if (s == null) return;
            lblCard.Text = s.Name + " got " + s.Score + " out of " + s.Total + " (" + s.Percent + "%).  " +
                           (s.Percent >= 75 ? "Great job! \U0001F389" : "Needs a little extra support.");
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Remarks") return;
            e.CellStyle.ForeColor = (e.Value as string) == "Passed" ? Theme.Good : Theme.Bad;
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
    }
}
