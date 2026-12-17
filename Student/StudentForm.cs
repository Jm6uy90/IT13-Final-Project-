using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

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

        public StudentForm() : this(Environment.UserName) { }

        public StudentForm(string username)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            examTimer.Interval = 1000;
            examTimer.Tick += (s, e) => UpdateExamTimer();
            FormClosed += (s, e) => examTimer.Dispose();
            navButtons = new[] { btnDashboard, btnTakeTest, btnResults, btnHistory };
            UiTheme.StyleSidebarAppearance(pnlSidebar, navButtons);
            studentName = string.IsNullOrWhiteSpace(username) ? "Student" : username;
            btnStart.Click += (s, e) => StartTest();
            btnPrevious.Click += (s, e) => MoveQuestion(-1);
            btnNext.Click += (s, e) => MoveQuestion(1);
            btnSubmit.Click += (s, e) => SubmitTest();
            btnLogout.Click += (s, e) => Close();
            chkFlag.CheckedChanged += (s, e) => { if (examStarted && currentQuestion < flagged.Length) flagged[currentQuestion] = chkFlag.Checked; };
            UiTheme.ApplyButton(btnLogout);
            UiTheme.SelectSidebarButton(btnDashboard, navButtons);
            Load += (s, e) => RefreshStudentView();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            string tabName = "tab" + ((Button)sender).Name.Substring(3);
            if (tbcStudent.TabPages.ContainsKey(tabName)) tbcStudent.SelectedTab = tbcStudent.TabPages[tabName];
            Button active = navButtons.FirstOrDefault(b => "tab" + b.Name.Substring(3) == tabName);
            if (active != null) UiTheme.SelectSidebarButton(active, navButtons);
            if (tabName == "tabTakeTest") RefreshTests();
            else if (tabName == "tabHistory") RefreshHistory();
            else if (tabName == "tabResults") RefreshResultsDefaults();
        }

        private void RefreshStudentView()
        {
            try
            {
                AssessmentWorkspace.Refresh();
                Text = "EduMetric Pro - Student (" + studentName + ")";
                RefreshTests(); RefreshHistory();
                var attempts = AssessmentWorkspace.GetSubmissionsForStudent(studentName);
                lblTaken.Text = "Tests taken: " + attempts.Count;
                lblAverage.Text = "Average score: " + (attempts.Count == 0 ? 0 : attempts.Average(s => s.Total == 0 ? 0 : 100.0 * s.Score / s.Total)).ToString("0") + "%";
            }
            catch (Exception)
            {
                lblAvailable.Text = "Unable to load tests. Check the database connection.";
                lblAvailable.ForeColor = UiTheme.Danger;
                btnStart.Enabled = false;
            }
        }

        private void RefreshTests()
        {
            var availableTests = AssessmentWorkspace.GetAvailableTestsForStudent(studentName);
            cmbTest.Items.Clear();
            foreach (var test in availableTests) cmbTest.Items.Add(test);
            if (examStarted && currentTest != null && cmbTest.Items.Contains(currentTest)) cmbTest.SelectedItem = currentTest;
            else if (cmbTest.Items.Count > 0) cmbTest.SelectedIndex = 0;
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
            currentTest = cmbTest.SelectedItem as AssessmentTest;
            if (currentTest == null) { MessageBox.Show(this, "There are no open tests available.", "Take test", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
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
            currentQuestion = 0; examStarted = true;
            timeRemaining = TimeSpan.FromMinutes(Math.Max(1, currentTest.DurationMinutes));
            UpdateExamTimerLabel();
            examTimer.Start();
            btnSubmit.Enabled = true; btnNext.Enabled = true; btnPrevious.Enabled = true;
            RenderQuestion();
        }

        private void UpdateExamTimer()
        {
            timeRemaining = timeRemaining.Subtract(TimeSpan.FromSeconds(1));
            if (timeRemaining <= TimeSpan.Zero)
            {
                timeRemaining = TimeSpan.Zero;
                UpdateExamTimerLabel();
                examTimer.Stop();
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
            if (radChoiceA.Checked) answers[currentQuestion] = 0;
            else if (radChoiceB.Checked) answers[currentQuestion] = 1;
            else if (radChoiceC.Checked) answers[currentQuestion] = 2;
            else if (radChoiceD.Checked) answers[currentQuestion] = 3;
            int displayedChoice = answers[currentQuestion];
            if (displayedChoice >= 0 && currentQuestion < choiceOrders.Length)
                answers[currentQuestion] = choiceOrders[currentQuestion][displayedChoice];
        }

        private void RenderQuestion()
        {
            int originalQuestionIndex = questionOrder[currentQuestion];
            var question = currentTest.Questions[originalQuestionIndex];
            lblQuestion.Text = question.Prompt;
            RadioButton[] choices = { radChoiceA, radChoiceB, radChoiceC, radChoiceD };
            for (int i = 0; i < choices.Length; i++)
            {
                int choiceIndex = choiceOrders[currentQuestion][i];
                choices[i].Text = (char)('A' + choiceIndex) + ". " + question.Choices[choiceIndex];
                choices[i].Checked = answers[currentQuestion] == choiceIndex;
            }
            chkFlag.Checked = flagged[currentQuestion];
            prgExam.Maximum = currentTest.Questions.Count;
            prgExam.Value = currentQuestion + 1;
            btnPrevious.Enabled = currentQuestion > 0;
            btnNext.Enabled = currentQuestion < currentTest.Questions.Count - 1;
            UpdateExamTimerLabel();
        }

        private void SubmitTest()
        {
            SubmitTest(false);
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
            try
            {
                var submission = AssessmentWorkspace.SubmitAttempt(currentTest, studentName, questionOrder, answers, flagged);
                answers = submission.Answers;
                flagged = submission.Flagged;
                double percent = submission.Total == 0 ? 0 : submission.Score * 100.0 / submission.Total;
                lblScore.Text = "Score: " + submission.Score + " / " + submission.Total + " (" + percent.ToString("0.0") + "%)";
                lblGrade.Text = "Grade: " + (percent >= 90 ? "A" : percent >= 80 ? "B" : percent >= 70 ? "C" : percent >= 60 ? "D" : "F");
                lblRemarks.Text = percent >= currentTest.PassingScore ? "Result: Passed" : "Result: Needs review";
                FillAnswerReview(); FillTopicResults();
                examStarted = false;
                examTimer.Stop();
                tbcStudent.SelectedTab = tabResults;
                RefreshStudentView();
            }
            catch (Exception)
            {
                lblRemarks.Text = "Submission could not be saved. Check the database connection, then try again.";
                lblRemarks.ForeColor = UiTheme.Danger;
                lblProgress.ForeColor = UiTheme.Danger;
                btnSubmit.Enabled = true;
            }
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
                string your = answers[i] < 0 ? "No answer" : ((char)('A' + answers[i])) + ". " + question.Choices[answers[i]];
                bool hasAnswerKey = question.CorrectChoice >= 0 && question.CorrectChoice < question.Choices.Length;
                string correct = !currentTest.ShowAnswers ? "Hidden by instructor" : hasAnswerKey
                    ? ((char)('A' + question.CorrectChoice)) + ". " + question.Choices[question.CorrectChoice]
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

        private void RefreshResultsDefaults()
        {
            if (dgvReview.Rows.Count == 0) { lblScore.Text = "Score: -"; lblGrade.Text = "Grade: -"; lblRemarks.Text = "Result: -"; }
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
