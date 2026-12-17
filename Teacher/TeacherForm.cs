using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static Student_Assessment_System_with_Item_Analysis.FormLayout;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class TeacherForm : Form
    {
        private Button[] navButtons;
        private readonly string teacherUsername;
        private bool loadingTestOptions;

        public TeacherForm() : this(null)
        {
        }

        public TeacherForm(string username)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            teacherUsername = username;
            navButtons = new[] { btnDashboard, btnQuestionBank, btnCreateTest, btnAdmin, btnAnalysis, btnReports };
            UiTheme.StyleSidebarAppearance(pnlSidebar, navButtons);
            UiTheme.SelectSidebarButton(btnDashboard, navButtons);
            LayoutTeacherPages();
            cmbSection.SelectedIndexChanged += (s, e) => RefreshQuestionChoices();
            cmbReportType.SelectedIndexChanged += (s, e) => dgvReport.Rows.Clear();
            cmbReportTest.SelectedIndexChanged += (s, e) => dgvReport.Rows.Clear();
            btnSaveQuestion.Click += (s, e) => AddQuestion();
            btnDeleteQuestion.Click += (s, e) => DeleteQuestion();
            btnPublish.Click += (s, e) => PublishTest();
            btnOpenTest.Click += (s, e) => SetSelectedTestStatus("Open");
            btnCloseTest.Click += (s, e) => SetSelectedTestStatus("Closed");
            dgvTests.SelectionChanged += (s, e) => LoadSelectedTestOptions();
            chkRandomQuestions.CheckedChanged += (s, e) => SaveSelectedTestOptions();
            chkRandomChoices.CheckedChanged += (s, e) => SaveSelectedTestOptions();
            chkShowAnswers.CheckedChanged += (s, e) => SaveSelectedTestOptions();
            chkAllowReview.CheckedChanged += (s, e) => SaveSelectedTestOptions();
            cmbAnalysisTest.SelectedIndexChanged += (s, e) => BuildAnalysis();
            btnGenerate.Click += (s, e) => GenerateReport();
            btnExport.Click += (s, e) => ExportReport();
            button1.Click += (s, e) => Close();
            numPassing.Minimum = 1;
            numPassing.Maximum = 100;
            numPassing.Value = 75;
            numDuration.Minimum = 1;
            numDuration.Maximum = 600;
            numDuration.Value = 60;
            chkShowAnswers.Checked = true;
            chkAllowReview.Checked = true;
            if (cmbReportType.Items.Count > 0) cmbReportType.SelectedIndex = 0;
            Load += (s, e) => RefreshAll();
        }

        private void LayoutTeacherPages()
        {
            Dashboard(this, pnlSidebar, lblBrand, tbcTeacher, navButtons, button1);
            Page(tabDashboard, (48, lblDashboardHeader),
                (66, Metrics(lblTotalTests, lblTotalQuestions, lblTotalSubmissions, lblPoorItems)),
                (32, lblUpcoming), (-1, dgvUpcoming), (32, lblRecent), (-1, dgvRecent));
            Page(tabQuestionBank, (48, lblQuestionBankHeader),
                (44, Actions(btnSaveQuestion, btnDeleteQuestion)), (-1, dgvQuestions));
            clbQuestions.IntegralHeight = false;
            clbQuestions.HorizontalScrollbar = true;
            Page(tabCreateTest, (48, lblCreateTestHeader),
                (64, Line((-4, Field(lblTitle, txtTitle)), (-2, Field(lblType, cmbType)), (-4, Field(lblSection, cmbSection)))),
                (64, Line((154, Field(lblPassing, numPassing)), (-1, Field(lblInstructions, txtInstructions)),
                          (154, Field(lblDuration, numDuration)))),
                (28, lblSelect), (-1, clbQuestions), (46, Actions(btnPublish)));
            Page(tabAdmin, (48, lblAdminHeader), (-1, dgvTests),
                (32, Line((-1, chkRandomQuestions), (-1, chkRandomChoices))),
                (32, Line((-1, chkShowAnswers), (-1, chkAllowReview))),
                (46, Actions(btnOpenTest, btnCloseTest)));
            Page(tabAnalysis, (48, lblAnalysisHeader), (60, Field(lblAnalysisTest, cmbAnalysisTest)),
                (-3, dgvItems), (32, lblDistractors), (-2, dgvDistractors));
            Page(tabReports, (48, lblReportsHeader),
                (60, Line((-2, Field(lblReportType, cmbReportType)), (-3, Field(lblReportTest, cmbReportTest)))),
                (44, Actions(btnGenerate, btnExport)), (-1, dgvReport));
            tbcTeacher.SelectedIndexChanged += (s, e) => RefreshPage();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            int index = Array.IndexOf(navButtons, sender);
            if (index < 0) return;
            if (index == tbcTeacher.SelectedIndex) RefreshPage();
            else tbcTeacher.SelectedIndex = index;
        }

        private void RefreshPage()
        {
            try
            {
                AssessmentWorkspace.Refresh();
                var page = tbcTeacher.SelectedTab;
                if (page == tabDashboard) RefreshDashboard();
                else if (page == tabQuestionBank) RefreshQuestions();
                else if (page == tabCreateTest) RefreshSections();
                else if (page == tabAdmin) RefreshTests();
                else if (page == tabAnalysis) RefreshAnalysisTests();
                else if (page == tabReports) RefreshReportTests();
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to refresh this page. Check the database connection.",
                    "Teacher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshAll()
        {
            try
            {
                AssessmentWorkspace.Refresh();
                RefreshSections();
                RefreshQuestions();
                RefreshTests();
            }
            catch (Exception)
            {
                lblDashboardHeader.Text = "Dashboard — Unable to load assessment data. Check the database connection.";
                lblDashboardHeader.ForeColor = UiTheme.Danger;
                btnPublish.Enabled = false;
            }
        }

        private void RefreshSections()
        {
            try
            {
                var sections = AppData.GetSections(teacherUsername);
                if (!sections.Columns.Contains("display_name")) sections.Columns.Add("display_name", typeof(string));
                foreach (System.Data.DataRow row in sections.Rows)
                    row["display_name"] = Convert.ToString(row["subject_code"]) + " | " + Convert.ToString(row["name"]) + " | " + Convert.ToString(row["term"]);
                var selectedId = cmbSection.SelectedValue;
                cmbSection.DataSource = null;
                cmbSection.DisplayMember = "display_name";
                cmbSection.ValueMember = "id";
                cmbSection.DataSource = sections;
                if (selectedId != null && sections.AsEnumerable().Any(row => row["id"].Equals(selectedId)))
                    cmbSection.SelectedValue = selectedId;
                RefreshQuestionChoices();
                if (sections.Rows.Count == 0)
                {
                    btnPublish.Enabled = false;
                    lblCreateTestHeader.Text = "Create Test — ask an administrator to assign a course and section";
                }
                else
                {
                    btnPublish.Enabled = true;
                    lblCreateTestHeader.Text = "Create Test";
                }
            }
            catch (Exception)
            {
                cmbSection.DataSource = null;
                btnPublish.Enabled = false;
                lblCreateTestHeader.Text = "Unable to load assigned sections. Check the database connection.";
                lblCreateTestHeader.ForeColor = UiTheme.Danger;
            }
        }

        private void RefreshDashboard()
        {
            var teacherTests = AssessmentWorkspace.GetTestsForTeacher(teacherUsername);
            var teacherQuestions = AssessmentWorkspace.GetQuestionsForTeacher(teacherUsername);
            var testIds = new HashSet<int>(teacherTests.Select(test => test.Id));
            var submissions = AssessmentWorkspace.Submissions.Where(submission => testIds.Contains(submission.Test.Id)).ToList();
            lblTotalTests.Text = "Total tests: " + teacherTests.Count;
            lblTotalQuestions.Text = "Questions: " + teacherQuestions.Count;
            lblTotalSubmissions.Text = "Submissions: " + submissions.Count;
            int poorItems = 0;
            foreach (var question in teacherQuestions)
            {
                int attempts = 0, correct = 0;
                foreach (var submission in submissions)
                {
                    int index = submission.Test.Questions.IndexOf(question);
                    if (index < 0 || index >= submission.Answers.Length) continue;
                    attempts++;
                    if (question.CorrectChoice >= 0 && submission.Answers[index] == question.CorrectChoice) correct++;
                }
                if (attempts > 0)
                {
                    double rate = correct / (double)attempts;
                    if (rate < 0.25 || rate > 0.75) poorItems++;
                }
            }
            lblPoorItems.Text = "Poor items: " + poorItems;
            dgvUpcoming.Rows.Clear();
            foreach (var test in teacherTests)
                dgvUpcoming.Rows.Add(test.Subject, test.Section, test.DueDate.HasValue ? test.DueDate.Value.ToString("d") : "No due date", test.Status);
            dgvRecent.Rows.Clear();
            foreach (var submission in submissions.OrderByDescending(x => x.SubmittedAt).Take(20))
                dgvRecent.Rows.Add(submission.Student, submission.Test.Title, submission.Score + "/" + submission.Total,
                    submission.Total > 0 && 100.0 * submission.Score / submission.Total >= submission.Test.PassingScore ? "Passed" : "Needs review");
        }

        private void RefreshQuestions()
        {
            dgvQuestions.Rows.Clear();
            foreach (var question in AssessmentWorkspace.GetQuestionsForTeacher(teacherUsername))
            {
                string answer = question.CorrectChoice >= 0 && question.CorrectChoice < 4
                    ? ((char)('A' + question.CorrectChoice)).ToString() : "-";
                int index = dgvQuestions.Rows.Add(question.Prompt, question.Topic, question.Difficulty, answer);
                dgvQuestions.Rows[index].Tag = question;
            }
            RefreshDashboard();
        }

        private void AddQuestion()
        {
            using (var dialog = new Question(teacherUsername))
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshQuestions();
        }

        private void DeleteQuestion()
        {
            if (dgvQuestions.CurrentRow == null || !(dgvQuestions.CurrentRow.Tag is AssessmentQuestion selected))
            {
                MessageBox.Show(this, "Select a question first.", "Question bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (AssessmentWorkspace.Tests.Any(t => t.Questions.Contains(selected)))
            {
                MessageBox.Show(this, "This question is already used by a test and cannot be deleted.", "Question bank", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                AssessmentWorkspace.DeleteQuestion(selected);
                RefreshQuestions();
            }
            catch (Exception ex)
            {
                lblQuestionBankHeader.Text = "Question could not be deleted: " + ex.Message;
                lblQuestionBankHeader.ForeColor = UiTheme.Danger;
            }
        }

        private void RefreshQuestionChoices()
        {
            var section = cmbSection.SelectedItem as DataRowView;
            if (section == null) return;
            int subjectId = Convert.ToInt32(section["subject_id"]);
            var uncheckedIds = new HashSet<int>(clbQuestions.Items.Cast<AssessmentQuestion>()
                .Where(q => !clbQuestions.CheckedItems.Contains(q)).Select(q => q.Id));
            clbQuestions.Items.Clear();
            foreach (var question in AssessmentWorkspace.Questions.Where(q => q.SubjectId == subjectId))
                clbQuestions.Items.Add(question, !uncheckedIds.Contains(question.Id));
        }

        private void PublishTest()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbType.SelectedIndex < 0 || cmbSection.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Enter a test title, test type, and assigned section.", "Create test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var selected = new List<AssessmentQuestion>();
            foreach (object item in clbQuestions.CheckedItems) if (item is AssessmentQuestion question) selected.Add(question);
            if (selected.Count == 0)
            {
                MessageBox.Show(this, "Add and select at least one question.", "Create test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                AssessmentWorkspace.AddTest(teacherUsername, txtTitle.Text.Trim(), cmbType.Text,
                    decimal.ToInt32(numPassing.Value), txtInstructions.Text.Trim(), selected,
                    Convert.ToInt32(cmbSection.SelectedValue), decimal.ToInt32(numDuration.Value));
                txtTitle.Clear(); txtInstructions.Clear();
                RefreshQuestionChoices();
                RefreshTests(); RefreshDashboard();
                lblCreateTestHeader.Text = "Test created and assigned to " + cmbSection.Text;
                lblCreateTestHeader.ForeColor = UiTheme.Ink;
            }
            catch (Exception ex)
            {
                lblCreateTestHeader.Text = "Test could not be created: " + ex.Message;
                lblCreateTestHeader.ForeColor = UiTheme.Danger;
            }
        }

        private void RefreshTests()
        {
            loadingTestOptions = true;
            dgvTests.Rows.Clear();
            foreach (var test in AssessmentWorkspace.GetTestsForTeacher(teacherUsername))
            {
                int index = dgvTests.Rows.Add(test.Title, test.Status);
                dgvTests.Rows[index].Tag = test;
            }
            loadingTestOptions = false;
            if (dgvTests.Rows.Count > 0) dgvTests.Rows[0].Selected = true;
            LoadSelectedTestOptions();
            RefreshAnalysisTests(); RefreshReportTests();
        }

        private void SetSelectedTestStatus(string status)
        {
            if (dgvTests.CurrentRow == null || !(dgvTests.CurrentRow.Tag is AssessmentTest test))
            {
                MessageBox.Show(this, "Select a test first.", "Test administration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                AssessmentWorkspace.SetTestStatus(test, status);
                RefreshTests(); RefreshDashboard();
            }
            catch (Exception ex)
            {
                lblAdminHeader.Text = "Test status could not be updated: " + ex.Message;
                lblAdminHeader.ForeColor = UiTheme.Danger;
            }
        }

        private void RefreshAnalysisTests()
        {
            object selected = cmbAnalysisTest.SelectedItem;
            cmbAnalysisTest.Items.Clear();
            foreach (var test in AssessmentWorkspace.GetTestsForTeacher(teacherUsername)) cmbAnalysisTest.Items.Add(test);
            if (selected != null)
                for (int i = 0; i < cmbAnalysisTest.Items.Count; i++) if (((AssessmentTest)cmbAnalysisTest.Items[i]).Id == ((AssessmentTest)selected).Id) cmbAnalysisTest.SelectedIndex = i;
            if (cmbAnalysisTest.SelectedIndex < 0 && cmbAnalysisTest.Items.Count > 0) cmbAnalysisTest.SelectedIndex = 0;
        }

        private void BuildAnalysis()
        {
            dgvItems.Rows.Clear(); dgvDistractors.Rows.Clear();
            var test = cmbAnalysisTest.SelectedItem as AssessmentTest;
            if (test == null) { lblAnalysisHeader.Text = "Item Analysis"; return; }
            var attempts = AssessmentWorkspace.Submissions.Where(s => s.Test == test).OrderByDescending(s => s.Score).ToList();
            int groupSize = Math.Max(1, (int)Math.Ceiling(attempts.Count * 0.27));
            lblAnalysisHeader.Text = test.Title + " | " + attempts.Count + (attempts.Count == 1 ? " submission" : " submissions") +
                (attempts.Count < 30 ? " | sample below 30" : "");
            for (int i = 0; i < test.Questions.Count; i++)
            {
                var question = test.Questions[i];
                int correct = attempts.Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                double difficulty = attempts.Count == 0 ? 0 : (double)correct / attempts.Count;
                int upper = attempts.Take(groupSize).Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                int lower = attempts.Skip(Math.Max(0, attempts.Count - groupSize)).Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                double discrimination = attempts.Count == 0 ? 0 : (double)upper / groupSize - (double)lower / groupSize;
                string remark = ItemRemark(difficulty, discrimination, attempts.Count);
                string answer = question.CorrectChoice >= 0 && question.CorrectChoice < 4
                    ? ((char)('A' + question.CorrectChoice)).ToString() : "-";
                dgvItems.Rows.Add(i + 1, question.Prompt, answer,
                    difficulty.ToString("P0"), discrimination.ToString("0.000"), remark);
                for (int choice = 0; choice < question.Choices.Length; choice++)
                {
                    int total = attempts.Count(s => i < s.Answers.Length && s.Answers[i] == choice);
                    int up = attempts.Take(groupSize).Count(s => i < s.Answers.Length && s.Answers[i] == choice);
                    int low = attempts.Skip(Math.Max(0, attempts.Count - groupSize)).Count(s => i < s.Answers.Length && s.Answers[i] == choice);
                    dgvDistractors.Rows.Add((i + 1) + ". " + ((char)('A' + choice)) + ". " + question.Choices[choice], total, up, low);
                }
            }
        }

        private static string ItemRemark(double difficulty, double discrimination, int responseCount)
        {
            if (responseCount == 0) return "No attempts";
            string difficultyLabel = difficulty > 0.75 ? "Easy" : difficulty < 0.25 ? "Difficult" : "Moderate";
            string discriminationLabel = discrimination < 0 ? "Negative discrimination" :
                discrimination < 0.2 ? "Weak discrimination" : discrimination < 0.3 ? "Marginal discrimination" : "Good discrimination";
            return (responseCount < 30 ? "Insufficient sample (" + responseCount + "/30); " : "") +
                difficultyLabel + "; " + discriminationLabel;
        }

        private void LoadSelectedTestOptions()
        {
            if (loadingTestOptions) return;
            var row = dgvTests.CurrentRow;
            var test = row == null ? null : row.Tag as AssessmentTest;
            loadingTestOptions = true;
            if (test == null)
            {
                chkRandomQuestions.Checked = false;
                chkRandomChoices.Checked = false;
                chkShowAnswers.Checked = true;
                chkAllowReview.Checked = true;
            }
            else
            {
                chkRandomQuestions.Checked = test.RandomizeQuestions;
                chkRandomChoices.Checked = test.RandomizeChoices;
                chkShowAnswers.Checked = test.ShowAnswers;
                chkAllowReview.Checked = test.AllowReview;
            }
            loadingTestOptions = false;
            BuildAnalysis();
        }

        private void SaveSelectedTestOptions()
        {
            if (loadingTestOptions) return;
            var row = dgvTests.CurrentRow;
            var test = row == null ? null : row.Tag as AssessmentTest;
            if (test == null) return;
            try
            {
                AssessmentWorkspace.UpdateTestSettings(test, chkRandomQuestions.Checked, chkRandomChoices.Checked,
                    chkShowAnswers.Checked, chkAllowReview.Checked);
                lblAdminHeader.Text = "Test settings saved for " + test.Title;
                lblAdminHeader.ForeColor = UiTheme.Ink;
            }
            catch (Exception ex)
            {
                lblAdminHeader.Text = "Test settings could not be saved: " + ex.Message;
                lblAdminHeader.ForeColor = UiTheme.Danger;
            }
        }

        private void RefreshReportTests()
        {
            dgvReport.Rows.Clear();
            object selected = cmbReportTest.SelectedItem;
            cmbReportTest.Items.Clear();
            foreach (var test in AssessmentWorkspace.GetTestsForTeacher(teacherUsername)) cmbReportTest.Items.Add(test);
            if (selected != null)
                for (int i = 0; i < cmbReportTest.Items.Count; i++) if (((AssessmentTest)cmbReportTest.Items[i]).Id == ((AssessmentTest)selected).Id) cmbReportTest.SelectedIndex = i;
            if (cmbReportTest.SelectedIndex < 0 && cmbReportTest.Items.Count > 0) cmbReportTest.SelectedIndex = 0;
        }

        private void GenerateReport()
        {
            var test = cmbReportTest.SelectedItem as AssessmentTest;
            if (test == null) { MessageBox.Show(this, "There are no tests to report yet.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            dgvReport.Rows.Clear();
            string[] headers = cmbReportType.Text == "Item analysis" ? new[] { "Item", "Question", "Difficulty", "Key", "Remarks" } :
                cmbReportType.Text == "Test quality" ? new[] { "Test", "Attempts", "Average score", "Passed", "Pass rate" } :
                new[] { "Student", "Score", "Percentage", "Grade", "Result" };
            for (int i = 0; i < dgvReport.Columns.Count && i < headers.Length; i++) dgvReport.Columns[i].HeaderText = headers[i];
            var submissions = AssessmentWorkspace.Submissions.Where(s => s.Test.Id == test.Id).OrderByDescending(s => s.SubmittedAt).ToList();
            if (cmbReportType.Text == "Item analysis")
            {
                for (int i = 0; i < dgvReport.Columns.Count && i < 5; i++)
                    dgvReport.Columns[i].HeaderText = new[] { "Item", "Question", "Difficulty (P)", "Discrimination (D)", "Interpretation" }[i];
                var ordered = submissions.OrderByDescending(s => s.Total == 0 ? 0 : (double)s.Score / s.Total).ToList();
                int groupSize = Math.Max(1, (int)Math.Ceiling(ordered.Count * 0.27));
                for (int i = 0; i < test.Questions.Count; i++)
                {
                    var question = test.Questions[i];
                    int correct = submissions.Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                    double p = submissions.Count == 0 ? 0 : (double)correct / submissions.Count;
                    int upper = ordered.Take(groupSize).Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                    int lower = ordered.Skip(Math.Max(0, ordered.Count - groupSize)).Count(s => question.CorrectChoice >= 0 && i < s.Answers.Length && s.Answers[i] == question.CorrectChoice);
                    double d = ordered.Count == 0 ? 0 : (double)upper / groupSize - (double)lower / groupSize;
                    dgvReport.Rows.Add("Item " + (i + 1), question.Prompt, p.ToString("P0"), d.ToString("0.000"), ItemRemark(p, d, submissions.Count));
                }
                return;
            }
            if (cmbReportType.Text == "Test quality")
            {
                for (int i = 0; i < dgvReport.Columns.Count && i < 5; i++)
                    dgvReport.Columns[i].HeaderText = new[] { "Test", "Attempts", "Mean", "Median", "Pass rate" }[i];
                if (submissions.Count == 0) { dgvReport.Rows.Add(test.Title, "0", "-", "-", "No data"); return; }
                var percentages = submissions.Select(s => s.Total == 0 ? 0 : 100.0 * s.Score / s.Total).OrderBy(x => x).ToList();
                double average = percentages.Average();
                double median = Median(percentages);
                int passed = percentages.Count(score => score >= test.PassingScore);
                dgvReport.Rows.Add(test.Title, submissions.Count.ToString(), average.ToString("0.0") + "%", median.ToString("0.0") + "%", (100.0 * passed / submissions.Count).ToString("0.0") + "%");
                return;
            }
            for (int i = 0; i < dgvReport.Columns.Count && i < 5; i++)
                dgvReport.Columns[i].HeaderText = new[] { "Student", "Score", "Percentage", "Grade", "Result" }[i];
            foreach (var submission in submissions)
            {
                double percent = submission.Total == 0 ? 0 : 100.0 * submission.Score / submission.Total;
                dgvReport.Rows.Add(submission.Student, submission.Score + "/" + submission.Total, percent.ToString("0.0") + "%", percent >= 90 ? "A" : percent >= 80 ? "B" : percent >= 70 ? "C" : percent >= 60 ? "D" : "F", percent >= test.PassingScore ? "Passed" : "Failed");
            }
        }

        private static double Median(IList<double> sortedValues)
        {
            if (sortedValues.Count == 0) return 0;
            int middle = sortedValues.Count / 2;
            return sortedValues.Count % 2 == 0 ? (sortedValues[middle - 1] + sortedValues[middle]) / 2.0 : sortedValues[middle];
        }

        private void ExportReport()
        {
            if (dgvReport.Rows.Count == 0) { GenerateReport(); if (dgvReport.Rows.Count == 0) return; }
            using (var dialog = new SaveFileDialog
            {
                Filter = "PDF report (*.pdf)|*.pdf|CSV report (*.csv)|*.csv",
                DefaultExt = "pdf",
                FilterIndex = 1,
                FileName = "assessment-report",
                AddExtension = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (string.Equals(Path.GetExtension(dialog.FileName), ".csv", StringComparison.OrdinalIgnoreCase))
                        ExportReportCsv(dialog.FileName);
                    else
                        ExportReportPdf(dialog.FileName);
                    lblReportsHeader.Text = "Report exported successfully.";
                    lblReportsHeader.ForeColor = UiTheme.Ink;
                }
                catch (Exception ex)
                {
                    lblReportsHeader.Text = "Report export failed: " + ex.Message;
                    lblReportsHeader.ForeColor = UiTheme.Danger;
                }
            }
        }

        private void ExportReportCsv(string path)
        {
            var lines = new List<string>();
            lines.Add(string.Join(",", dgvReport.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText))));
            foreach (DataGridViewRow row in dgvReport.Rows)
                if (!row.IsNewRow) lines.Add(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => Csv(Convert.ToString(c.Value)))));
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        private void ExportReportPdf(string path)
        {
            string printerName = PrinterSettings.InstalledPrinters.Cast<string>()
                .FirstOrDefault(name => string.Equals(name, "Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(printerName))
                throw new InvalidOperationException("Microsoft Print to PDF is not available. Choose CSV to export this report.");

            using (var document = new PrintDocument())
            {
                document.PrinterSettings.PrinterName = printerName;
                if (!document.PrinterSettings.IsValid) throw new InvalidOperationException("The PDF printer is unavailable.");
                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = path;
                document.PrintController = new StandardPrintController();
                document.DefaultPageSettings.Landscape = true;
                document.DefaultPageSettings.Margins = new Margins(36, 36, 42, 42);

                int nextRow = 0;
                document.PrintPage += (sender, e) =>
                {
                    Rectangle bounds = e.MarginBounds;
                    float y = bounds.Top;
                    using (var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold))
                    using (var metaFont = new Font("Segoe UI", 8F))
                    using (var cellFont = new Font("Segoe UI", 8F))
                    using (var format = new StringFormat { Trimming = StringTrimming.EllipsisWord, FormatFlags = StringFormatFlags.LineLimit })
                    using (var border = new Pen(Color.FromArgb(203, 213, 225)))
                    using (var headerBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
                    {
                        e.Graphics.DrawString(cmbReportType.Text + " Report", titleFont, Brushes.Black,
                            new RectangleF(bounds.Left, y, bounds.Width, 26));
                        y += 29;
                        e.Graphics.DrawString("Generated " + DateTime.Now.ToString("g"), metaFont, Brushes.DimGray,
                            new RectangleF(bounds.Left, y, bounds.Width, 16));
                        y += 20;

                        float[] weights = ReportColumnWeights();
                        float[] widths = weights.Select(weight => bounds.Width * weight).ToArray();
                        float x = bounds.Left;
                        for (int column = 0; column < dgvReport.Columns.Count; column++)
                        {
                            var rect = new RectangleF(x, y, widths[column], 26);
                            e.Graphics.FillRectangle(headerBrush, rect);
                            e.Graphics.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
                            e.Graphics.DrawString(dgvReport.Columns[column].HeaderText, cellFont, Brushes.Black,
                                new RectangleF(rect.X + 4, rect.Y + 4, rect.Width - 8, rect.Height - 8), format);
                            x += widths[column];
                        }
                        y += 26;

                        while (nextRow < dgvReport.Rows.Count)
                        {
                            DataGridViewRow row = dgvReport.Rows[nextRow];
                            if (row.IsNewRow) { nextRow++; continue; }
                            float rowHeight = 24;
                            for (int column = 0; column < dgvReport.Columns.Count; column++)
                            {
                                string value = Convert.ToString(row.Cells[column].Value) ?? "";
                                SizeF measured = e.Graphics.MeasureString(value, cellFont, Math.Max(20, (int)widths[column] - 8));
                                rowHeight = Math.Max(rowHeight, measured.Height + 8);
                            }
                            float available = bounds.Bottom - y;
                            if (rowHeight > available && y > bounds.Top + 80)
                            {
                                e.HasMorePages = true;
                                return;
                            }
                            rowHeight = Math.Min(rowHeight, Math.Max(20, available));
                            x = bounds.Left;
                            for (int column = 0; column < dgvReport.Columns.Count; column++)
                            {
                                var rect = new RectangleF(x, y, widths[column], rowHeight);
                                if (nextRow % 2 == 1) e.Graphics.FillRectangle(Brushes.WhiteSmoke, rect);
                                e.Graphics.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
                                string value = Convert.ToString(row.Cells[column].Value) ?? "";
                                e.Graphics.DrawString(value, cellFont, Brushes.Black,
                                    new RectangleF(rect.X + 4, rect.Y + 4, rect.Width - 8, Math.Max(12, rect.Height - 8)), format);
                                x += widths[column];
                            }
                            y += rowHeight;
                            nextRow++;
                        }
                        e.HasMorePages = false;
                    }
                };
                document.Print();
            }
        }

        private float[] ReportColumnWeights()
        {
            if (cmbReportType.Text == "Item analysis") return new[] { 0.08F, 0.44F, 0.14F, 0.14F, 0.20F };
            if (cmbReportType.Text == "Test quality") return new[] { 0.22F, 0.14F, 0.20F, 0.20F, 0.24F };
            return new[] { 0.22F, 0.14F, 0.18F, 0.12F, 0.34F };
        }

        private static string Csv(string value) { return "\"" + (value ?? "").Replace("\"", "\"\"") + "\""; }
    }
}
