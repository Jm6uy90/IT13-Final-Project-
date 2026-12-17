using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using static Student_Assessment_System_with_Item_Analysis.FormLayout;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class StudentForm : Form
    {
        private Button[] navButtons;
        private readonly string studentName;
        private AssessmentTest currentTest;
        private int currentQuestion;
        private int[] answers = new int[0];
        private int[] questionOrder = new int[0];
        private int[][] choiceOrders = new int[0][];
        private bool[] flagged = new bool[0];
        private bool examStarted;
        private readonly Timer examTimer = new Timer();
        private readonly Random random = new Random();
        private TimeSpan timeRemaining;
        private readonly Stopwatch elapsed = new Stopwatch();
        private readonly Panel questionPanel = new Panel { AutoScroll = true, BackColor = Color.White };
        private RadioButton[] choices;
        private bool timedOut;

        public StudentForm() : this(Environment.UserName) { }

        public StudentForm(string username)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            examTimer.Interval = 1000;
            examTimer.Tick += (s, e) => UpdateExamTimer();
            FormClosed += (s, e) => examTimer.Dispose();
            FormClosing += (s, e) =>
            {
                if (examStarted && e.CloseReason == CloseReason.UserClosing)
                    e.Cancel = MessageBox.Show(this, "Leave this test and discard your unsaved answers?",
                        "Test in progress", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes;
            };
            navButtons = new[] { btnDashboard, btnTakeTest, btnResults, btnHistory };
            UiTheme.StyleSidebarAppearance(pnlSidebar, navButtons);
            studentName = string.IsNullOrWhiteSpace(username) ? "Student" : username;
            LayoutStudentPages();
            cmbTest.SelectedIndexChanged += (s, e) => ShowInstructions();
            tbcStudent.SelectedIndexChanged += (s, e) => RefreshPage();
            btnStart.Click += (s, e) => StartTest();
            btnPrevious.Click += (s, e) => MoveQuestion(-1);
            btnNext.Click += (s, e) => MoveQuestion(1);
            btnSubmit.Click += (s, e) => SubmitTest();
            btnLogout.Click += (s, e) => Close();
            chkFlag.CheckedChanged += (s, e) => { if (examStarted && currentQuestion < flagged.Length) flagged[currentQuestion] = chkFlag.Checked; };
            UiTheme.SelectSidebarButton(btnDashboard, navButtons);
            Load += (s, e) => RefreshStudentView();
        }

        private void LayoutStudentPages()
        {
            Dashboard(this, pnlSidebar, lblBrand, tbcStudent, navButtons, btnLogout);
            Page(tabDashboard, (48, lblDashboardHeader), (66, Metrics(lblAvailable, lblTaken, lblAverage)),
                (32, lblUpcoming), (-1, dgvUpcoming));
            choices = new[] { radChoiceA, radChoiceB, radChoiceC, radChoiceD };
            lblQuestion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuestion.TextAlign = ContentAlignment.MiddleLeft;
            questionPanel.Controls.Add(lblQuestion);
            questionPanel.Controls.AddRange(choices);
            questionPanel.ClientSizeChanged += (s, e) => LayoutQuestion();
            Page(tabTakeTest, (44, lblTakeTestHeader), (26, lblTest),
                (42, Line((-1, cmbTest), (142, btnStart))), (28, lblProgress), (14, prgExam),
                (-1, questionPanel), (30, chkFlag),
                (46, Line((118, btnPrevious), (118, btnNext), (-1, null), (142, btnSubmit))));
            Page(tabResults, (48, lblResultsHeader), (60, Metrics(lblScore, lblGrade, lblRemarks)),
                (32, lblTopics), (-2, dgvTopics), (32, lblReview), (-3, dgvReview));
            Page(tabHistory, (48, lblHistoryHeader), (-1, dgvHistory));
            ShowInstructions();
        }

        private void LayoutQuestion()
        {
            int width = Math.Max(80, questionPanel.ClientSize.Width - 36);
            int y = 12;
            var scroll = questionPanel.AutoScrollPosition;
            foreach (Control control in new Control[] { lblQuestion, radChoiceA, radChoiceB, radChoiceC, radChoiceD })
            {
                control.AutoSize = false;
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                int height = TextRenderer.MeasureText(control.Text, control.Font, new Size(width - 28, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                control.SetBounds(16 + scroll.X, y + scroll.Y, width, Math.Max(32, height + 12));
                if (control == lblQuestion || examStarted) y += control.Height + 6;
            }
        }

        private void ShowInstructions()
        {
            if (examStarted) return;
            var test = cmbTest.SelectedItem as AssessmentTest;
            lblQuestion.UseMnemonic = false;
            lblQuestion.Text = test == null ? "No open tests available." :
                test.Questions.Count + " questions  |  " + test.DurationMinutes + " minutes" +
                Environment.NewLine + test.Instructions;
            foreach (var choice in choices) choice.Visible = false;
            chkFlag.Visible = false;
            prgExam.Value = 0;
            lblProgress.Text = "";
            questionPanel.AutoScrollPosition = Point.Empty;
            LayoutQuestion();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            int index = Array.IndexOf(navButtons, sender);
            if (index < 0) return;
            if (index == tbcStudent.SelectedIndex) RefreshPage();
            else tbcStudent.SelectedIndex = index;
        }

        private void RefreshPage()
        {
            if (examStarted) return;
            RefreshStudentView();
        }

        private void RefreshStudentView()
        {
            try
            {
                AssessmentWorkspace.Refresh();
                Text = "EduMetric Pro - Student (" + studentName + ")";
                RefreshTests(); RefreshHistory();
                var attempts = AssessmentWorkspace.GetSubmissionsForStudent(studentName);
                if (attempts.Count > 0) ShowResults(attempts[0]);
                lblTaken.Text = "Tests taken: " + attempts.Count;
                lblAverage.Text = "Average score: " + (attempts.Count == 0 ? 0 : attempts.Average(s => s.Total == 0 ? 0 : 100.0 * s.Score / s.Total)).ToString("0") + "%";
            }
            catch (Exception)
            {
                lblAvailable.Text = "Unable to load tests.";
                lblProgress.Text = "Unable to load tests. Check the database connection.";
                lblProgress.ForeColor = UiTheme.Danger;
                lblAvailable.ForeColor = UiTheme.Danger;
                btnStart.Enabled = false;
            }
        }

        private void RefreshTests()
        {
            var selected = cmbTest.SelectedItem as AssessmentTest;
            var availableTests = AssessmentWorkspace.GetAvailableTestsForStudent(studentName);
            cmbTest.Items.Clear();
            foreach (var test in availableTests) cmbTest.Items.Add(test);
            if (availableTests.Count > 0)
                cmbTest.SelectedIndex = Math.Max(0, availableTests.FindIndex(t => selected != null && t.Id == selected.Id));
            ShowInstructions();
            lblAvailable.ForeColor = UiTheme.Ink;
            dgvUpcoming.Rows.Clear();
            foreach (var test in availableTests)
                dgvUpcoming.Rows.Add(test.Title, test.Subject, test.DueDate.HasValue ? test.DueDate.Value.ToString("d") : "No due date", test.DurationMinutes, test.Status);
            lblAvailable.Text = "Available tests: " + cmbTest.Items.Count;
            btnStart.Enabled = !examStarted && cmbTest.Items.Count > 0;
            btnSubmit.Enabled = examStarted;
            btnNext.Enabled = examStarted && currentTest != null && currentQuestion < currentTest.Questions.Count - 1;
            btnPrevious.Enabled = examStarted && currentQuestion > 0;
        }

        private void StartTest()
        {
            if (examStarted) return;
            var selected = cmbTest.SelectedItem as AssessmentTest;
            RefreshStudentView();
            currentTest = cmbTest.SelectedItem as AssessmentTest;
            if (!btnStart.Enabled || selected == null || currentTest == null || currentTest.Id != selected.Id)
            {
                MessageBox.Show(this, "This test is no longer available. Check the list and try again.", "Take test",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            questionOrder = Enumerable.Range(0, currentTest.Questions.Count).ToArray();
            if (currentTest.RandomizeQuestions) Shuffle(questionOrder);
            answers = Enumerable.Repeat(-1, currentTest.Questions.Count).ToArray();
            flagged = new bool[currentTest.Questions.Count];
            choiceOrders = new int[currentTest.Questions.Count][];
            for (int i = 0; i < currentTest.Questions.Count; i++)
            {
                choiceOrders[i] = Enumerable.Range(0, currentTest.Questions[i].Choices.Length).ToArray();
                if (currentTest.RandomizeChoices) Shuffle(choiceOrders[i]);
            }
            currentQuestion = 0;
            examStarted = true;
            timedOut = false;
            cmbTest.Enabled = btnStart.Enabled = false;
            chkFlag.Visible = chkFlag.Enabled = true;
            foreach (var choice in choices)
            {
                choice.UseMnemonic = false;
                choice.Visible = choice.Enabled = true;
            }
            elapsed.Restart();
            timeRemaining = TimeSpan.FromMinutes(Math.Max(1, currentTest.DurationMinutes));
            UpdateExamTimerLabel();
            examTimer.Start();
            btnSubmit.Enabled = true; btnNext.Enabled = true; btnPrevious.Enabled = true;
            RenderQuestion();
        }

        private void UpdateExamTimer()
        {
            timeRemaining = TimeSpan.FromSeconds(Math.Ceiling(currentTest.DurationMinutes * 60 - elapsed.Elapsed.TotalSeconds));
            if (timeRemaining <= TimeSpan.Zero)
            {
                timeRemaining = TimeSpan.Zero;
                UpdateExamTimerLabel();
                examTimer.Stop();
                timedOut = true;
                btnNext.Enabled = btnPrevious.Enabled = chkFlag.Enabled = false;
                foreach (var choice in choices) choice.Enabled = false;
                SubmitTest(true);
                return;
            }
            UpdateExamTimerLabel();
        }

        private void UpdateExamTimerLabel()
        {
            if (currentTest == null || !examStarted)
            {
                lblProgress.Text = "";
                return;
            }
            lblProgress.Text = "Question " + (currentQuestion + 1) + "/" + currentTest.Questions.Count +
                "  |  " + timeRemaining.ToString(@"hh\:mm\:ss");
            lblProgress.ForeColor = timeRemaining.TotalMinutes <= 5 ? UiTheme.Danger : UiTheme.Primary;
        }

        private void MoveQuestion(int offset)
        {
            if (!examStarted) return;
            CaptureAnswer();
            int next = currentQuestion + offset;
            if (next < 0 || next >= currentTest.Questions.Count) return;
            currentQuestion = next;
            RenderQuestion();
        }

        private void CaptureAnswer()
        {
            if (!examStarted || currentQuestion >= answers.Length) return;
            int displayedChoice = Array.FindIndex(choices, choice => choice.Checked);
            answers[currentQuestion] = displayedChoice < 0 ? -1 : choiceOrders[currentQuestion][displayedChoice];
        }

        private void RenderQuestion()
        {
            int originalQuestionIndex = questionOrder[currentQuestion];
            var question = currentTest.Questions[originalQuestionIndex];
            lblQuestion.Text = question.Prompt;
            questionPanel.AutoScrollPosition = Point.Empty;
            for (int i = 0; i < choices.Length; i++)
            {
                int choiceIndex = choiceOrders[currentQuestion][i];
                choices[i].Text = (char)('A' + i) + ". " + question.Choices[choiceIndex];
                choices[i].Checked = answers[currentQuestion] == choiceIndex;
            }
            LayoutQuestion();
            chkFlag.Checked = flagged[currentQuestion];
            prgExam.Maximum = currentTest.Questions.Count;
            prgExam.Value = currentQuestion + 1;
            btnPrevious.Enabled = currentQuestion > 0;
            btnNext.Enabled = currentQuestion < currentTest.Questions.Count - 1;
            UpdateExamTimerLabel();
        }

        private void SubmitTest()
        {
            SubmitTest(timedOut);
        }

        private void SubmitTest(bool dueToTimeout)
        {
            if (!examStarted) return;
            CaptureAnswer();
            if (!dueToTimeout && answers.Any(a => a < 0))
            {
                MessageBox.Show(this, "Answer every question before submitting.", "Incomplete test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!dueToTimeout && MessageBox.Show(this, "Submit this test now?", "Submit test", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            // A timer tick can submit while the confirmation dialog is open.
            if (!examStarted || (!dueToTimeout && timedOut)) return;
            try
            {
                var submission = AssessmentWorkspace.SubmitAttempt(currentTest, studentName, questionOrder, answers, flagged);
                examStarted = false;
                examTimer.Stop();
                elapsed.Stop();
                cmbTest.Enabled = true;
                btnSubmit.Enabled = btnNext.Enabled = btnPrevious.Enabled = false;
                ShowResults(submission);
                ShowInstructions();
                if (tbcStudent.SelectedTab == tabResults) RefreshStudentView();
                else tbcStudent.SelectedTab = tabResults;
            }
            catch (Exception)
            {
                btnSubmit.Enabled = examStarted;
                MessageBox.Show(this, examStarted
                    ? "Submission could not be saved. Check your connection and click Submit Test to retry."
                    : "Your test was saved, but the results could not be displayed. Check History.",
                    "Submit test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowResults(AssessmentSubmission submission)
        {
            currentTest = submission.Test;
            answers = submission.Answers;
            double percent = submission.Total == 0 ? 0 : submission.Score * 100.0 / submission.Total;
            lblResultsHeader.Text = "Results - " + currentTest.Title;
            lblScore.Text = "Score: " + submission.Score + " / " + submission.Total + " (" + percent.ToString("0.0") + "%)";
            lblGrade.Text = "Grade: " + (percent >= 90 ? "A" : percent >= 80 ? "B" : percent >= 70 ? "C" : percent >= 60 ? "D" : "F");
            lblRemarks.Text = percent >= currentTest.PassingScore ? "Result: Passed" : "Result: Needs review";
            FillAnswerReview();
            FillTopicResults();
        }

        private void FillAnswerReview()
        {
            dgvReview.Rows.Clear();
            if (!currentTest.AllowReview)
            {
                lblReview.Text = "Answer review is disabled for this test.";
                return;
            }
            lblReview.Text = "Answer review";
            for (int i = 0; i < currentTest.Questions.Count; i++)
            {
                var question = currentTest.Questions[i];
                string your = answers[i] < 0 ? "No answer" : question.Choices[answers[i]];
                bool hasAnswerKey = question.CorrectChoice >= 0 && question.CorrectChoice < question.Choices.Length;
                string correct = !currentTest.ShowAnswers ? "Hidden by instructor" : hasAnswerKey
                    ? question.Choices[question.CorrectChoice]
                    : "Unavailable";
                string result = !currentTest.ShowAnswers ? "Recorded" : hasAnswerKey
                    ? (answers[i] == question.CorrectChoice ? "Correct" : "Incorrect")
                    : "Unavailable";
                dgvReview.Rows.Add(i + 1, question.Prompt, your, correct, result);
            }
        }

        private void FillTopicResults()
        {
            dgvTopics.Rows.Clear();
            foreach (var group in currentTest.Questions.Select((question, index) => new { question, index }).GroupBy(x => x.question.Topic))
            {
                int correct = group.Count(x => x.question.CorrectChoice >= 0 && answers[x.index] == x.question.CorrectChoice);
                dgvTopics.Rows.Add(group.Key, correct, group.Count(), (100.0 * correct / group.Count()).ToString("0.0") + "%");
            }
        }

        private void RefreshHistory()
        {
            dgvHistory.Rows.Clear();
            foreach (var submission in AssessmentWorkspace.GetSubmissionsForStudent(studentName))
            {
                double percent = submission.Total == 0 ? 0 : 100.0 * submission.Score / submission.Total;
                dgvHistory.Rows.Add(submission.SubmittedAt.ToString("g"), submission.Test.Title, submission.Score + "/" + submission.Total, percent.ToString("0.0") + "%", percent >= 90 ? "A" : percent >= 80 ? "B" : percent >= 70 ? "C" : percent >= 60 ? "D" : "F");
            }
        }

        private void Shuffle(int[] values)
        {
            for (int i = values.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int value = values[i];
                values[i] = values[j];
                values[j] = value;
            }
        }
    }
}
