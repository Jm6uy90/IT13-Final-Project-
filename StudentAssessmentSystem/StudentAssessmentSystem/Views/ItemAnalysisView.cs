using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ItemAnalysisView : BaseView
    {
        public ItemAnalysisView() : base("Item Analysis")
        {
            Controls.Add(Ui.Lbl("Select Test", 20, 62, true));
            Controls.Add(Ui.Combo(20, 84, 300, "Prelim Exam - Data Structures", "Quiz 2 - Programming 2"));
            Controls.Add(Ui.Btn("Analyze", Ui.Primary, 335, 80, 110));
            Controls.Add(Ui.Btn("Export", Ui.Dark, 455, 80, 110));

            Controls.Add(Ui.Lbl("P = correct responses / total responses.   P > 0.75 Easy  |  0.25 - 0.75 Average  |  P < 0.25 Difficult",
                20, 128));

            DataGridView g = Ui.Grid(20, 155, 1060, 340, "Item #", "Question", "Correct", "Total", "P-value", "Interpretation");

            // sample data: item, question, correct, total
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
                int c = (int)d[2];
                int t = (int)d[3];
                double p = (double)c / t;
                string label = "Average";
                if (p > 0.75) { label = "Easy"; easy++; }
                else if (p < 0.25) { label = "Difficult"; diff++; }
                else avg++;

                int row = g.Rows.Add(d[0], d[1], c, t, p.ToString("0.00"), label);
                if (label != "Average")
                    g.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199); // highlight problematic
            }
            Controls.Add(g);

            Controls.Add(Ui.Lbl("Easy items: " + easy + "      Average items: " + avg + "      Difficult items: " + diff +
                "      (highlighted rows = need revision)", 20, 510, true));
        }
    }
}
