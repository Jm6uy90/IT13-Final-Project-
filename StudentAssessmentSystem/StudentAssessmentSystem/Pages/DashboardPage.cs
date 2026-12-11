using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class DashboardPage : BasePage
    {
        public DashboardPage() : base("Dashboard", "Good to see you! Here is what is happening today.")
        {
            var tests = SampleDataLoader.Tests();
            var students = SampleDataLoader.Students();
            var items = SampleDataLoader.ItemStats();
            var flagged = items.Where(i => i.Interpretation != "Average").ToList();
            double avg = students.Count == 0 ? 0 : students.Average(s => s.Percent);

            // Two grids side by side
            var grids = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grids.Controls.Add(Section("Upcoming tests",
                tests.Select(t => new { Test = t.Title, t.Subject, t.Date }).ToList()), 0, 0);
            grids.Controls.Add(Section("Recent results",
                students.Take(8).Select(s => new { s.Name, s.Score, s.Grade }).ToList()), 1, 0);

            // Alert box at the bottom
            string message = flagged.Count == 0
                ? "All items look healthy. Nice work!"
                : "Heads up: " + flagged.Count + " item(s) need a second look - " +
                  string.Join(", ", flagged.Select(i => "Item " + i.Item + " (" + i.Interpretation.ToLower() + ")")) + ".";
            var alertHolder = new Panel { Dock = DockStyle.Bottom, Height = 84, Padding = new Padding(0, 20, 0, 0) };
            alertHolder.Controls.Add(new Label
            {
                Text = "   " + message, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                BackColor = ColorTranslator.FromHtml("#FEF3C7"), ForeColor = ColorTranslator.FromHtml("#92400E"),
                Font = Theme.Body
            });

            // Stat cards on top
            var cards = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, WrapContents = false };
            cards.Controls.Add(Theme.StatCard("Upcoming tests", tests.Count.ToString(), Theme.Primary));
            cards.Controls.Add(Theme.StatCard("Students", students.Count.ToString(), Theme.Good));
            cards.Controls.Add(Theme.StatCard("Average score", avg.ToString("0.0") + "%", Theme.Warn));
            cards.Controls.Add(Theme.StatCard("Items to review", flagged.Count.ToString(), Theme.Bad));

            Body.Controls.Add(grids);
            Body.Controls.Add(alertHolder);
            Body.Controls.Add(cards);
        }

        private static Control Section(string title, object data)
        {
            var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
            var g = new DataGridView { Dock = DockStyle.Fill, DataSource = data };
            Theme.StyleGrid(g);
            var l = new Label { Text = title, Dock = DockStyle.Top, Height = 34, Font = Theme.Heading, ForeColor = Theme.TextDark };
            p.Controls.Add(g);
            p.Controls.Add(l);
            return p;
        }
    }
}
