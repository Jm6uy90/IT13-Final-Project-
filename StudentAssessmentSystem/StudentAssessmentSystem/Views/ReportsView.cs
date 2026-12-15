using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ReportsView : BaseView
    {
        public ReportsView() : base("Reports & Performance Analytics")
        {
            Controls.Add(Ui.Lbl("Report Type", 20, 62, true));
            Controls.Add(Ui.Combo(20, 84, 300, "Class Performance Summary", "Item Analysis Report", "Test Quality Report",
                "Individual Score Report", "Progress Report"));
            Controls.Add(Ui.Btn("Generate", Ui.Primary, 335, 80, 110));
            Button pdf = Ui.Btn("Export PDF", Ui.Dark, 455, 80, 110);
            Button csv = Ui.Btn("Export CSV", Ui.Dark, 575, 80, 110);
            Button print = Ui.Btn("Print", Ui.Dark, 695, 80, 90);
            pdf.Click += (s, e) => Ui.UiOnly("Export to PDF");
            csv.Click += (s, e) => Ui.UiOnly("Export to CSV");
            print.Click += (s, e) => Ui.UiOnly("Print report");
            Controls.Add(pdf); Controls.Add(csv); Controls.Add(print);

            // statistics
            Panel stats = new Panel { Location = new Point(20, 135), Size = new Size(300, 230), BackColor = Color.White };
            stats.Controls.Add(Ui.Lbl("Class Statistics", 15, 12, true));
            string[] names = { "Mean", "Median", "Mode", "Std. Deviation", "Highest", "Lowest" };
            string[] vals = { "78.5", "80", "82", "8.4", "98", "52" };
            for (int i = 0; i < names.Length; i++)
            {
                stats.Controls.Add(Ui.Lbl(names[i], 15, 45 + i * 28));
                stats.Controls.Add(Ui.Lbl(vals[i], 200, 45 + i * 28, true));
            }
            Controls.Add(stats);

            // histogram (gi-drawing sa Paint)
            Panel hist = new Panel { Location = new Point(340, 135), Size = new Size(740, 230), BackColor = Color.White };
            hist.Paint += Hist_Paint;
            Controls.Add(hist);

            Controls.Add(Ui.Lbl("Student Performance by Topic", 20, 385, true));
            DataGridView g = Ui.Grid(20, 410, 520, 170, "Topic", "Score", "Remarks");
            g.Rows.Add("OOP", "88%", "Strength");
            g.Rows.Add("Sorting", "72%", "Average");
            g.Rows.Add("Searching", "55%", "Needs improvement");
            Controls.Add(g);

            Controls.Add(Ui.Lbl("Top Performers / Needs Intervention", 560, 385, true));
            DataGridView g2 = Ui.Grid(560, 410, 520, 170, "Student", "Score", "Status");
            g2.Rows.Add("Ana Reyes", "98%", "Top performer");
            g2.Rows.Add("Juan Dela Cruz", "95%", "Top performer");
            g2.Rows.Add("Pedro Cruz", "52%", "Needs intervention");
            Controls.Add(g2);
        }

        private void Hist_Paint(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;
            gr.DrawString("Score Distribution", new Font("Segoe UI", 9.5f, FontStyle.Bold), Brushes.Black, 15, 12);
            string[] bins = { "0-59", "60-69", "70-79", "80-89", "90-100" };
            int[] counts = { 4, 9, 16, 13, 6 };
            int baseY = 195;
            for (int i = 0; i < bins.Length; i++)
            {
                int h = counts[i] * 8;
                int x = 60 + i * 130;
                using (SolidBrush b = new SolidBrush(Ui.Primary))
                    gr.FillRectangle(b, x, baseY - h, 90, h);
                gr.DrawString(counts[i].ToString(), new Font("Segoe UI", 9), Brushes.Black, x + 35, baseY - h - 18);
                gr.DrawString(bins[i], new Font("Segoe UI", 9), Brushes.Black, x + 25, baseY + 4);
            }
            gr.DrawLine(Pens.Gray, 50, baseY, 700, baseY);
        }
    }
}
