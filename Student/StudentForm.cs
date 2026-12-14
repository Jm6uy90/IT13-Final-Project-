using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class StudentForm : Form
    {
        private readonly UserIdentity _identity;
        private readonly StudentRepository _repository = new StudentRepository();
        private int _studentId;
        private int _attemptId;
        private int _questionIndex;
        private DataTable _questions;
        private readonly Dictionary<int, int> _answers = new Dictionary<int, int>();
        private readonly Timer _timer = new Timer();
        private int _remainingSeconds;

        public StudentForm(UserIdentity identity = null)
        {
            _identity = identity;
            InitializeComponent();
            btnStart.Click += btnStart_Click;
            btnPrevious.Click += btnPrevious_Click;
            btnNext.Click += btnNext_Click;
            btnSubmit.Click += btnSubmit_Click;
            btnLogout.Click += btnLogout_Click;
            _timer.Interval = 1000;
            _timer.Tick += timer_Tick;
            Shown += StudentForm_Shown;
        }

        private void StudentForm_Shown(object sender, EventArgs e)
        {
            Shown -= StudentForm_Shown;
            LoadDashboardData();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnDashboard opens tabDashboard, and so on
            tbcStudent.SelectedTab = tbcStudent.TabPages["tab" + ((Button)sender).Name.Substring(3)];

            if (tbcStudent.SelectedTab == tabDashboard) LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            if (_identity == null || _identity.UserId <= 0) return;

            try
            {
                _studentId = _repository.GetStudentId(_identity.UserId);
                if (_studentId <= 0) return;

                StudentStats stats = _repository.GetStats(_studentId);
                lblAvailable.Text = "Available: " + stats.Available;
                lblTaken.Text = "Taken: " + stats.Taken;
                lblAverage.Text = "Average: " + stats.Average.ToString("0.00") + "%";
                dgvUpcoming.AutoGenerateColumns = false;
                colUpcomingTitle.DataPropertyName = "Title";
                colUpcomingSubject.DataPropertyName = "Section";
                colUpcomingDueDate.DataPropertyName = "Date";
                colUpcomingDuration.DataPropertyName = "Duration";
                colUpcomingStatus.DataPropertyName = "Status";
                DataTable assessments = _repository.GetAvailableAssessments(_studentId);
                dgvUpcoming.DataSource = assessments;
                cmbTest.DataSource = assessments.Copy();
                cmbTest.DisplayMember = "Title";
                cmbTest.ValueMember = "Id";
                LoadHistory();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void LoadHistory()
        {
            if (_studentId <= 0) return;
            dgvHistory.AutoGenerateColumns = false;
            colHistoryDate.DataPropertyName = "Date";
            colHistoryTest.DataPropertyName = "Test";
            colHistoryScore.DataPropertyName = "Score";
            colHistoryPercentage.DataPropertyName = "Percentage";
            colHistoryGrade.DataPropertyName = "Grade";
            dgvHistory.DataSource = _repository.GetHistory(_studentId);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_studentId <= 0 || cmbTest.SelectedValue == null) return;
            try
            {
                int assessmentId = Convert.ToInt32(cmbTest.SelectedValue);
                _questions = _repository.GetAssessmentQuestions(assessmentId);
                if (_questions.Rows.Count == 0)
                {
                    MessageBox.Show("This assessment has no questions yet.", "Take Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _attemptId = _repository.StartAttempt(_studentId, assessmentId);
                _questionIndex = 0;
                _answers.Clear();
                DataRow assessment = ((DataRowView)cmbTest.SelectedItem).Row;
                _remainingSeconds = Math.Max(1, Convert.ToInt32(assessment["Duration"] == DBNull.Value ? 60 : assessment["Duration"])) * 60;
                _timer.Start();
                ShowQuestion();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void ShowQuestion()
        {
            if (_questions == null || _questions.Rows.Count == 0) return;
            DataRow row = _questions.Rows[_questionIndex];
            int questionId = Convert.ToInt32(row["Id"]);
            lblQuestion.Text = Convert.ToString(row["Question"]);
            lblProgress.Text = "Question " + (_questionIndex + 1) + " of " + _questions.Rows.Count;
            prgExam.Minimum = 0;
            prgExam.Maximum = _questions.Rows.Count;
            prgExam.Value = _questionIndex + 1;
            SetChoice(radChoiceA, 0, questionId);
            SetChoice(radChoiceB, 1, questionId);
            SetChoice(radChoiceC, 2, questionId);
            SetChoice(radChoiceD, 3, questionId);
            btnPrevious.Enabled = _questionIndex > 0;
            btnNext.Enabled = _questionIndex < _questions.Rows.Count - 1;
        }

        private void SetChoice(RadioButton button, int choiceIndex, int questionId)
        {
            DataRow[] choices = _questions.Select("Id=" + questionId);
            if (choiceIndex >= choices.Length)
            {
                button.Visible = false;
                return;
            }

            button.Visible = true;
            button.Text = Convert.ToString(choices[choiceIndex]["Choice"]);
            button.Tag = Convert.ToInt32(choices[choiceIndex]["ChoiceId"]);
            button.Checked = _answers.ContainsKey(questionId) && _answers[questionId] == (int)button.Tag;
        }

        private void SaveCurrentAnswer()
        {
            if (_questions == null || _questions.Rows.Count == 0) return;
            int questionId = Convert.ToInt32(_questions.Rows[_questionIndex]["Id"]);
            RadioButton selected = radChoiceA.Checked ? radChoiceA : radChoiceB.Checked ? radChoiceB : radChoiceC.Checked ? radChoiceC : radChoiceD;
            if (selected.Checked && selected.Visible) _answers[questionId] = Convert.ToInt32(selected.Tag);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            if (_questionIndex > 0) { _questionIndex--; ShowQuestion(); }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            if (_questionIndex < _questions.Rows.Count - 1) { _questionIndex++; ShowQuestion(); }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            if (_attemptId <= 0) return;
            try
            {
                _timer.Stop();
                _repository.SubmitAttempt(_attemptId, _answers);
                LoadResult(_attemptId);
                tbcStudent.SelectedTab = tabResults;
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void LoadResult(int attemptId)
        {
            DataTable result = _repository.GetResult(attemptId);
            if (result.Rows.Count == 0) return;
            DataRow summary = result.Rows[0];
            lblScore.Text = "Score: " + summary["Score"] + " / " + summary["Percentage"] + "%";
            lblGrade.Text = "Grade: " + summary["Grade"];
            lblRemarks.Text = "Result: " + summary["Remarks"];
            dgvReview.AutoGenerateColumns = false;
            colReviewItem.DataPropertyName = "Id";
            colReviewQuestion.DataPropertyName = "Question";
            colReviewYourAnswer.DataPropertyName = "YourAnswer";
            colReviewCorrectAnswer.DataPropertyName = "CorrectAnswer";
            colReviewRemarks.DataPropertyName = "Remarks";
            dgvReview.DataSource = result;
            dgvTopics.DataSource = null;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (--_remainingSeconds <= 0)
            {
                lblTimer.Text = "00:00:00";
                btnSubmit.PerformClick();
                return;
            }
            lblTimer.Text = TimeSpan.FromSeconds(_remainingSeconds).ToString(@"hh\:mm\:ss");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            Close();
        }

        private void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show("Unable to load student data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
