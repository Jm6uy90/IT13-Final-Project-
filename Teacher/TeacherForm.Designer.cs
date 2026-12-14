namespace Student_Assessment_System_with_Item_Analysis
{
    partial class TeacherForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.tbcTeacher = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.lblDashboardHeader = new System.Windows.Forms.Label();
            this.lblTotalTests = new System.Windows.Forms.Label();
            this.lblTotalQuestions = new System.Windows.Forms.Label();
            this.lblTotalSubmissions = new System.Windows.Forms.Label();
            this.lblPoorItems = new System.Windows.Forms.Label();
            this.lblUpcoming = new System.Windows.Forms.Label();
            this.dgvUpcoming = new System.Windows.Forms.DataGridView();
            this.colUpcomingTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingSection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecent = new System.Windows.Forms.Label();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colRecentStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentTest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabQuestionBank = new System.Windows.Forms.TabPage();
            this.lblQuestionBankHeader = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.cmbSubject = new System.Windows.Forms.ComboBox();
            this.lblTopic = new System.Windows.Forms.Label();
            this.txtTopic = new System.Windows.Forms.TextBox();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblCognitive = new System.Windows.Forms.Label();
            this.cmbCognitive = new System.Windows.Forms.ComboBox();
            this.lblPoints = new System.Windows.Forms.Label();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.lblChoiceA = new System.Windows.Forms.Label();
            this.txtChoiceA = new System.Windows.Forms.TextBox();
            this.lblChoiceB = new System.Windows.Forms.Label();
            this.txtChoiceB = new System.Windows.Forms.TextBox();
            this.lblChoiceC = new System.Windows.Forms.Label();
            this.txtChoiceC = new System.Windows.Forms.TextBox();
            this.lblChoiceD = new System.Windows.Forms.Label();
            this.txtChoiceD = new System.Windows.Forms.TextBox();
            this.lblCorrect = new System.Windows.Forms.Label();
            this.cmbCorrect = new System.Windows.Forms.ComboBox();
            this.btnSaveQuestion = new System.Windows.Forms.Button();
            this.btnDeleteQuestion = new System.Windows.Forms.Button();
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.colQuestionsQuestion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuestionsTopic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuestionsDifficulty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuestionsAnswer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabCreateTest = new System.Windows.Forms.TabPage();
            this.lblCreateTestHeader = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblSection = new System.Windows.Forms.Label();
            this.cmbSection = new System.Windows.Forms.ComboBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblPassing = new System.Windows.Forms.Label();
            this.numPassing = new System.Windows.Forms.NumericUpDown();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.txtInstructions = new System.Windows.Forms.TextBox();
            this.lblSelect = new System.Windows.Forms.Label();
            this.clbQuestions = new System.Windows.Forms.CheckedListBox();
            this.btnPublish = new System.Windows.Forms.Button();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.lblAdminHeader = new System.Windows.Forms.Label();
            this.dgvTests = new System.Windows.Forms.DataGridView();
            this.colTestsTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTestsSection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTestsDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTestsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkRandomQuestions = new System.Windows.Forms.CheckBox();
            this.chkRandomChoices = new System.Windows.Forms.CheckBox();
            this.chkShowAnswers = new System.Windows.Forms.CheckBox();
            this.chkAllowReview = new System.Windows.Forms.CheckBox();
            this.btnOpenTest = new System.Windows.Forms.Button();
            this.btnCloseTest = new System.Windows.Forms.Button();
            this.tabAnalysis = new System.Windows.Forms.TabPage();
            this.lblAnalysisHeader = new System.Windows.Forms.Label();
            this.lblAnalysisTest = new System.Windows.Forms.Label();
            this.cmbAnalysisTest = new System.Windows.Forms.ComboBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colItemsItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemsQuestion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemsKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemsDifficulty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemsDiscrimination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemsRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDistractors = new System.Windows.Forms.Label();
            this.dgvDistractors = new System.Windows.Forms.DataGridView();
            this.colDistractorsChoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDistractorsTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDistractorsUpperGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDistractorsLowerGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.lblReportsHeader = new System.Windows.Forms.Label();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblReportTest = new System.Windows.Forms.Label();
            this.cmbReportTest = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.colReportStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportGrade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReportResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnQuestionBank = new System.Windows.Forms.Button();
            this.btnCreateTest = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnAnalysis = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tbcTeacher.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.tabQuestionBank.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.tabCreateTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPassing)).BeginInit();
            this.tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTests)).BeginInit();
            this.tabAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistractors)).BeginInit();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcTeacher
            // 
            this.tbcTeacher.Controls.Add(this.tabDashboard);
            this.tbcTeacher.Controls.Add(this.tabQuestionBank);
            this.tbcTeacher.Controls.Add(this.tabCreateTest);
            this.tbcTeacher.Controls.Add(this.tabAdmin);
            this.tbcTeacher.Controls.Add(this.tabAnalysis);
            this.tbcTeacher.Controls.Add(this.tabReports);
            this.tbcTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcTeacher.Location = new System.Drawing.Point(200, 0);
            this.tbcTeacher.Name = "tbcTeacher";
            this.tbcTeacher.SelectedIndex = 0;
            this.tbcTeacher.Size = new System.Drawing.Size(900, 650);
            this.tbcTeacher.TabIndex = 0;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabDashboard.Controls.Add(this.lblDashboardHeader);
            this.tabDashboard.Controls.Add(this.lblTotalTests);
            this.tabDashboard.Controls.Add(this.lblTotalQuestions);
            this.tabDashboard.Controls.Add(this.lblTotalSubmissions);
            this.tabDashboard.Controls.Add(this.lblPoorItems);
            this.tabDashboard.Controls.Add(this.lblUpcoming);
            this.tabDashboard.Controls.Add(this.dgvUpcoming);
            this.tabDashboard.Controls.Add(this.lblRecent);
            this.tabDashboard.Controls.Add(this.dgvRecent);
            this.tabDashboard.Location = new System.Drawing.Point(4, 34);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Size = new System.Drawing.Size(892, 612);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
            // lblDashboardHeader
            // 
            this.lblDashboardHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDashboardHeader.Location = new System.Drawing.Point(20, 15);
            this.lblDashboardHeader.Name = "lblDashboardHeader";
            this.lblDashboardHeader.Size = new System.Drawing.Size(500, 32);
            this.lblDashboardHeader.TabIndex = 0;
            this.lblDashboardHeader.Text = "Dashboard";
            // 
            // lblTotalTests
            // 
            this.lblTotalTests.BackColor = System.Drawing.Color.White;
            this.lblTotalTests.Location = new System.Drawing.Point(20, 65);
            this.lblTotalTests.Name = "lblTotalTests";
            this.lblTotalTests.Size = new System.Drawing.Size(200, 60);
            this.lblTotalTests.TabIndex = 1;
            this.lblTotalTests.Text = "Total tests: 0";
            this.lblTotalTests.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalQuestions
            // 
            this.lblTotalQuestions.BackColor = System.Drawing.Color.White;
            this.lblTotalQuestions.Location = new System.Drawing.Point(235, 65);
            this.lblTotalQuestions.Name = "lblTotalQuestions";
            this.lblTotalQuestions.Size = new System.Drawing.Size(200, 60);
            this.lblTotalQuestions.TabIndex = 2;
            this.lblTotalQuestions.Text = "Questions: 0";
            this.lblTotalQuestions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalSubmissions
            // 
            this.lblTotalSubmissions.BackColor = System.Drawing.Color.White;
            this.lblTotalSubmissions.Location = new System.Drawing.Point(450, 65);
            this.lblTotalSubmissions.Name = "lblTotalSubmissions";
            this.lblTotalSubmissions.Size = new System.Drawing.Size(200, 60);
            this.lblTotalSubmissions.TabIndex = 3;
            this.lblTotalSubmissions.Text = "Submissions: 0";
            this.lblTotalSubmissions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPoorItems
            // 
            this.lblPoorItems.BackColor = System.Drawing.Color.White;
            this.lblPoorItems.Location = new System.Drawing.Point(665, 65);
            this.lblPoorItems.Name = "lblPoorItems";
            this.lblPoorItems.Size = new System.Drawing.Size(200, 60);
            this.lblPoorItems.TabIndex = 4;
            this.lblPoorItems.Text = "Poor items: 0";
            this.lblPoorItems.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUpcoming
            // 
            this.lblUpcoming.Location = new System.Drawing.Point(20, 145);
            this.lblUpcoming.Name = "lblUpcoming";
            this.lblUpcoming.Size = new System.Drawing.Size(300, 18);
            this.lblUpcoming.TabIndex = 5;
            this.lblUpcoming.Text = "Upcoming tests";
            // 
            // dgvUpcoming
            // 
            this.dgvUpcoming.AllowUserToAddRows = false;
            this.dgvUpcoming.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcoming.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcoming.ColumnHeadersHeight = 34;
            this.dgvUpcoming.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUpcomingTitle,
            this.colUpcomingSection,
            this.colUpcomingDueDate,
            this.colUpcomingStatus});
            this.dgvUpcoming.Location = new System.Drawing.Point(20, 168);
            this.dgvUpcoming.Name = "dgvUpcoming";
            this.dgvUpcoming.ReadOnly = true;
            this.dgvUpcoming.RowHeadersVisible = false;
            this.dgvUpcoming.RowHeadersWidth = 62;
            this.dgvUpcoming.Size = new System.Drawing.Size(850, 190);
            this.dgvUpcoming.TabIndex = 6;
            // 
            // colUpcomingTitle
            // 
            this.colUpcomingTitle.HeaderText = "Title";
            this.colUpcomingTitle.MinimumWidth = 8;
            this.colUpcomingTitle.Name = "colUpcomingTitle";
            this.colUpcomingTitle.ReadOnly = true;
            // 
            // colUpcomingSection
            // 
            this.colUpcomingSection.HeaderText = "Section";
            this.colUpcomingSection.MinimumWidth = 8;
            this.colUpcomingSection.Name = "colUpcomingSection";
            this.colUpcomingSection.ReadOnly = true;
            // 
            // colUpcomingDueDate
            // 
            this.colUpcomingDueDate.HeaderText = "Due Date";
            this.colUpcomingDueDate.MinimumWidth = 8;
            this.colUpcomingDueDate.Name = "colUpcomingDueDate";
            this.colUpcomingDueDate.ReadOnly = true;
            // 
            // colUpcomingStatus
            // 
            this.colUpcomingStatus.HeaderText = "Status";
            this.colUpcomingStatus.MinimumWidth = 8;
            this.colUpcomingStatus.Name = "colUpcomingStatus";
            this.colUpcomingStatus.ReadOnly = true;
            // 
            // lblRecent
            // 
            this.lblRecent.Location = new System.Drawing.Point(20, 375);
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.Size = new System.Drawing.Size(300, 18);
            this.lblRecent.TabIndex = 7;
            this.lblRecent.Text = "Recent results";
            // 
            // dgvRecent
            // 
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecent.ColumnHeadersHeight = 34;
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRecentStudent,
            this.colRecentTest,
            this.colRecentScore,
            this.colRecentResult});
            this.dgvRecent.Location = new System.Drawing.Point(20, 398);
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.RowHeadersWidth = 62;
            this.dgvRecent.Size = new System.Drawing.Size(850, 200);
            this.dgvRecent.TabIndex = 8;
            // 
            // colRecentStudent
            // 
            this.colRecentStudent.HeaderText = "Student";
            this.colRecentStudent.MinimumWidth = 8;
            this.colRecentStudent.Name = "colRecentStudent";
            this.colRecentStudent.ReadOnly = true;
            // 
            // colRecentTest
            // 
            this.colRecentTest.HeaderText = "Test";
            this.colRecentTest.MinimumWidth = 8;
            this.colRecentTest.Name = "colRecentTest";
            this.colRecentTest.ReadOnly = true;
            // 
            // colRecentScore
            // 
            this.colRecentScore.HeaderText = "Score";
            this.colRecentScore.MinimumWidth = 8;
            this.colRecentScore.Name = "colRecentScore";
            this.colRecentScore.ReadOnly = true;
            // 
            // colRecentResult
            // 
            this.colRecentResult.HeaderText = "Result";
            this.colRecentResult.MinimumWidth = 8;
            this.colRecentResult.Name = "colRecentResult";
            this.colRecentResult.ReadOnly = true;
            // 
            // tabQuestionBank
            // 
            this.tabQuestionBank.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabQuestionBank.Controls.Add(this.lblQuestionBankHeader);
            this.tabQuestionBank.Controls.Add(this.lblSubject);
            this.tabQuestionBank.Controls.Add(this.cmbSubject);
            this.tabQuestionBank.Controls.Add(this.lblTopic);
            this.tabQuestionBank.Controls.Add(this.txtTopic);
            this.tabQuestionBank.Controls.Add(this.lblDifficulty);
            this.tabQuestionBank.Controls.Add(this.cmbDifficulty);
            this.tabQuestionBank.Controls.Add(this.lblCognitive);
            this.tabQuestionBank.Controls.Add(this.cmbCognitive);
            this.tabQuestionBank.Controls.Add(this.lblPoints);
            this.tabQuestionBank.Controls.Add(this.numPoints);
            this.tabQuestionBank.Controls.Add(this.lblQuestion);
            this.tabQuestionBank.Controls.Add(this.txtQuestion);
            this.tabQuestionBank.Controls.Add(this.lblChoiceA);
            this.tabQuestionBank.Controls.Add(this.txtChoiceA);
            this.tabQuestionBank.Controls.Add(this.lblChoiceB);
            this.tabQuestionBank.Controls.Add(this.txtChoiceB);
            this.tabQuestionBank.Controls.Add(this.lblChoiceC);
            this.tabQuestionBank.Controls.Add(this.txtChoiceC);
            this.tabQuestionBank.Controls.Add(this.lblChoiceD);
            this.tabQuestionBank.Controls.Add(this.txtChoiceD);
            this.tabQuestionBank.Controls.Add(this.lblCorrect);
            this.tabQuestionBank.Controls.Add(this.cmbCorrect);
            this.tabQuestionBank.Controls.Add(this.btnSaveQuestion);
            this.tabQuestionBank.Controls.Add(this.btnDeleteQuestion);
            this.tabQuestionBank.Controls.Add(this.dgvQuestions);
            this.tabQuestionBank.Location = new System.Drawing.Point(4, 34);
            this.tabQuestionBank.Name = "tabQuestionBank";
            this.tabQuestionBank.Size = new System.Drawing.Size(892, 612);
            this.tabQuestionBank.TabIndex = 1;
            this.tabQuestionBank.Text = "Question Bank";
            // 
            // lblQuestionBankHeader
            // 
            this.lblQuestionBankHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblQuestionBankHeader.Location = new System.Drawing.Point(20, 15);
            this.lblQuestionBankHeader.Name = "lblQuestionBankHeader";
            this.lblQuestionBankHeader.Size = new System.Drawing.Size(500, 32);
            this.lblQuestionBankHeader.TabIndex = 0;
            this.lblQuestionBankHeader.Text = "Question Bank";
            // 
            // lblSubject
            // 
            this.lblSubject.Location = new System.Drawing.Point(20, 60);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(200, 18);
            this.lblSubject.TabIndex = 1;
            this.lblSubject.Text = "Subject";
            // 
            // cmbSubject
            // 
            this.cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.Items.AddRange(new object[] {
            "GE 105",
            "CS 201",
            "MATH 101"});
            this.cmbSubject.Location = new System.Drawing.Point(20, 80);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Size = new System.Drawing.Size(200, 33);
            this.cmbSubject.TabIndex = 2;
            // 
            // lblTopic
            // 
            this.lblTopic.Location = new System.Drawing.Point(235, 60);
            this.lblTopic.Name = "lblTopic";
            this.lblTopic.Size = new System.Drawing.Size(200, 18);
            this.lblTopic.TabIndex = 3;
            this.lblTopic.Text = "Topic";
            // 
            // txtTopic
            // 
            this.txtTopic.Location = new System.Drawing.Point(235, 80);
            this.txtTopic.Name = "txtTopic";
            this.txtTopic.Size = new System.Drawing.Size(200, 31);
            this.txtTopic.TabIndex = 4;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.Location = new System.Drawing.Point(450, 60);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(130, 18);
            this.lblDifficulty.TabIndex = 5;
            this.lblDifficulty.Text = "Difficulty";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Items.AddRange(new object[] {
            "Easy",
            "Average",
            "Difficult"});
            this.cmbDifficulty.Location = new System.Drawing.Point(450, 80);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(130, 33);
            this.cmbDifficulty.TabIndex = 6;
            // 
            // lblCognitive
            // 
            this.lblCognitive.Location = new System.Drawing.Point(595, 60);
            this.lblCognitive.Name = "lblCognitive";
            this.lblCognitive.Size = new System.Drawing.Size(140, 18);
            this.lblCognitive.TabIndex = 7;
            this.lblCognitive.Text = "Cognitive level";
            // 
            // cmbCognitive
            // 
            this.cmbCognitive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCognitive.Items.AddRange(new object[] {
            "Remember",
            "Understand",
            "Apply",
            "Analyze",
            "Evaluate",
            "Create"});
            this.cmbCognitive.Location = new System.Drawing.Point(595, 80);
            this.cmbCognitive.Name = "cmbCognitive";
            this.cmbCognitive.Size = new System.Drawing.Size(140, 33);
            this.cmbCognitive.TabIndex = 8;
            // 
            // lblPoints
            // 
            this.lblPoints.Location = new System.Drawing.Point(750, 60);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(120, 18);
            this.lblPoints.TabIndex = 9;
            this.lblPoints.Text = "Points";
            // 
            // numPoints
            // 
            this.numPoints.Location = new System.Drawing.Point(750, 80);
            this.numPoints.Name = "numPoints";
            this.numPoints.Size = new System.Drawing.Size(120, 31);
            this.numPoints.TabIndex = 10;
            // 
            // lblQuestion
            // 
            this.lblQuestion.Location = new System.Drawing.Point(20, 110);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(850, 18);
            this.lblQuestion.TabIndex = 11;
            this.lblQuestion.Text = "Question";
            // 
            // txtQuestion
            // 
            this.txtQuestion.Location = new System.Drawing.Point(20, 130);
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(850, 31);
            this.txtQuestion.TabIndex = 12;
            // 
            // lblChoiceA
            // 
            this.lblChoiceA.Location = new System.Drawing.Point(20, 160);
            this.lblChoiceA.Name = "lblChoiceA";
            this.lblChoiceA.Size = new System.Drawing.Size(170, 18);
            this.lblChoiceA.TabIndex = 13;
            this.lblChoiceA.Text = "Choice A";
            // 
            // txtChoiceA
            // 
            this.txtChoiceA.Location = new System.Drawing.Point(20, 180);
            this.txtChoiceA.Name = "txtChoiceA";
            this.txtChoiceA.Size = new System.Drawing.Size(170, 31);
            this.txtChoiceA.TabIndex = 14;
            // 
            // lblChoiceB
            // 
            this.lblChoiceB.Location = new System.Drawing.Point(200, 160);
            this.lblChoiceB.Name = "lblChoiceB";
            this.lblChoiceB.Size = new System.Drawing.Size(170, 18);
            this.lblChoiceB.TabIndex = 15;
            this.lblChoiceB.Text = "Choice B";
            // 
            // txtChoiceB
            // 
            this.txtChoiceB.Location = new System.Drawing.Point(200, 180);
            this.txtChoiceB.Name = "txtChoiceB";
            this.txtChoiceB.Size = new System.Drawing.Size(170, 31);
            this.txtChoiceB.TabIndex = 16;
            // 
            // lblChoiceC
            // 
            this.lblChoiceC.Location = new System.Drawing.Point(380, 160);
            this.lblChoiceC.Name = "lblChoiceC";
            this.lblChoiceC.Size = new System.Drawing.Size(170, 18);
            this.lblChoiceC.TabIndex = 17;
            this.lblChoiceC.Text = "Choice C";
            // 
            // txtChoiceC
            // 
            this.txtChoiceC.Location = new System.Drawing.Point(380, 180);
            this.txtChoiceC.Name = "txtChoiceC";
            this.txtChoiceC.Size = new System.Drawing.Size(170, 31);
            this.txtChoiceC.TabIndex = 18;
            // 
            // lblChoiceD
            // 
            this.lblChoiceD.Location = new System.Drawing.Point(560, 160);
            this.lblChoiceD.Name = "lblChoiceD";
            this.lblChoiceD.Size = new System.Drawing.Size(170, 18);
            this.lblChoiceD.TabIndex = 19;
            this.lblChoiceD.Text = "Choice D";
            // 
            // txtChoiceD
            // 
            this.txtChoiceD.Location = new System.Drawing.Point(560, 180);
            this.txtChoiceD.Name = "txtChoiceD";
            this.txtChoiceD.Size = new System.Drawing.Size(170, 31);
            this.txtChoiceD.TabIndex = 20;
            // 
            // lblCorrect
            // 
            this.lblCorrect.Location = new System.Drawing.Point(750, 160);
            this.lblCorrect.Name = "lblCorrect";
            this.lblCorrect.Size = new System.Drawing.Size(120, 18);
            this.lblCorrect.TabIndex = 21;
            this.lblCorrect.Text = "Correct answer";
            // 
            // cmbCorrect
            // 
            this.cmbCorrect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrect.Items.AddRange(new object[] {
            "A",
            "B",
            "C",
            "D"});
            this.cmbCorrect.Location = new System.Drawing.Point(750, 180);
            this.cmbCorrect.Name = "cmbCorrect";
            this.cmbCorrect.Size = new System.Drawing.Size(120, 33);
            this.cmbCorrect.TabIndex = 22;
            // 
            // btnSaveQuestion
            // 
            this.btnSaveQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSaveQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveQuestion.ForeColor = System.Drawing.Color.White;
            this.btnSaveQuestion.Location = new System.Drawing.Point(20, 215);
            this.btnSaveQuestion.Name = "btnSaveQuestion";
            this.btnSaveQuestion.Size = new System.Drawing.Size(110, 32);
            this.btnSaveQuestion.TabIndex = 23;
            this.btnSaveQuestion.Text = "Save";
            this.btnSaveQuestion.UseVisualStyleBackColor = false;
            // 
            // btnDeleteQuestion
            // 
            this.btnDeleteQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnDeleteQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteQuestion.ForeColor = System.Drawing.Color.White;
            this.btnDeleteQuestion.Location = new System.Drawing.Point(140, 215);
            this.btnDeleteQuestion.Name = "btnDeleteQuestion";
            this.btnDeleteQuestion.Size = new System.Drawing.Size(110, 32);
            this.btnDeleteQuestion.TabIndex = 24;
            this.btnDeleteQuestion.Text = "Delete";
            this.btnDeleteQuestion.UseVisualStyleBackColor = false;
            // 
            // dgvQuestions
            // 
            this.dgvQuestions.AllowUserToAddRows = false;
            this.dgvQuestions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvQuestions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuestions.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuestions.ColumnHeadersHeight = 34;
            this.dgvQuestions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colQuestionsQuestion,
            this.colQuestionsTopic,
            this.colQuestionsDifficulty,
            this.colQuestionsAnswer});
            this.dgvQuestions.Location = new System.Drawing.Point(20, 260);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.ReadOnly = true;
            this.dgvQuestions.RowHeadersVisible = false;
            this.dgvQuestions.RowHeadersWidth = 62;
            this.dgvQuestions.Size = new System.Drawing.Size(850, 340);
            this.dgvQuestions.TabIndex = 25;
            // 
            // colQuestionsQuestion
            // 
            this.colQuestionsQuestion.HeaderText = "Question";
            this.colQuestionsQuestion.MinimumWidth = 8;
            this.colQuestionsQuestion.Name = "colQuestionsQuestion";
            this.colQuestionsQuestion.ReadOnly = true;
            // 
            // colQuestionsTopic
            // 
            this.colQuestionsTopic.HeaderText = "Topic";
            this.colQuestionsTopic.MinimumWidth = 8;
            this.colQuestionsTopic.Name = "colQuestionsTopic";
            this.colQuestionsTopic.ReadOnly = true;
            // 
            // colQuestionsDifficulty
            // 
            this.colQuestionsDifficulty.HeaderText = "Difficulty";
            this.colQuestionsDifficulty.MinimumWidth = 8;
            this.colQuestionsDifficulty.Name = "colQuestionsDifficulty";
            this.colQuestionsDifficulty.ReadOnly = true;
            // 
            // colQuestionsAnswer
            // 
            this.colQuestionsAnswer.HeaderText = "Answer";
            this.colQuestionsAnswer.MinimumWidth = 8;
            this.colQuestionsAnswer.Name = "colQuestionsAnswer";
            this.colQuestionsAnswer.ReadOnly = true;
            // 
            // tabCreateTest
            // 
            this.tabCreateTest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabCreateTest.Controls.Add(this.lblCreateTestHeader);
            this.tabCreateTest.Controls.Add(this.lblTitle);
            this.tabCreateTest.Controls.Add(this.txtTitle);
            this.tabCreateTest.Controls.Add(this.lblType);
            this.tabCreateTest.Controls.Add(this.cmbType);
            this.tabCreateTest.Controls.Add(this.lblSection);
            this.tabCreateTest.Controls.Add(this.cmbSection);
            this.tabCreateTest.Controls.Add(this.lblDuration);
            this.tabCreateTest.Controls.Add(this.numDuration);
            this.tabCreateTest.Controls.Add(this.lblPassing);
            this.tabCreateTest.Controls.Add(this.numPassing);
            this.tabCreateTest.Controls.Add(this.lblInstructions);
            this.tabCreateTest.Controls.Add(this.txtInstructions);
            this.tabCreateTest.Controls.Add(this.lblSelect);
            this.tabCreateTest.Controls.Add(this.clbQuestions);
            this.tabCreateTest.Controls.Add(this.btnPublish);
            this.tabCreateTest.Location = new System.Drawing.Point(4, 34);
            this.tabCreateTest.Name = "tabCreateTest";
            this.tabCreateTest.Size = new System.Drawing.Size(892, 612);
            this.tabCreateTest.TabIndex = 2;
            this.tabCreateTest.Text = "Create Test";
            // 
            // lblCreateTestHeader
            // 
            this.lblCreateTestHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCreateTestHeader.Location = new System.Drawing.Point(20, 15);
            this.lblCreateTestHeader.Name = "lblCreateTestHeader";
            this.lblCreateTestHeader.Size = new System.Drawing.Size(500, 32);
            this.lblCreateTestHeader.TabIndex = 0;
            this.lblCreateTestHeader.Text = "Create Test";
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 60);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 18);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Test title";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(20, 80);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(420, 31);
            this.txtTitle.TabIndex = 2;
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(455, 60);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(200, 18);
            this.lblType.TabIndex = 3;
            this.lblType.Text = "Test type";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] {
            "Quiz",
            "Exam",
            "Diagnostic",
            "Practice"});
            this.cmbType.Location = new System.Drawing.Point(455, 80);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(200, 33);
            this.cmbType.TabIndex = 4;
            // 
            // lblSection
            // 
            this.lblSection.Location = new System.Drawing.Point(670, 60);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(200, 18);
            this.lblSection.TabIndex = 5;
            this.lblSection.Text = "Section";
            // 
            // cmbSection
            // 
            this.cmbSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSection.Items.AddRange(new object[] {
            "BSCS-2A",
            "BSED-1B",
            "BSIT-1A"});
            this.cmbSection.Location = new System.Drawing.Point(670, 80);
            this.cmbSection.Name = "cmbSection";
            this.cmbSection.Size = new System.Drawing.Size(200, 33);
            this.cmbSection.TabIndex = 6;
            // 
            // lblDuration
            // 
            this.lblDuration.Location = new System.Drawing.Point(20, 110);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(200, 18);
            this.lblDuration.TabIndex = 7;
            this.lblDuration.Text = "Time limit (minutes)";
            // 
            // numDuration
            // 
            this.numDuration.Location = new System.Drawing.Point(20, 130);
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(200, 31);
            this.numDuration.TabIndex = 8;
            // 
            // lblPassing
            // 
            this.lblPassing.Location = new System.Drawing.Point(235, 110);
            this.lblPassing.Name = "lblPassing";
            this.lblPassing.Size = new System.Drawing.Size(200, 18);
            this.lblPassing.TabIndex = 9;
            this.lblPassing.Text = "Passing score (%)";
            // 
            // numPassing
            // 
            this.numPassing.Location = new System.Drawing.Point(235, 130);
            this.numPassing.Name = "numPassing";
            this.numPassing.Size = new System.Drawing.Size(200, 31);
            this.numPassing.TabIndex = 10;
            // 
            // lblInstructions
            // 
            this.lblInstructions.Location = new System.Drawing.Point(455, 110);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(415, 18);
            this.lblInstructions.TabIndex = 11;
            this.lblInstructions.Text = "Instructions";
            // 
            // txtInstructions
            // 
            this.txtInstructions.Location = new System.Drawing.Point(455, 130);
            this.txtInstructions.Name = "txtInstructions";
            this.txtInstructions.Size = new System.Drawing.Size(415, 31);
            this.txtInstructions.TabIndex = 12;
            // 
            // lblSelect
            // 
            this.lblSelect.Location = new System.Drawing.Point(20, 165);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(300, 18);
            this.lblSelect.TabIndex = 13;
            this.lblSelect.Text = "Select questions";
            // 
            // clbQuestions
            // 
            this.clbQuestions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clbQuestions.Location = new System.Drawing.Point(20, 188);
            this.clbQuestions.Name = "clbQuestions";
            this.clbQuestions.Size = new System.Drawing.Size(850, 368);
            this.clbQuestions.TabIndex = 14;
            // 
            // btnPublish
            // 
            this.btnPublish.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPublish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnPublish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublish.ForeColor = System.Drawing.Color.White;
            this.btnPublish.Location = new System.Drawing.Point(20, 575);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(130, 32);
            this.btnPublish.TabIndex = 15;
            this.btnPublish.Text = "Publish Test";
            this.btnPublish.UseVisualStyleBackColor = false;
            // 
            // tabAdmin
            // 
            this.tabAdmin.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabAdmin.Controls.Add(this.lblAdminHeader);
            this.tabAdmin.Controls.Add(this.dgvTests);
            this.tabAdmin.Controls.Add(this.chkRandomQuestions);
            this.tabAdmin.Controls.Add(this.chkRandomChoices);
            this.tabAdmin.Controls.Add(this.chkShowAnswers);
            this.tabAdmin.Controls.Add(this.chkAllowReview);
            this.tabAdmin.Controls.Add(this.btnOpenTest);
            this.tabAdmin.Controls.Add(this.btnCloseTest);
            this.tabAdmin.Location = new System.Drawing.Point(4, 34);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(892, 612);
            this.tabAdmin.TabIndex = 3;
            this.tabAdmin.Text = "Test Administration";
            // 
            // lblAdminHeader
            // 
            this.lblAdminHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAdminHeader.Location = new System.Drawing.Point(20, 15);
            this.lblAdminHeader.Name = "lblAdminHeader";
            this.lblAdminHeader.Size = new System.Drawing.Size(500, 32);
            this.lblAdminHeader.TabIndex = 0;
            this.lblAdminHeader.Text = "Test Administration";
            // 
            // dgvTests
            // 
            this.dgvTests.AllowUserToAddRows = false;
            this.dgvTests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTests.BackgroundColor = System.Drawing.Color.White;
            this.dgvTests.ColumnHeadersHeight = 34;
            this.dgvTests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTestsTitle,
            this.colTestsSection,
            this.colTestsDuration,
            this.colTestsStatus});
            this.dgvTests.Location = new System.Drawing.Point(20, 65);
            this.dgvTests.Name = "dgvTests";
            this.dgvTests.ReadOnly = true;
            this.dgvTests.RowHeadersVisible = false;
            this.dgvTests.RowHeadersWidth = 62;
            this.dgvTests.Size = new System.Drawing.Size(850, 400);
            this.dgvTests.TabIndex = 1;
            // 
            // colTestsTitle
            // 
            this.colTestsTitle.HeaderText = "Title";
            this.colTestsTitle.MinimumWidth = 8;
            this.colTestsTitle.Name = "colTestsTitle";
            this.colTestsTitle.ReadOnly = true;
            // 
            // colTestsSection
            // 
            this.colTestsSection.HeaderText = "Section";
            this.colTestsSection.MinimumWidth = 8;
            this.colTestsSection.Name = "colTestsSection";
            this.colTestsSection.ReadOnly = true;
            // 
            // colTestsDuration
            // 
            this.colTestsDuration.HeaderText = "Duration";
            this.colTestsDuration.MinimumWidth = 8;
            this.colTestsDuration.Name = "colTestsDuration";
            this.colTestsDuration.ReadOnly = true;
            // 
            // colTestsStatus
            // 
            this.colTestsStatus.HeaderText = "Status";
            this.colTestsStatus.MinimumWidth = 8;
            this.colTestsStatus.Name = "colTestsStatus";
            this.colTestsStatus.ReadOnly = true;
            // 
            // chkRandomQuestions
            // 
            this.chkRandomQuestions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkRandomQuestions.Location = new System.Drawing.Point(20, 485);
            this.chkRandomQuestions.Name = "chkRandomQuestions";
            this.chkRandomQuestions.Size = new System.Drawing.Size(205, 24);
            this.chkRandomQuestions.TabIndex = 2;
            this.chkRandomQuestions.Text = "Randomize questions";
            // 
            // chkRandomChoices
            // 
            this.chkRandomChoices.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkRandomChoices.Location = new System.Drawing.Point(235, 485);
            this.chkRandomChoices.Name = "chkRandomChoices";
            this.chkRandomChoices.Size = new System.Drawing.Size(205, 24);
            this.chkRandomChoices.TabIndex = 3;
            this.chkRandomChoices.Text = "Randomize choices";
            // 
            // chkShowAnswers
            // 
            this.chkShowAnswers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowAnswers.Location = new System.Drawing.Point(450, 485);
            this.chkShowAnswers.Name = "chkShowAnswers";
            this.chkShowAnswers.Size = new System.Drawing.Size(205, 24);
            this.chkShowAnswers.TabIndex = 4;
            this.chkShowAnswers.Text = "Show answers after submit";
            // 
            // chkAllowReview
            // 
            this.chkAllowReview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkAllowReview.Location = new System.Drawing.Point(665, 485);
            this.chkAllowReview.Name = "chkAllowReview";
            this.chkAllowReview.Size = new System.Drawing.Size(205, 24);
            this.chkAllowReview.TabIndex = 5;
            this.chkAllowReview.Text = "Allow review";
            // 
            // btnOpenTest
            // 
            this.btnOpenTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnOpenTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenTest.ForeColor = System.Drawing.Color.White;
            this.btnOpenTest.Location = new System.Drawing.Point(20, 530);
            this.btnOpenTest.Name = "btnOpenTest";
            this.btnOpenTest.Size = new System.Drawing.Size(130, 32);
            this.btnOpenTest.TabIndex = 6;
            this.btnOpenTest.Text = "Open Test";
            this.btnOpenTest.UseVisualStyleBackColor = false;
            // 
            // btnCloseTest
            // 
            this.btnCloseTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCloseTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnCloseTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseTest.ForeColor = System.Drawing.Color.White;
            this.btnCloseTest.Location = new System.Drawing.Point(160, 530);
            this.btnCloseTest.Name = "btnCloseTest";
            this.btnCloseTest.Size = new System.Drawing.Size(130, 32);
            this.btnCloseTest.TabIndex = 7;
            this.btnCloseTest.Text = "Close Test";
            this.btnCloseTest.UseVisualStyleBackColor = false;
            // 
            // tabAnalysis
            // 
            this.tabAnalysis.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabAnalysis.Controls.Add(this.lblAnalysisHeader);
            this.tabAnalysis.Controls.Add(this.lblAnalysisTest);
            this.tabAnalysis.Controls.Add(this.cmbAnalysisTest);
            this.tabAnalysis.Controls.Add(this.dgvItems);
            this.tabAnalysis.Controls.Add(this.lblDistractors);
            this.tabAnalysis.Controls.Add(this.dgvDistractors);
            this.tabAnalysis.Location = new System.Drawing.Point(4, 34);
            this.tabAnalysis.Name = "tabAnalysis";
            this.tabAnalysis.Size = new System.Drawing.Size(892, 612);
            this.tabAnalysis.TabIndex = 4;
            this.tabAnalysis.Text = "Item Analysis";
            // 
            // lblAnalysisHeader
            // 
            this.lblAnalysisHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAnalysisHeader.Location = new System.Drawing.Point(20, 15);
            this.lblAnalysisHeader.Name = "lblAnalysisHeader";
            this.lblAnalysisHeader.Size = new System.Drawing.Size(500, 32);
            this.lblAnalysisHeader.TabIndex = 0;
            this.lblAnalysisHeader.Text = "Item Analysis";
            // 
            // lblAnalysisTest
            // 
            this.lblAnalysisTest.Location = new System.Drawing.Point(20, 60);
            this.lblAnalysisTest.Name = "lblAnalysisTest";
            this.lblAnalysisTest.Size = new System.Drawing.Size(350, 18);
            this.lblAnalysisTest.TabIndex = 1;
            this.lblAnalysisTest.Text = "Test";
            // 
            // cmbAnalysisTest
            // 
            this.cmbAnalysisTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnalysisTest.Items.AddRange(new object[] {
            "GE 105 Midterm"});
            this.cmbAnalysisTest.Location = new System.Drawing.Point(20, 80);
            this.cmbAnalysisTest.Name = "cmbAnalysisTest";
            this.cmbAnalysisTest.Size = new System.Drawing.Size(350, 33);
            this.cmbAnalysisTest.TabIndex = 2;
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersHeight = 34;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemsItem,
            this.colItemsQuestion,
            this.colItemsKey,
            this.colItemsDifficulty,
            this.colItemsDiscrimination,
            this.colItemsRemarks});
            this.dgvItems.Location = new System.Drawing.Point(20, 115);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowHeadersWidth = 62;
            this.dgvItems.Size = new System.Drawing.Size(850, 290);
            this.dgvItems.TabIndex = 3;
            // 
            // colItemsItem
            // 
            this.colItemsItem.HeaderText = "Item";
            this.colItemsItem.MinimumWidth = 8;
            this.colItemsItem.Name = "colItemsItem";
            this.colItemsItem.ReadOnly = true;
            // 
            // colItemsQuestion
            // 
            this.colItemsQuestion.HeaderText = "Question";
            this.colItemsQuestion.MinimumWidth = 8;
            this.colItemsQuestion.Name = "colItemsQuestion";
            this.colItemsQuestion.ReadOnly = true;
            // 
            // colItemsKey
            // 
            this.colItemsKey.HeaderText = "Key";
            this.colItemsKey.MinimumWidth = 8;
            this.colItemsKey.Name = "colItemsKey";
            this.colItemsKey.ReadOnly = true;
            // 
            // colItemsDifficulty
            // 
            this.colItemsDifficulty.HeaderText = "Difficulty";
            this.colItemsDifficulty.MinimumWidth = 8;
            this.colItemsDifficulty.Name = "colItemsDifficulty";
            this.colItemsDifficulty.ReadOnly = true;
            // 
            // colItemsDiscrimination
            // 
            this.colItemsDiscrimination.HeaderText = "Discrimination";
            this.colItemsDiscrimination.MinimumWidth = 8;
            this.colItemsDiscrimination.Name = "colItemsDiscrimination";
            this.colItemsDiscrimination.ReadOnly = true;
            // 
            // colItemsRemarks
            // 
            this.colItemsRemarks.HeaderText = "Remarks";
            this.colItemsRemarks.MinimumWidth = 8;
            this.colItemsRemarks.Name = "colItemsRemarks";
            this.colItemsRemarks.ReadOnly = true;
            // 
            // lblDistractors
            // 
            this.lblDistractors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDistractors.Location = new System.Drawing.Point(20, 420);
            this.lblDistractors.Name = "lblDistractors";
            this.lblDistractors.Size = new System.Drawing.Size(300, 18);
            this.lblDistractors.TabIndex = 4;
            this.lblDistractors.Text = "Distractor analysis";
            // 
            // dgvDistractors
            // 
            this.dgvDistractors.AllowUserToAddRows = false;
            this.dgvDistractors.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDistractors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDistractors.BackgroundColor = System.Drawing.Color.White;
            this.dgvDistractors.ColumnHeadersHeight = 34;
            this.dgvDistractors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDistractorsChoice,
            this.colDistractorsTotal,
            this.colDistractorsUpperGroup,
            this.colDistractorsLowerGroup});
            this.dgvDistractors.Location = new System.Drawing.Point(20, 443);
            this.dgvDistractors.Name = "dgvDistractors";
            this.dgvDistractors.ReadOnly = true;
            this.dgvDistractors.RowHeadersVisible = false;
            this.dgvDistractors.RowHeadersWidth = 62;
            this.dgvDistractors.Size = new System.Drawing.Size(850, 155);
            this.dgvDistractors.TabIndex = 5;
            // 
            // colDistractorsChoice
            // 
            this.colDistractorsChoice.HeaderText = "Choice";
            this.colDistractorsChoice.MinimumWidth = 8;
            this.colDistractorsChoice.Name = "colDistractorsChoice";
            this.colDistractorsChoice.ReadOnly = true;
            // 
            // colDistractorsTotal
            // 
            this.colDistractorsTotal.HeaderText = "Total";
            this.colDistractorsTotal.MinimumWidth = 8;
            this.colDistractorsTotal.Name = "colDistractorsTotal";
            this.colDistractorsTotal.ReadOnly = true;
            // 
            // colDistractorsUpperGroup
            // 
            this.colDistractorsUpperGroup.HeaderText = "Upper Group";
            this.colDistractorsUpperGroup.MinimumWidth = 8;
            this.colDistractorsUpperGroup.Name = "colDistractorsUpperGroup";
            this.colDistractorsUpperGroup.ReadOnly = true;
            // 
            // colDistractorsLowerGroup
            // 
            this.colDistractorsLowerGroup.HeaderText = "Lower Group";
            this.colDistractorsLowerGroup.MinimumWidth = 8;
            this.colDistractorsLowerGroup.Name = "colDistractorsLowerGroup";
            this.colDistractorsLowerGroup.ReadOnly = true;
            // 
            // tabReports
            // 
            this.tabReports.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabReports.Controls.Add(this.lblReportsHeader);
            this.tabReports.Controls.Add(this.lblReportType);
            this.tabReports.Controls.Add(this.cmbReportType);
            this.tabReports.Controls.Add(this.lblReportTest);
            this.tabReports.Controls.Add(this.cmbReportTest);
            this.tabReports.Controls.Add(this.btnGenerate);
            this.tabReports.Controls.Add(this.btnExport);
            this.tabReports.Controls.Add(this.dgvReport);
            this.tabReports.Location = new System.Drawing.Point(4, 34);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(892, 612);
            this.tabReports.TabIndex = 5;
            this.tabReports.Text = "Reports";
            // 
            // lblReportsHeader
            // 
            this.lblReportsHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblReportsHeader.Location = new System.Drawing.Point(20, 15);
            this.lblReportsHeader.Name = "lblReportsHeader";
            this.lblReportsHeader.Size = new System.Drawing.Size(500, 32);
            this.lblReportsHeader.TabIndex = 0;
            this.lblReportsHeader.Text = "Reports";
            // 
            // lblReportType
            // 
            this.lblReportType.Location = new System.Drawing.Point(20, 60);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(250, 18);
            this.lblReportType.TabIndex = 1;
            this.lblReportType.Text = "Report";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Items.AddRange(new object[] {
            "Class performance",
            "Item analysis",
            "Test quality"});
            this.cmbReportType.Location = new System.Drawing.Point(20, 80);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(250, 33);
            this.cmbReportType.TabIndex = 2;
            // 
            // lblReportTest
            // 
            this.lblReportTest.Location = new System.Drawing.Point(285, 60);
            this.lblReportTest.Name = "lblReportTest";
            this.lblReportTest.Size = new System.Drawing.Size(300, 18);
            this.lblReportTest.TabIndex = 3;
            this.lblReportTest.Text = "Test";
            // 
            // cmbReportTest
            // 
            this.cmbReportTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportTest.Items.AddRange(new object[] {
            "GE 105 Midterm"});
            this.cmbReportTest.Location = new System.Drawing.Point(285, 80);
            this.cmbReportTest.Name = "cmbReportTest";
            this.cmbReportTest.Size = new System.Drawing.Size(300, 33);
            this.cmbReportTest.TabIndex = 4;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(600, 78);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(110, 28);
            this.btnGenerate.TabIndex = 5;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(720, 78);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(110, 28);
            this.btnExport.TabIndex = 6;
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersHeight = 34;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReportStudent,
            this.colReportScore,
            this.colReportPercentage,
            this.colReportGrade,
            this.colReportResult});
            this.dgvReport.Location = new System.Drawing.Point(20, 120);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.RowHeadersWidth = 62;
            this.dgvReport.Size = new System.Drawing.Size(850, 478);
            this.dgvReport.TabIndex = 7;
            // 
            // colReportStudent
            // 
            this.colReportStudent.HeaderText = "Student";
            this.colReportStudent.MinimumWidth = 8;
            this.colReportStudent.Name = "colReportStudent";
            this.colReportStudent.ReadOnly = true;
            // 
            // colReportScore
            // 
            this.colReportScore.HeaderText = "Score";
            this.colReportScore.MinimumWidth = 8;
            this.colReportScore.Name = "colReportScore";
            this.colReportScore.ReadOnly = true;
            // 
            // colReportPercentage
            // 
            this.colReportPercentage.HeaderText = "Percentage";
            this.colReportPercentage.MinimumWidth = 8;
            this.colReportPercentage.Name = "colReportPercentage";
            this.colReportPercentage.ReadOnly = true;
            // 
            // colReportGrade
            // 
            this.colReportGrade.HeaderText = "Grade";
            this.colReportGrade.MinimumWidth = 8;
            this.colReportGrade.Name = "colReportGrade";
            this.colReportGrade.ReadOnly = true;
            // 
            // colReportResult
            // 
            this.colReportResult.HeaderText = "Result";
            this.colReportResult.MinimumWidth = 8;
            this.colReportResult.Name = "colReportResult";
            this.colReportResult.ReadOnly = true;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnQuestionBank);
            this.pnlSidebar.Controls.Add(this.btnCreateTest);
            this.pnlSidebar.Controls.Add(this.btnAdmin);
            this.pnlSidebar.Controls.Add(this.btnAnalysis);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 650);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(15, 20);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(170, 30);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "EduMetric Pro";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 70);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(180, 40);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnQuestionBank
            // 
            this.btnQuestionBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnQuestionBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuestionBank.ForeColor = System.Drawing.Color.White;
            this.btnQuestionBank.Location = new System.Drawing.Point(10, 118);
            this.btnQuestionBank.Name = "btnQuestionBank";
            this.btnQuestionBank.Size = new System.Drawing.Size(180, 40);
            this.btnQuestionBank.TabIndex = 2;
            this.btnQuestionBank.Text = "Question Bank";
            this.btnQuestionBank.UseVisualStyleBackColor = false;
            this.btnQuestionBank.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnCreateTest
            // 
            this.btnCreateTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnCreateTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateTest.ForeColor = System.Drawing.Color.White;
            this.btnCreateTest.Location = new System.Drawing.Point(10, 166);
            this.btnCreateTest.Name = "btnCreateTest";
            this.btnCreateTest.Size = new System.Drawing.Size(180, 40);
            this.btnCreateTest.TabIndex = 3;
            this.btnCreateTest.Text = "Create Test";
            this.btnCreateTest.UseVisualStyleBackColor = false;
            this.btnCreateTest.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.Location = new System.Drawing.Point(10, 214);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(180, 40);
            this.btnAdmin.TabIndex = 4;
            this.btnAdmin.Text = "Test Administration";
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnAnalysis
            // 
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Location = new System.Drawing.Point(10, 262);
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.Size = new System.Drawing.Size(180, 40);
            this.btnAnalysis.TabIndex = 5;
            this.btnAnalysis.Text = "Item Analysis";
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(10, 310);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(180, 40);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Navy;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(12, 356);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(175, 40);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // TeacherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tbcTeacher);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TeacherForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EduMetric Pro - Teacher";
            this.tbcTeacher.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.tabQuestionBank.ResumeLayout(false);
            this.tabQuestionBank.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.tabCreateTest.ResumeLayout(false);
            this.tabCreateTest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPassing)).EndInit();
            this.tabAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTests)).EndInit();
            this.tabAnalysis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDistractors)).EndInit();
            this.tabReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TabControl tbcTeacher;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.Label lblDashboardHeader;
        private System.Windows.Forms.TabPage tabQuestionBank;
        private System.Windows.Forms.Label lblQuestionBankHeader;
        private System.Windows.Forms.TabPage tabCreateTest;
        private System.Windows.Forms.Label lblCreateTestHeader;
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.Label lblAdminHeader;
        private System.Windows.Forms.TabPage tabAnalysis;
        private System.Windows.Forms.Label lblAnalysisHeader;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Label lblReportsHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnQuestionBank;
        private System.Windows.Forms.Button btnCreateTest;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnAnalysis;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Label lblTotalTests;
        private System.Windows.Forms.Label lblTotalQuestions;
        private System.Windows.Forms.Label lblTotalSubmissions;
        private System.Windows.Forms.Label lblPoorItems;
        private System.Windows.Forms.Label lblUpcoming;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingStatus;
        private System.Windows.Forms.DataGridView dgvUpcoming;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentTest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentResult;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Label lblTopic;
        private System.Windows.Forms.TextBox txtTopic;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblCognitive;
        private System.Windows.Forms.ComboBox cmbCognitive;
        private System.Windows.Forms.Label lblPoints;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Label lblChoiceA;
        private System.Windows.Forms.TextBox txtChoiceA;
        private System.Windows.Forms.Label lblChoiceB;
        private System.Windows.Forms.TextBox txtChoiceB;
        private System.Windows.Forms.Label lblChoiceC;
        private System.Windows.Forms.TextBox txtChoiceC;
        private System.Windows.Forms.Label lblChoiceD;
        private System.Windows.Forms.TextBox txtChoiceD;
        private System.Windows.Forms.Label lblCorrect;
        private System.Windows.Forms.ComboBox cmbCorrect;
        private System.Windows.Forms.Button btnSaveQuestion;
        private System.Windows.Forms.Button btnDeleteQuestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestionsQuestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestionsTopic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestionsDifficulty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestionsAnswer;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.ComboBox cmbSection;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblPassing;
        private System.Windows.Forms.NumericUpDown numPassing;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtInstructions;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.CheckedListBox clbQuestions;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTestsTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTestsSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTestsDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTestsStatus;
        private System.Windows.Forms.DataGridView dgvTests;
        private System.Windows.Forms.CheckBox chkRandomQuestions;
        private System.Windows.Forms.CheckBox chkRandomChoices;
        private System.Windows.Forms.CheckBox chkShowAnswers;
        private System.Windows.Forms.CheckBox chkAllowReview;
        private System.Windows.Forms.Button btnOpenTest;
        private System.Windows.Forms.Button btnCloseTest;
        private System.Windows.Forms.Label lblAnalysisTest;
        private System.Windows.Forms.ComboBox cmbAnalysisTest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsQuestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsDifficulty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsDiscrimination;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemsRemarks;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Label lblDistractors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistractorsChoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistractorsTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistractorsUpperGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistractorsLowerGroup;
        private System.Windows.Forms.DataGridView dgvDistractors;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblReportTest;
        private System.Windows.Forms.ComboBox cmbReportTest;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportGrade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReportResult;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnLogout;
    }
}
