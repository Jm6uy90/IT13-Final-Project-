using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class TakeTestView : BaseView
    {
        private Timer timer;
        private int secondsLeft = 30 * 60;
        private Label lblTimer, lblCount, lblQuestion;
        private ProgressBar bar;
        private RadioButton[] choices = new RadioButton[4];
        private int index = 0;
        private int[] answers = { -1, -1, -1, -1, -1 };

        // sample lang nga questions
        private string[] questions =
        {
            "What is encapsulation in OOP?",
            "Which sorting algorithm is O(n log n) on average?",
            "What does the 'S' in SOLID stand for?",
            "Which is NOT an OOP principle?",
            "What is the result of 7 % 3?"
        };
        private string[][] options =
        {
            new[] { "Hiding data inside a class", "Creating many objects", "Looping", "Inheriting a class" },
            new[] { "Bubble sort", "Merge sort", "Selection sort", "Insertion sort" },
            new[] { "Single Responsibility", "Simple", "Structured", "Static" },
            new[] { "Polymorphism", "Abstraction", "Compilation", "Inheritance" },
            new[] { "2", "1", "3", "0" }
        };

        public TakeTestView() : base("Take Test - Midterm Exam")
        {
            lblTimer = new Label
            {
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Ui.Bad,
                AutoSize = true,
                Location = new Point(850, 18)
            };
            Controls.Add(lblTimer);

            lblCount = Ui.Lbl("", 20, 65, true);
            Controls.Add(lblCount);
            bar = new ProgressBar { Location = new Point(20, 90), Size = new Size(1040, 18), Maximum = 100 };
            Controls.Add(bar);

            Panel card = new Panel { Location = new Point(20, 125), Size = new Size(1040, 380), BackColor = Color.White };
            lblQuestion = new Label
            {
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(25, 20),
                Size = new Size(980, 50)
            };
            card.Controls.Add(lblQuestion);
            for (int i = 0; i < 4; i++)
            {
                choices[i] = new RadioButton
                {
                    Location = new Point(40, 90 + i * 55),
                    Size = new Size(900, 40),
                    Font = new Font("Segoe UI", 12)
                };
                int n = i;
                choices[i].CheckedChanged += (s, e) => { if (choices[n].Checked) answers[index] = n; };
                card.Controls.Add(choices[i]);
            }
            Controls.Add(card);

            Button prev = Ui.Btn("< Previous", Ui.Dark, 20, 525, 130);
            Button next = Ui.Btn("Next >", Ui.Primary, 160, 525, 130);
            Button submit = Ui.Btn("Submit Test", Ui.Good, 930, 525, 130);
            prev.Click += (s, e) => { if (index > 0) { index--; ShowQuestion(); } };
            next.Click += (s, e) => { if (index < questions.Length - 1) { index++; ShowQuestion(); } };
            submit.Click += (s, e) => SubmitTest(false);
            Controls.Add(prev); Controls.Add(next); Controls.Add(submit);

            ShowQuestion();
            UpdateTimerLabel();
            timer = new Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void ShowQuestion()
        {
            lblCount.Text = "Question " + (index + 1) + " of " + questions.Length;
            bar.Value = (index + 1) * 100 / questions.Length;
            lblQuestion.Text = (index + 1) + ". " + questions[index];
            for (int i = 0; i < 4; i++)
            {
                choices[i].Text = (char)('A' + i) + ".  " + options[index][i];
                choices[i].Checked = (answers[index] == i);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            UpdateTimerLabel();
            if (secondsLeft <= 0) SubmitTest(true);
        }

        private void UpdateTimerLabel()
        {
            lblTimer.Text = "Time Left: " + (secondsLeft / 60).ToString("00") + ":" + (secondsLeft % 60).ToString("00");
        }

        private void SubmitTest(bool auto)
        {
            timer.Stop();
            int done = 0;
            foreach (int a in answers) if (a >= 0) done++;
            MessageBox.Show((auto ? "Time's up! Auto-submitted.\n" : "Test submitted.\n") +
                "Answered: " + done + " / " + questions.Length, "Submitted");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && timer != null) timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
