using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ClassPerformancePage : BasePage
    {
        private class ChartPanel : Panel
        {
            public ChartPanel() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        private readonly int[] counts = new int[5];
        private readonly string[] labels = { "Below 60", "60-69", "70-79", "80-89", "90-100" };

        public ClassPerformancePage() : base("Class Performance", "A friendly look at how the whole class is doing.")
        {
            var students = SampleDataLoader.Students();
            var pcts = students.Select(s => s.Percent).ToList();

            foreach (double p in pcts)
            {
                int bin = p < 60 ? 0 : p < 70 ? 1 : p < 80 ? 2 : p < 90 ? 3 : 4;
                counts[bin]++;
            }

            var cards = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, WrapContents = false };
            cards.Controls.Add(Theme.StatCard("Mean", Stats.Mean(pcts).ToString("0.0") + "%", Theme.Primary));
            cards.Controls.Add(Theme.StatCard("Median", Stats.Median(pcts).ToString("0.0") + "%", Theme.Good));
            cards.Controls.Add(Theme.StatCard("Mode", Stats.Mode(pcts).ToString("0.0") + "%", Theme.Warn));
            cards.Controls.Add(Theme.StatCard("Standard deviation", Stats.StdDev(pcts).ToString("0.0"), Theme.Bad));

            // Histogram on the left, two lists on the right
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            var chart = new ChartPanel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 16, 0) };
            chart.Paint += (s, e) => DrawHistogram(e.Graphics, chart.ClientRectangle);
            layout.Controls.Add(chart, 0, 0);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            right.Controls.Add(MakeList("Top performers",
                students.OrderByDescending(s => s.Percent).Take(5).Select(s => s.Name + "  -  " + s.Percent + "%").ToArray()), 0, 0);
            var support = students.Where(s => s.Percent < 75).OrderBy(s => s.Percent).Select(s => s.Name + "  -  " + s.Percent + "%").ToArray();
            right.Controls.Add(MakeList("Students who may need support", support.Length == 0 ? new[] { "Everyone is doing well!" } : support), 0, 1);
            layout.Controls.Add(right, 1, 0);

            Body.Controls.Add(layout);
            Body.Controls.Add(cards);
        }

        private static Control MakeList(string title, string[] lines)
        {
            var p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 10) };
            var list = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = Theme.Body, ItemHeight = 24 };
            list.Items.AddRange(lines);
            p.Controls.Add(list);
            p.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 32, Font = Theme.Heading, ForeColor = Theme.TextDark });
            return p;
        }

        private void DrawHistogram(Graphics g, Rectangle r)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var titleFont = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (var textBrush = new SolidBrush(Theme.TextDark))
            using (var barBrush = new SolidBrush(Theme.Primary))
            using (var axisPen = new Pen(Theme.Border))
            using (var center = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString("Score distribution (number of students)", titleFont, textBrush, 16, 12);

                int left = 30, right = 20, top = 60, bottom = 40;
                var area = new Rectangle(left, top, r.Width - left - right, r.Height - top - bottom);
                if (area.Width < 50 || area.Height < 50) return;

                g.DrawLine(axisPen, area.Left, area.Bottom, area.Right, area.Bottom);

                int max = Math.Max(1, counts.Max());
                float slot = area.Width / (float)counts.Length;
                for (int i = 0; i < counts.Length; i++)
                {
                    float barW = slot * 0.6f;
                    float barH = counts[i] / (float)max * (area.Height - 24);
                    float x = area.Left + i * slot + (slot - barW) / 2f;
                    float y = area.Bottom - barH;

                    g.FillRectangle(barBrush, x, y, barW, barH);
                    g.DrawString(counts[i].ToString(), Theme.Body, textBrush, new RectangleF(x - 10, y - 24, barW + 20, 22), center);
                    g.DrawString(labels[i], Theme.Small, textBrush, new RectangleF(x - 20, area.Bottom + 6, barW + 40, 22), center);
                }
            }
        }
    }
}
