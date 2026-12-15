using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class TakeTestView : UserControl
    {
        private Timer timer = new Timer();
        private int secondsLeft = 30 * 60;
        private int index = 0;
        private int[] answers = { -1, -1, -1, -1, -1 };
        private RadioButton[] choices;

        // sample questions (design lang)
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

        public TakeTestView()
        {
            InitializeComponent();
            choices = new RadioButton[] { rbChoice0, rbChoice1, rbChoice2, rbChoice3 };
            for (int i = 0; i < choices.Length; i++)
            {
                int n = i;
                choices[i].CheckedChanged += (s, e) => { if (choices[n].Checked) answers[index] = n; };
            }

            ShowQuestion();
            UpdateTimerLabel();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
            Disposed += (s, e) => timer.Dispose();
        }

        private void ShowQuestion()
        {
            lblCount.Text = "Question " + (index + 1) + " of " + questions.Length;
            barProgress.Value = (index + 1) * 100 / questions.Length;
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

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (index > 0) { index--; ShowQuestion(); }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (index < questions.Length - 1) { index++; ShowQuestion(); }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SubmitTest(false);
        }
    }
}
