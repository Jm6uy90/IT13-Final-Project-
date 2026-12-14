using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class TeacherForm : Form
    {
        private readonly UserIdentity _identity;
        private readonly TeacherRepository _repository = new TeacherRepository();
        private int _teacherId;
        private bool _isLoading;

        public TeacherForm(UserIdentity identity = null)
        {
            _identity = identity;
            InitializeComponent();
            btnSaveQuestion.Click += btnSaveQuestion_Click;
            btnDeleteQuestion.Click += btnDeleteQuestion_Click;
            cmbSubject.SelectedIndexChanged += cmbSubject_SelectedIndexChanged;
            btnPublish.Click += btnPublish_Click;
            btnOpenTest.Click += btnOpenTest_Click;
            btnCloseTest.Click += btnCloseTest_Click;
            cmbAnalysisTest.SelectedIndexChanged += cmbAnalysisTest_SelectedIndexChanged;
            cmbReportTest.SelectedIndexChanged += cmbReportTest_SelectedIndexChanged;
            btnGenerate.Click += btnGenerate_Click;
            btnExport.Click += btnExport_Click;
            btnLogout.Click += btnLogout_Click;
            Shown += TeacherForm_Shown;
        }

        private void TeacherForm_Shown(object sender, EventArgs e)
        {
            Shown -= TeacherForm_Shown;
            if (_identity != null && _identity.UserId > 0)
            {
                try
                {
                    _teacherId = _repository.GetTeacherId(_identity.UserId);
                    LoadTeacherData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnReports opens tabReports, and so on
            tbcTeacher.SelectedTab = tbcTeacher.TabPages["tab" + ((Button)sender).Name.Substring(3)];

            if (tbcTeacher.SelectedTab == tabDashboard) LoadDashboard();
            else if (tbcTeacher.SelectedTab == tabQuestionBank) LoadQuestions();
            else if (tbcTeacher.SelectedTab == tabCreateTest) LoadQuestionSelection();
            else if (tbcTeacher.SelectedTab == tabAdmin) LoadTests();
        }

        private void LoadTeacherData()
        {
            if (_teacherId <= 0)
            {
                MessageBox.Show("The logged-in account is not linked to a teacher record.", "Teacher Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isLoading = true;
            try
            {
                LoadSubjects();
                LoadSections();
                LoadDashboard();
                LoadTests();
            }
            finally
            {
                _isLoading = false;
            }

            LoadQuestions();
            LoadQuestionSelection();
        }

        private void LoadDashboard()
        {
            if (_teacherId <= 0) return;
            TeacherStats stats = _repository.GetStats(_teacherId);
            lblTotalTests.Text = "Total tests: " + stats.Tests;
            lblTotalQuestions.Text = "Questions: " + stats.Questions;
            lblTotalSubmissions.Text = "Submissions: " + stats.Submissions;
            lblPoorItems.Text = "Poor items: " + stats.PoorItems;
            ConfigureGrid(dgvUpcoming, colUpcomingTitle, "Title", colUpcomingSection, "Section", colUpcomingDueDate, "Date", colUpcomingStatus, "Status");
            dgvUpcoming.DataSource = _repository.GetTests(_teacherId);
        }

        private void LoadSubjects()
        {
            DataTable subjects = _repository.GetSubjects(_teacherId);
            cmbSubject.DataSource = null;
            cmbSubject.Items.Clear();
            cmbSubject.DataSource = subjects;
            cmbSubject.DisplayMember = "Code";
            cmbSubject.ValueMember = "Id";
        }

        private void LoadSections()
        {
            DataTable sections = _repository.GetSections(_teacherId);
            cmbSection.DataSource = null;
            cmbSection.Items.Clear();
            cmbSection.DataSource = sections;
            cmbSection.DisplayMember = "Name";
            cmbSection.ValueMember = "Id";
        }

        private void LoadQuestions()
        {
            int subjectId = SelectedId(cmbSubject);
            ConfigureGrid(dgvQuestions, colQuestionsQuestion, "Question", colQuestionsTopic, "Topic", colQuestionsDifficulty, "Difficulty", colQuestionsAnswer, "Answer");
            dgvQuestions.DataSource = subjectId <= 0 ? null : _repository.GetQuestions(_teacherId, subjectId);
        }

        private void LoadQuestionSelection()
        {
            int subjectId = SelectedId(cmbSubject);
            if (subjectId <= 0) return;
            clbQuestions.Items.Clear();
            foreach (DataRow row in _repository.GetQuestions(_teacherId, subjectId).Rows)
            {
                clbQuestions.Items.Add(new QuestionChoice(Convert.ToInt32(row["Id"]), Convert.ToString(row["Question"])), true);
            }
        }

        private void LoadTests()
        {
            if (_teacherId <= 0) return;
            DataTable tests = _repository.GetTests(_teacherId);
            ConfigureGrid(dgvTests, colTestsTitle, "Title", colTestsSection, "Section", colTestsDuration, "Duration", colTestsStatus, "Status");
            dgvTests.DataSource = tests;
            BindTestCombo(cmbAnalysisTest, tests);
            BindTestCombo(cmbReportTest, tests);
        }

        private void LoadAnalysisTests()
        {
            LoadTests();
        }

        private void cmbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoading && IsHandleCreated)
            {
                LoadQuestions();
                LoadQuestionSelection();
            }
        }

        private void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            int subjectId = SelectedId(cmbSubject);
            if (subjectId <= 0 || string.IsNullOrWhiteSpace(txtQuestion.Text) || cmbDifficulty.SelectedIndex < 0 || cmbCognitive.SelectedIndex < 0 || cmbCorrect.SelectedIndex < 0)
            {
                MessageBox.Show("Select a subject and complete the question fields.", "Question Bank", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] choices = { txtChoiceA.Text, txtChoiceB.Text, txtChoiceC.Text, txtChoiceD.Text };
            if (Array.Exists(choices, string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("Enter all four choices.", "Question Bank", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repository.SaveQuestion(_teacherId, subjectId, txtQuestion.Text, txtTopic.Text, numPoints.Value, cmbDifficulty.Text, cmbCognitive.Text, choices, cmbCorrect.SelectedIndex);
                LoadQuestions();
                LoadQuestionSelection();
                ClearQuestionFields();
                MessageBox.Show("Question saved successfully.", "Question Bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDeleteQuestion_Click(object sender, EventArgs e)
        {
            DataRowView row = dgvQuestions.CurrentRow == null ? null : dgvQuestions.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;
            if (MessageBox.Show("Delete the selected question?", "Question Bank", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repository.DeleteQuestion(_teacherId, Convert.ToInt32(row["Id"]));
                LoadQuestions();
                LoadQuestionSelection();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            int subjectId = SelectedId(cmbSubject);
            int sectionId = SelectedId(cmbSection);
            if (subjectId <= 0 || sectionId <= 0 || string.IsNullOrWhiteSpace(txtTitle.Text) || cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("Complete the test title, type, subject, and section. Create a section before publishing a test.", "Create Test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var questionIds = new System.Collections.Generic.List<int>();
            foreach (object item in clbQuestions.CheckedItems) questionIds.Add(((QuestionChoice)item).Id);
            if (questionIds.Count == 0)
            {
                MessageBox.Show("Select at least one question.", "Create Test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repository.PublishAssessment(_teacherId, subjectId, sectionId, txtTitle.Text, cmbType.Text, Convert.ToInt32(numDuration.Value), numPassing.Value, txtInstructions.Text, questionIds.ToArray());
                LoadTests();
                MessageBox.Show("Test published successfully.", "Create Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnOpenTest_Click(object sender, EventArgs e)
        {
            SetSelectedTestStatus("Published");
        }

        private void btnCloseTest_Click(object sender, EventArgs e)
        {
            SetSelectedTestStatus("Archived");
        }

        private void SetSelectedTestStatus(string status)
        {
            DataRowView row = dgvTests.CurrentRow == null ? null : dgvTests.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;
            try
            {
                _repository.SetAssessmentStatus(_teacherId, Convert.ToInt32(row["Id"]), status);
                LoadTests();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void cmbAnalysisTest_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            int assessmentId = SelectedId(cmbAnalysisTest);
            if (assessmentId <= 0) return;
            ConfigureGrid(dgvItems, colItemsItem, "Item", colItemsQuestion, "Question", colItemsKey, "Answer", colItemsDifficulty, "Difficulty", colItemsDiscrimination, "Discrimination", colItemsRemarks, "Remarks");
            dgvItems.DataSource = _repository.GetAnalysis(_teacherId, assessmentId);
        }

        private void cmbReportTest_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            btnGenerate_Click(sender, e);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int assessmentId = SelectedId(cmbReportTest);
            if (assessmentId <= 0) return;
            ConfigureGrid(dgvReport, colReportStudent, "Student", colReportScore, "Score", colReportPercentage, "Percentage", colReportGrade, "Grade", colReportResult, "Result");
            dgvReport.DataSource = _repository.GetReport(_teacherId, assessmentId);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0) return;
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "assessment-report.csv" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                using (StreamWriter writer = new StreamWriter(dialog.FileName))
                {
                    writer.WriteLine(string.Join(",", GetVisibleColumns(dgvReport)));
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;
                        writer.WriteLine(string.Join(",", GetVisibleValues(row)));
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Close();
        }

        private static int SelectedId(ComboBox comboBox)
        {
            DataRowView row = comboBox.SelectedItem as DataRowView;
            if (row != null && row.Row.Table.Columns.Contains("Id"))
            {
                int rowId;
                return int.TryParse(Convert.ToString(row["Id"]), out rowId) ? rowId : 0;
            }

            int selectedId;
            return int.TryParse(Convert.ToString(comboBox.SelectedValue), out selectedId) ? selectedId : 0;
        }

        private static void BindTestCombo(ComboBox comboBox, DataTable tests)
        {
            comboBox.DataSource = null;
            comboBox.Items.Clear();
            comboBox.DataSource = tests.Copy();
            comboBox.DisplayMember = "Title";
            comboBox.ValueMember = "Id";
        }

        private static void ConfigureGrid(DataGridView grid, params object[] mappings)
        {
            grid.AutoGenerateColumns = false;
            for (int i = 0; i < mappings.Length; i += 2)
            {
                ((DataGridViewColumn)mappings[i]).DataPropertyName = Convert.ToString(mappings[i + 1]);
            }
        }

        private void ClearQuestionFields()
        {
            txtQuestion.Clear();
            txtTopic.Clear();
            txtChoiceA.Clear();
            txtChoiceB.Clear();
            txtChoiceC.Clear();
            txtChoiceD.Clear();
        }

        private static string[] GetVisibleColumns(DataGridView grid)
        {
            var values = new System.Collections.Generic.List<string>();
            foreach (DataGridViewColumn column in grid.Columns) if (column.Visible) values.Add(column.HeaderText);
            return values.ToArray();
        }

        private static string[] GetVisibleValues(DataGridViewRow row)
        {
            var values = new System.Collections.Generic.List<string>();
            foreach (DataGridViewCell cell in row.Cells) if (cell.OwningColumn.Visible) values.Add("\"" + Convert.ToString(cell.Value).Replace("\"", "\"\"") + "\"");
            return values.ToArray();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Teacher database operation failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private sealed class QuestionChoice
        {
            public int Id { get; private set; }
            public string Text { get; private set; }
            public QuestionChoice(int id, string text) { Id = id; Text = text; }
            public override string ToString() { return Text; }
        }
    }
}
