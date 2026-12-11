using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class TakeTestPage : BasePage
    {
        private readonly List<ExamQuestion> qs;
        private readonly string[] answers;
        private int index;
        private int secondsLeft = 15 * 60;
        private bool loading;
        private readonly Timer timer = new Timer { Interval = 1000 };

        private readonly Label lblProgress = new Label { Dock = DockStyle.Left, AutoSize = true, Font = Theme.Heading };
        private readonly Label lblTimer = new Label { Dock = DockStyle.Right, AutoSize = true, Font = Theme.Heading };
        private readonly ProgressBar bar = new ProgressBar { Dock = DockStyle.Fill, Style = ProgressBarStyle.Continuous };
        private readonly Label lblQuestion = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 15f), ForeColor = Theme.TextDark };
        private readonly FlowLayoutPanel options = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        private readonly RadioButton[] rb = new RadioButton[4];
        private readonly Button btnPrev = new Button { Text = "< Previous", Width = 140 };
        private readonly Button btnNext = new Button { Text = "Next >", Width = 140 };
        private readonly Button btnSubmit = new Button { Text = "Submit test", Width = 160 };
        private readonly FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };

        public TakeTestPage() : base("Quiz 3 - Arrays", "Take your time and do your best!")
        {
            qs = SampleDataLoader.ExamQuestions();
            if (qs.Count == 0)
            {
                Body.Controls.Add(new Label { Text = "No questions found yet. Add some in the Question Bank.", Dock = DockStyle.Top, Height = 40 });
                return;
            }
            answers = new string[qs.Count];

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var status = new Panel { Dock = DockStyle.Fill };
            status.Controls.Add(lblProgress);
            status.Controls.Add(lblTimer);
            table.Controls.Add(status, 0, 0);

            bar.Maximum = qs.Count;
            bar.Margin = new Padding(3, 6, 3, 6);
            table.Controls.Add(bar, 0, 1);
            table.Controls.Add(lblQuestion, 0, 2);

            for (int i = 0; i < 4; i++)
            {
                int pos = i;
                rb[i] = new RadioButton { Width = 720, Height = 46, Font = new Font("Segoe UI", 13f), Cursor = Cursors.Hand };
                rb[i].CheckedChanged += (s, e) =>
                {
                    if (loading || !((RadioButton)s).Checked) return;
                    answers[index] = "ABCD"[pos].ToString();
                };
                options.Controls.Add(rb[i]);
            }
            table.Controls.Add(options, 0, 3);

            Theme.StyleButton(btnPrev, true);
            Theme.StyleButton(btnNext);
            Theme.StyleButton(btnSubmit);
            btnPrev.Click += (s, e) => { index--; LoadQuestion(); };
            btnNext.Click += (s, e) => { index++; LoadQuestion(); };
            btnSubmit.Click += Submit_Click;
            buttons.Controls.Add(btnPrev);
            buttons.Controls.Add(btnNext);
            buttons.Controls.Add(btnSubmit);
            table.Controls.Add(buttons, 0, 4);

            Body.Controls.Add(table);

            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateTimerLabel();
            LoadQuestion();
        }

        private void LoadQuestion()
        {
            loading = true;
            var q = qs[index];
            lblProgress.Text = "Question " + (index + 1) + " of " + qs.Count;
            bar.Value = index + 1;
            lblQuestion.Text = q.Text;

            string[] texts = { q.A, q.B, q.C, q.D };
            for (int i = 0; i < 4; i++)
            {
                rb[i].Text = "  " + "ABCD"[i] + ".   " + texts[i];
                rb[i].Checked = answers[index] == "ABCD"[i].ToString();
            }

            btnPrev.Enabled = index > 0;
            btnNext.Visible = index < qs.Count - 1;
            btnSubmit.Visible = index == qs.Count - 1;
            loading = false;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            UpdateTimerLabel();
            if (secondsLeft <= 0) Finish(true);
        }

        private void UpdateTimerLabel()
        {
            lblTimer.Text = "Time left: " + (secondsLeft / 60).ToString("00") + ":" + (secondsLeft % 60).ToString("00");
            lblTimer.ForeColor = secondsLeft <= 120 ? Theme.Bad : Theme.TextDark;
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            int answered = answers.Count(a => a != null);
            var ask = MessageBox.Show(
                "Ready to submit? You answered " + answered + " of " + qs.Count + " questions.\nYou can't change your answers after this.",
                "Submit test", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes) Finish(false);
        }

        private void Finish(bool timeUp)
        {
            timer.Stop();
            int score = 0;
            var missed = new List<int>();
            for (int i = 0; i < qs.Count; i++)
            {
                if (answers[i] == qs[i].Answer) score++;
                else missed.Add(i + 1);
            }

            double pct = score * 100.0 / qs.Count;
            string msg = (timeUp ? "Time is up! Your answers were submitted automatically.\n\n" : "")
                + "You got " + score + " out of " + qs.Count + " (" + pct.ToString("0") + "%).\n"
                + (pct >= 75 ? "Great job! \U0001F389" : "Good effort! Review the topics you missed and try again.");
            if (missed.Count > 0) msg += "\n\nQuestions to review: " + string.Join(", ", missed);

            options.Visible = false;
            buttons.Visible = false;
            lblProgress.Text = "Test submitted";
            lblQuestion.Font = Theme.Heading;
            lblQuestion.Text = msg;
            bar.Value = bar.Maximum;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
