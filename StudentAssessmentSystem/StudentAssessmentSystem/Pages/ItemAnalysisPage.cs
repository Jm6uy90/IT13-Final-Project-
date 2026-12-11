using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ItemAnalysisPage : BasePage
    {
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill };

        public ItemAnalysisPage() : base("Item Analysis", "Find out which questions worked well and which need a second look.")
        {
            grid.DataSource = SampleDataLoader.ItemStats();
            Theme.StyleGrid(grid);
            grid.CellFormatting += Grid_CellFormatting;
            if (grid.Columns["Advice"] != null) grid.Columns["Advice"].FillWeight = 250;
            if (grid.Columns["PValue"] != null) grid.Columns["PValue"].HeaderText = "P-value";
            if (grid.Columns["Question"] != null) grid.Columns["Question"].FillWeight = 180;

            var legend = new Label
            {
                Dock = DockStyle.Top, Height = 40, Font = Theme.Body, ForeColor = Theme.Muted,
                Text = "P = correct answers / total answers.   Easy: P above 0.75   |   Average: 0.25 to 0.75   |   Difficult: P below 0.25"
            };

            Body.Controls.Add(grid);
            Body.Controls.Add(legend);
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Interpretation") return;
            string text = e.Value as string;
            e.CellStyle.ForeColor = Theme.StatusColor(text);
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
    }
}
