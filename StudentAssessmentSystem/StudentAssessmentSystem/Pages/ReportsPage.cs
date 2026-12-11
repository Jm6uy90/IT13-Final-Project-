using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class ReportsPage : BasePage
    {
        private readonly ComboBox cboReport = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280, Font = Theme.Body };
        private readonly TextBox txtPreview = new TextBox
        {
            Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
            Dock = DockStyle.Fill, Font = new Font("Consolas", 10f), BackColor = Color.White, BorderStyle = BorderStyle.None
        };

        public ReportsPage() : base("Reports", "Pick a report, take a quick look, then save it.")
        {
            cboReport.Items.AddRange(new object[]
            {
                "Individual score report", "Class performance summary", "Item analysis report", "Test quality report"
            });
            cboReport.SelectedIndex = 0;
            cboReport.SelectedIndexChanged += (s, e) => ShowPreview();

            var btnCsv = new Button { Text = "Export CSV", Width = 140, Margin = new Padding(24, 0, 0, 0) };
            var btnPdf = new Button { Text = "Export PDF", Width = 140, Margin = new Padding(12, 0, 0, 0) };
            Theme.StyleButton(btnCsv);
            Theme.StyleButton(btnPdf, true);
            btnCsv.Click += ExportCsv_Click;
            btnPdf.Click += (s, e) => MessageBox.Show(
                "PDF export is coming in the next version. For now, you can save this report as CSV.",
                "Coming soon", MessageBoxButtons.OK, MessageBoxIcon.Information);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, WrapContents = false };
            bar.Controls.Add(new Label { Text = "Report:", AutoSize = true, Margin = new Padding(0, 9, 8, 0) });
            bar.Controls.Add(cboReport);
            bar.Controls.Add(btnCsv);
            bar.Controls.Add(btnPdf);

            var previewHolder = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };
            previewHolder.Controls.Add(txtPreview);

            Body.Controls.Add(previewHolder);
            Body.Controls.Add(bar);
            ShowPreview();
        }

        private List<string[]> BuildTable(string name)
        {
            var students = SampleDataLoader.Students();
            var items = SampleDataLoader.ItemStats();
            var pcts = students.Select(s => s.Percent).ToList();
            var rows = new List<string[]>();

            switch (name)
            {
                case "Individual score report":
                    rows.Add(new[] { "Name", "Section", "Score", "Percent", "Grade", "Remarks" });
                    foreach (var s in students)
                        rows.Add(new[] { s.Name, s.Section, s.Score + "/" + s.Total, s.Percent + "%", s.Grade, s.Remarks });
                    break;

                case "Class performance summary":
                    rows.Add(new[] { "Measure", "Value" });
                    if (pcts.Count == 0) { rows.Add(new[] { "Message", "Nothing here yet." }); break; }
                    rows.Add(new[] { "Students", students.Count.ToString() });
                    rows.Add(new[] { "Mean", Stats.Mean(pcts).ToString("0.0") + "%" });
                    rows.Add(new[] { "Median", Stats.Median(pcts).ToString("0.0") + "%" });
                    rows.Add(new[] { "Mode", Stats.Mode(pcts).ToString("0.0") + "%" });
                    rows.Add(new[] { "Standard deviation", Stats.StdDev(pcts).ToString("0.0") });
                    rows.Add(new[] { "Highest", pcts.Max() + "%" });
                    rows.Add(new[] { "Lowest", pcts.Min() + "%" });
                    rows.Add(new[] { "Passed (75% and up)", students.Count(s => s.Percent >= 75).ToString() });
                    rows.Add(new[] { "Needs support", students.Count(s => s.Percent < 75).ToString() });
                    break;

                case "Item analysis report":
                    rows.Add(new[] { "Item", "Question", "Correct", "Total", "P-value", "Interpretation" });
                    foreach (var i in items)
                        rows.Add(new[] { i.Item.ToString(), i.Question, i.Correct.ToString(), i.Total.ToString(), i.PValue.ToString("0.00"), i.Interpretation });
                    break;

                default: // Test quality report
                    rows.Add(new[] { "Measure", "Value" });
                    if (items.Count == 0) { rows.Add(new[] { "Message", "Nothing here yet." }); break; }
                    int flagged = items.Count(i => i.Interpretation != "Average");
                    rows.Add(new[] { "Total items", items.Count.ToString() });
                    rows.Add(new[] { "Easy items", items.Count(i => i.Interpretation == "Easy").ToString() });
                    rows.Add(new[] { "Average items", items.Count(i => i.Interpretation == "Average").ToString() });
                    rows.Add(new[] { "Difficult items", items.Count(i => i.Interpretation == "Difficult").ToString() });
                    rows.Add(new[] { "Items to review", flagged.ToString() });
                    rows.Add(new[] { "Average P-value", items.Average(i => i.PValue).ToString("0.00") });
                    rows.Add(new[] { "Overall", flagged * 10 <= items.Count * 3 ? "Good - most items are working well" : "Needs work - please review the flagged items" });
                    break;
            }
            return rows;
        }

        private void ShowPreview()
        {
            var rows = BuildTable(cboReport.SelectedItem.ToString());
            int cols = rows[0].Length;
            var widths = new int[cols];
            foreach (var r in rows)
                for (int i = 0; i < cols && i < r.Length; i++) widths[i] = Math.Max(widths[i], r[i].Length);

            var sb = new StringBuilder();
            sb.AppendLine(cboReport.SelectedItem.ToString().ToUpper());
            sb.AppendLine();
            for (int n = 0; n < rows.Count; n++)
            {
                string line = string.Join("   ", rows[n].Select((c, i) => c.PadRight(widths[i]))).TrimEnd();
                sb.AppendLine(line);
                if (n == 0) sb.AppendLine(new string('-', line.Length));
            }
            txtPreview.Text = sb.ToString();
        }

        private static string Csv(string v)
        {
            return (v.Contains(",") || v.Contains("\"")) ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;
        }

        private void ExportCsv_Click(object sender, EventArgs e)
        {
            string name = cboReport.SelectedItem.ToString();
            using (var dlg = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = name.Replace(' ', '_') + ".csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var lines = BuildTable(name).Select(r => string.Join(",", r.Select(Csv)));
                File.WriteAllLines(dlg.FileName, lines, Encoding.UTF8);
                MessageBox.Show("Saved! Your report is ready.", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
