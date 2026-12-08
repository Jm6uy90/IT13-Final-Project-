using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            pnlHist.Paint += PnlHist_Paint;

            gridTopics.Rows.Add("OOP", "88%", "Strength");
            gridTopics.Rows.Add("Sorting", "72%", "Average");
            gridTopics.Rows.Add("Searching", "55%", "Needs improvement");

            gridTop.Rows.Add("Ana Reyes", "98%", "Top performer");
            gridTop.Rows.Add("Juan Dela Cruz", "95%", "Top performer");
            gridTop.Rows.Add("Pedro Cruz", "52%", "Needs intervention");
        }

        // Score distribution (gi-drawing sa panel)
        private void PnlHist_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            string[] bins = { "0-59", "60-69", "70-79", "80-89", "90-100" };
            int[] counts = { 4, 9, 16, 13, 6 };
            int baseY = 195;

            g.DrawString("Score Distribution", new Font("Segoe UI", 9.5f, FontStyle.Bold), Brushes.Black, 15, 12);
            for (int i = 0; i < bins.Length; i++)
            {
                int h = counts[i] * 8;
                int x = 50 + i * 110;
                using (SolidBrush b = new SolidBrush(Ui.Primary))
                    g.FillRectangle(b, x, baseY - h, 80, h);
                g.DrawString(counts[i].ToString(), new Font("Segoe UI", 9), Brushes.Black, x + 30, baseY - h - 18);
                g.DrawString(bins[i], new Font("Segoe UI", 9), Brushes.Black, x + 20, baseY + 4);
            }
            g.DrawLine(Pens.Gray, 40, baseY, 580, baseY);
        }

        private void btnGenerate_Click(object sender, EventArgs e) { Ui.UiOnly("Generate: " + cboReport.Text); }
        private void btnPdf_Click(object sender, EventArgs e) { Ui.UiOnly("Export to PDF"); }
        private void btnCsv_Click(object sender, EventArgs e) { Ui.UiOnly("Export to CSV"); }
        private void btnPrint_Click(object sender, EventArgs e) { Ui.UiOnly("Print report"); }
    }
}
