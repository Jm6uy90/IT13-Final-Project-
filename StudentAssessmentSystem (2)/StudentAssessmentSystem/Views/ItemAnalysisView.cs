using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class ItemAnalysisView : UserControl
    {
        public ItemAnalysisView()
        {
            InitializeComponent();
            LoadItems();
        }

        // sample data: item, question, correct, total
        private void LoadItems()
        {
            gridItems.Rows.Clear();
            object[][] data =
            {
                new object[] { 1, "What is encapsulation?", 18, 20 },
                new object[] { 2, "Which sorting is O(n log n)?", 12, 20 },
                new object[] { 3, "Define abstraction.", 19, 20 },
                new object[] { 4, "What is a stack?", 10, 20 },
                new object[] { 5, "What is polymorphism?", 3, 20 },
                new object[] { 6, "Big-O of binary search?", 14, 20 }
            };

            int easy = 0, avg = 0, diff = 0;
            foreach (object[] d in data)
            {
                int correct = (int)d[2];
                int total = (int)d[3];
                double p = (double)correct / total;

                string label = "Average";
                if (p > 0.75) { label = "Easy"; easy++; }
                else if (p < 0.25) { label = "Difficult"; diff++; }
                else avg++;

                int row = gridItems.Rows.Add(d[0], d[1], correct, total, p.ToString("0.00"), label);
                if (label != "Average")
                    gridItems.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199); // highlight problematic
            }

            lblSummary.Text = "Easy: " + easy + "      Average: " + avg + "      Difficult: " + diff +
                "      (highlighted rows = need revision)";
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            Ui.UiOnly("Export item analysis");
        }
    }
}
