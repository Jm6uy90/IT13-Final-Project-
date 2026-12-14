namespace Student_Assessment_System_with_Item_Analysis
{
    partial class StudentForm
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
            this.tbcStudent = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.lblDashboardHeader = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lblTaken = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblUpcoming = new System.Windows.Forms.Label();
            this.dgvUpcoming = new System.Windows.Forms.DataGridView();
            this.colUpcomingTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpcomingStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabTakeTest = new System.Windows.Forms.TabPage();
            this.lblTakeTestHeader = new System.Windows.Forms.Label();
            this.lblTest = new System.Windows.Forms.Label();
            this.cmbTest = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.prgExam = new System.Windows.Forms.ProgressBar();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.radChoiceA = new System.Windows.Forms.RadioButton();
            this.radChoiceB = new System.Windows.Forms.RadioButton();
            this.radChoiceC = new System.Windows.Forms.RadioButton();
            this.radChoiceD = new System.Windows.Forms.RadioButton();
            this.chkFlag = new System.Windows.Forms.CheckBox();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.tabResults = new System.Windows.Forms.TabPage();
            this.lblResultsHeader = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.lblTopics = new System.Windows.Forms.Label();
            this.dgvTopics = new System.Windows.Forms.DataGridView();
            this.colTopicsTopic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopicsCorrect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopicsItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopicsPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblReview = new System.Windows.Forms.Label();
            this.dgvReview = new System.Windows.Forms.DataGridView();
            this.colReviewItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReviewQuestion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReviewYourAnswer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReviewCorrectAnswer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReviewRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.lblHistoryHeader = new System.Windows.Forms.Label();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colHistoryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryTest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryGrade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnTakeTest = new System.Windows.Forms.Button();
            this.btnResults = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tbcStudent.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).BeginInit();
            this.tabTakeTest.SuspendLayout();
            this.tabResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReview)).BeginInit();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcStudent
            // 
            this.tbcStudent.Controls.Add(this.tabDashboard);
            this.tbcStudent.Controls.Add(this.tabTakeTest);
            this.tbcStudent.Controls.Add(this.tabResults);
            this.tbcStudent.Controls.Add(this.tabHistory);
            this.tbcStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcStudent.Location = new System.Drawing.Point(200, 0);
            this.tbcStudent.Name = "tbcStudent";
            this.tbcStudent.SelectedIndex = 0;
            this.tbcStudent.Size = new System.Drawing.Size(900, 650);
            this.tbcStudent.TabIndex = 0;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabDashboard.Controls.Add(this.lblDashboardHeader);
            this.tabDashboard.Controls.Add(this.lblAvailable);
            this.tabDashboard.Controls.Add(this.lblTaken);
            this.tabDashboard.Controls.Add(this.lblAverage);
            this.tabDashboard.Controls.Add(this.lblUpcoming);
            this.tabDashboard.Controls.Add(this.dgvUpcoming);
            this.tabDashboard.Location = new System.Drawing.Point(4, 34);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Size = new System.Drawing.Size(892, 612);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "Dashboard";
            // 
            // lblDashboardHeader
            // 
            this.lblDashboardHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDashboardHeader.Location = new System.Drawing.Point(33, 13);
            this.lblDashboardHeader.Name = "lblDashboardHeader";
            this.lblDashboardHeader.Size = new System.Drawing.Size(500, 52);
            this.lblDashboardHeader.TabIndex = 0;
            this.lblDashboardHeader.Text = "Dashboard";
            // 
            // lblAvailable
            // 
            this.lblAvailable.BackColor = System.Drawing.Color.White;
            this.lblAvailable.Location = new System.Drawing.Point(20, 65);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(270, 60);
            this.lblAvailable.TabIndex = 1;
            this.lblAvailable.Text = "Available tests: 0";
            this.lblAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTaken
            // 
            this.lblTaken.BackColor = System.Drawing.Color.White;
            this.lblTaken.Location = new System.Drawing.Point(305, 65);
            this.lblTaken.Name = "lblTaken";
            this.lblTaken.Size = new System.Drawing.Size(270, 60);
            this.lblTaken.TabIndex = 2;
            this.lblTaken.Text = "Tests taken: 0";
            this.lblTaken.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAverage
            // 
            this.lblAverage.BackColor = System.Drawing.Color.White;
            this.lblAverage.Location = new System.Drawing.Point(590, 65);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(270, 60);
            this.lblAverage.TabIndex = 3;
            this.lblAverage.Text = "Average score: 0%";
            this.lblAverage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUpcoming
            // 
            this.lblUpcoming.Location = new System.Drawing.Point(20, 145);
            this.lblUpcoming.Name = "lblUpcoming";
            this.lblUpcoming.Size = new System.Drawing.Size(300, 18);
            this.lblUpcoming.TabIndex = 4;
            this.lblUpcoming.Text = "Upcoming tests";
            // 
            // dgvUpcoming
            // 
            this.dgvUpcoming.AllowUserToAddRows = false;
            this.dgvUpcoming.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcoming.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcoming.ColumnHeadersHeight = 34;
            this.dgvUpcoming.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUpcomingTitle,
            this.colUpcomingSubject,
            this.colUpcomingDueDate,
            this.colUpcomingDuration,
            this.colUpcomingStatus});
            this.dgvUpcoming.Location = new System.Drawing.Point(20, 168);
            this.dgvUpcoming.Name = "dgvUpcoming";
            this.dgvUpcoming.ReadOnly = true;
            this.dgvUpcoming.RowHeadersVisible = false;
            this.dgvUpcoming.RowHeadersWidth = 62;
            this.dgvUpcoming.Size = new System.Drawing.Size(850, 430);
            this.dgvUpcoming.TabIndex = 5;
            // 
            // colUpcomingTitle
            // 
            this.colUpcomingTitle.HeaderText = "Title";
            this.colUpcomingTitle.MinimumWidth = 8;
            this.colUpcomingTitle.Name = "colUpcomingTitle";
            this.colUpcomingTitle.ReadOnly = true;
            // 
            // colUpcomingSubject
            // 
            this.colUpcomingSubject.HeaderText = "Subject";
            this.colUpcomingSubject.MinimumWidth = 8;
            this.colUpcomingSubject.Name = "colUpcomingSubject";
            this.colUpcomingSubject.ReadOnly = true;
            // 
            // colUpcomingDueDate
            // 
            this.colUpcomingDueDate.HeaderText = "Due Date";
            this.colUpcomingDueDate.MinimumWidth = 8;
            this.colUpcomingDueDate.Name = "colUpcomingDueDate";
            this.colUpcomingDueDate.ReadOnly = true;
            // 
            // colUpcomingDuration
            // 
            this.colUpcomingDuration.HeaderText = "Duration";
            this.colUpcomingDuration.MinimumWidth = 8;
            this.colUpcomingDuration.Name = "colUpcomingDuration";
            this.colUpcomingDuration.ReadOnly = true;
            // 
            // colUpcomingStatus
            // 
            this.colUpcomingStatus.HeaderText = "Status";
            this.colUpcomingStatus.MinimumWidth = 8;
            this.colUpcomingStatus.Name = "colUpcomingStatus";
            this.colUpcomingStatus.ReadOnly = true;
            // 
            // tabTakeTest
            // 
            this.tabTakeTest.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabTakeTest.Controls.Add(this.lblTakeTestHeader);
            this.tabTakeTest.Controls.Add(this.lblTest);
            this.tabTakeTest.Controls.Add(this.cmbTest);
            this.tabTakeTest.Controls.Add(this.btnStart);
            this.tabTakeTest.Controls.Add(this.lblTimer);
            this.tabTakeTest.Controls.Add(this.lblProgress);
            this.tabTakeTest.Controls.Add(this.prgExam);
            this.tabTakeTest.Controls.Add(this.lblQuestion);
            this.tabTakeTest.Controls.Add(this.radChoiceA);
            this.tabTakeTest.Controls.Add(this.radChoiceB);
            this.tabTakeTest.Controls.Add(this.radChoiceC);
            this.tabTakeTest.Controls.Add(this.radChoiceD);
            this.tabTakeTest.Controls.Add(this.chkFlag);
            this.tabTakeTest.Controls.Add(this.btnPrevious);
            this.tabTakeTest.Controls.Add(this.btnNext);
            this.tabTakeTest.Controls.Add(this.btnSubmit);
            this.tabTakeTest.Location = new System.Drawing.Point(4, 34);
            this.tabTakeTest.Name = "tabTakeTest";
            this.tabTakeTest.Size = new System.Drawing.Size(892, 612);
            this.tabTakeTest.TabIndex = 1;
            this.tabTakeTest.Text = "Take Test";
            // 
            // lblTakeTestHeader
            // 
            this.lblTakeTestHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTakeTestHeader.Location = new System.Drawing.Point(20, 15);
            this.lblTakeTestHeader.Name = "lblTakeTestHeader";
            this.lblTakeTestHeader.Size = new System.Drawing.Size(500, 32);
            this.lblTakeTestHeader.TabIndex = 0;
            this.lblTakeTestHeader.Text = "Take Test";
            // 
            // lblTest
            // 
            this.lblTest.Location = new System.Drawing.Point(20, 60);
            this.lblTest.Name = "lblTest";
            this.lblTest.Size = new System.Drawing.Size(400, 18);
            this.lblTest.TabIndex = 1;
            this.lblTest.Text = "Select test";
            // 
            // cmbTest
            // 
            this.cmbTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTest.Items.AddRange(new object[] {
            "GE 105 Midterm"});
            this.cmbTest.Location = new System.Drawing.Point(20, 80);
            this.cmbTest.Name = "cmbTest";
            this.cmbTest.Size = new System.Drawing.Size(400, 33);
            this.cmbTest.TabIndex = 2;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(440, 78);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(110, 28);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "Start Test";
            this.btnStart.UseVisualStyleBackColor = false;
            // 
            // lblTimer
            // 
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTimer.Location = new System.Drawing.Point(720, 75);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(150, 30);
            this.lblTimer.TabIndex = 4;
            this.lblTimer.Text = "00:00:00";
            // 
            // lblProgress
            // 
            this.lblProgress.Location = new System.Drawing.Point(20, 130);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(300, 20);
            this.lblProgress.TabIndex = 5;
            this.lblProgress.Text = "Question 0 of 0";
            // 
            // prgExam
            // 
            this.prgExam.Location = new System.Drawing.Point(20, 153);
            this.prgExam.Name = "prgExam";
            this.prgExam.Size = new System.Drawing.Size(850, 12);
            this.prgExam.TabIndex = 6;
            // 
            // lblQuestion
            // 
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblQuestion.Location = new System.Drawing.Point(20, 190);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(850, 60);
            this.lblQuestion.TabIndex = 7;
            this.lblQuestion.Text = "Question text appears here.";
            // 
            // radChoiceA
            // 
            this.radChoiceA.Location = new System.Drawing.Point(35, 265);
            this.radChoiceA.Name = "radChoiceA";
            this.radChoiceA.Size = new System.Drawing.Size(800, 30);
            this.radChoiceA.TabIndex = 8;
            this.radChoiceA.Text = "Choice A";
            // 
            // radChoiceB
            // 
            this.radChoiceB.Location = new System.Drawing.Point(35, 310);
            this.radChoiceB.Name = "radChoiceB";
            this.radChoiceB.Size = new System.Drawing.Size(800, 30);
            this.radChoiceB.TabIndex = 9;
            this.radChoiceB.Text = "Choice B";
            // 
            // radChoiceC
            // 
            this.radChoiceC.Location = new System.Drawing.Point(35, 355);
            this.radChoiceC.Name = "radChoiceC";
            this.radChoiceC.Size = new System.Drawing.Size(800, 30);
            this.radChoiceC.TabIndex = 10;
            this.radChoiceC.Text = "Choice C";
            // 
            // radChoiceD
            // 
            this.radChoiceD.Location = new System.Drawing.Point(35, 400);
            this.radChoiceD.Name = "radChoiceD";
            this.radChoiceD.Size = new System.Drawing.Size(800, 30);
            this.radChoiceD.TabIndex = 11;
            this.radChoiceD.Text = "Choice D";
            // 
            // chkFlag
            // 
            this.chkFlag.Location = new System.Drawing.Point(20, 460);
            this.chkFlag.Name = "chkFlag";
            this.chkFlag.Size = new System.Drawing.Size(200, 24);
            this.chkFlag.TabIndex = 12;
            this.chkFlag.Text = "Flag for review";
            // 
            // btnPrevious
            // 
            this.btnPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrevious.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.Location = new System.Drawing.Point(20, 560);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(120, 32);
            this.btnPrevious.TabIndex = 13;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(150, 560);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(120, 32);
            this.btnNext.TabIndex = 14;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(740, 560);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(130, 32);
            this.btnSubmit.TabIndex = 15;
            this.btnSubmit.Text = "Submit Test";
            this.btnSubmit.UseVisualStyleBackColor = false;
            // 
            // tabResults
            // 
            this.tabResults.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabResults.Controls.Add(this.lblResultsHeader);
            this.tabResults.Controls.Add(this.lblScore);
            this.tabResults.Controls.Add(this.lblGrade);
            this.tabResults.Controls.Add(this.lblRemarks);
            this.tabResults.Controls.Add(this.lblTopics);
            this.tabResults.Controls.Add(this.dgvTopics);
            this.tabResults.Controls.Add(this.lblReview);
            this.tabResults.Controls.Add(this.dgvReview);
            this.tabResults.Location = new System.Drawing.Point(4, 34);
            this.tabResults.Name = "tabResults";
            this.tabResults.Size = new System.Drawing.Size(892, 612);
            this.tabResults.TabIndex = 2;
            this.tabResults.Text = "Results and Feedback";
            // 
            // lblResultsHeader
            // 
            this.lblResultsHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblResultsHeader.Location = new System.Drawing.Point(20, 15);
            this.lblResultsHeader.Name = "lblResultsHeader";
            this.lblResultsHeader.Size = new System.Drawing.Size(500, 32);
            this.lblResultsHeader.TabIndex = 0;
            this.lblResultsHeader.Text = "Results and Feedback";
            // 
            // lblScore
            // 
            this.lblScore.Location = new System.Drawing.Point(20, 65);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(270, 50);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Score: -";
            // 
            // lblGrade
            // 
            this.lblGrade.Location = new System.Drawing.Point(305, 65);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(270, 50);
            this.lblGrade.TabIndex = 2;
            this.lblGrade.Text = "Grade: -";
            // 
            // lblRemarks
            // 
            this.lblRemarks.Location = new System.Drawing.Point(590, 65);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(270, 50);
            this.lblRemarks.TabIndex = 3;
            this.lblRemarks.Text = "Result: -";
            // 
            // lblTopics
            // 
            this.lblTopics.Location = new System.Drawing.Point(20, 125);
            this.lblTopics.Name = "lblTopics";
            this.lblTopics.Size = new System.Drawing.Size(300, 18);
            this.lblTopics.TabIndex = 4;
            this.lblTopics.Text = "Performance by topic";
            // 
            // dgvTopics
            // 
            this.dgvTopics.AllowUserToAddRows = false;
            this.dgvTopics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTopics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopics.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopics.ColumnHeadersHeight = 34;
            this.dgvTopics.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTopicsTopic,
            this.colTopicsCorrect,
            this.colTopicsItems,
            this.colTopicsPercentage});
            this.dgvTopics.Location = new System.Drawing.Point(20, 148);
            this.dgvTopics.Name = "dgvTopics";
            this.dgvTopics.ReadOnly = true;
            this.dgvTopics.RowHeadersVisible = false;
            this.dgvTopics.RowHeadersWidth = 62;
            this.dgvTopics.Size = new System.Drawing.Size(850, 150);
            this.dgvTopics.TabIndex = 5;
            // 
            // colTopicsTopic
            // 
            this.colTopicsTopic.HeaderText = "Topic";
            this.colTopicsTopic.MinimumWidth = 8;
            this.colTopicsTopic.Name = "colTopicsTopic";
            this.colTopicsTopic.ReadOnly = true;
            // 
            // colTopicsCorrect
            // 
            this.colTopicsCorrect.HeaderText = "Correct";
            this.colTopicsCorrect.MinimumWidth = 8;
            this.colTopicsCorrect.Name = "colTopicsCorrect";
            this.colTopicsCorrect.ReadOnly = true;
            // 
            // colTopicsItems
            // 
            this.colTopicsItems.HeaderText = "Items";
            this.colTopicsItems.MinimumWidth = 8;
            this.colTopicsItems.Name = "colTopicsItems";
            this.colTopicsItems.ReadOnly = true;
            // 
            // colTopicsPercentage
            // 
            this.colTopicsPercentage.HeaderText = "Percentage";
            this.colTopicsPercentage.MinimumWidth = 8;
            this.colTopicsPercentage.Name = "colTopicsPercentage";
            this.colTopicsPercentage.ReadOnly = true;
            // 
            // lblReview
            // 
            this.lblReview.Location = new System.Drawing.Point(20, 315);
            this.lblReview.Name = "lblReview";
            this.lblReview.Size = new System.Drawing.Size(300, 18);
            this.lblReview.TabIndex = 6;
            this.lblReview.Text = "Answer review";
            // 
            // dgvReview
            // 
            this.dgvReview.AllowUserToAddRows = false;
            this.dgvReview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReview.BackgroundColor = System.Drawing.Color.White;
            this.dgvReview.ColumnHeadersHeight = 34;
            this.dgvReview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReviewItem,
            this.colReviewQuestion,
            this.colReviewYourAnswer,
            this.colReviewCorrectAnswer,
            this.colReviewRemarks});
            this.dgvReview.Location = new System.Drawing.Point(20, 338);
            this.dgvReview.Name = "dgvReview";
            this.dgvReview.ReadOnly = true;
            this.dgvReview.RowHeadersVisible = false;
            this.dgvReview.RowHeadersWidth = 62;
            this.dgvReview.Size = new System.Drawing.Size(850, 260);
            this.dgvReview.TabIndex = 7;
            // 
            // colReviewItem
            // 
            this.colReviewItem.HeaderText = "Item";
            this.colReviewItem.MinimumWidth = 8;
            this.colReviewItem.Name = "colReviewItem";
            this.colReviewItem.ReadOnly = true;
            // 
            // colReviewQuestion
            // 
            this.colReviewQuestion.HeaderText = "Question";
            this.colReviewQuestion.MinimumWidth = 8;
            this.colReviewQuestion.Name = "colReviewQuestion";
            this.colReviewQuestion.ReadOnly = true;
            // 
            // colReviewYourAnswer
            // 
            this.colReviewYourAnswer.HeaderText = "Your Answer";
            this.colReviewYourAnswer.MinimumWidth = 8;
            this.colReviewYourAnswer.Name = "colReviewYourAnswer";
            this.colReviewYourAnswer.ReadOnly = true;
            // 
            // colReviewCorrectAnswer
            // 
            this.colReviewCorrectAnswer.HeaderText = "Correct Answer";
            this.colReviewCorrectAnswer.MinimumWidth = 8;
            this.colReviewCorrectAnswer.Name = "colReviewCorrectAnswer";
            this.colReviewCorrectAnswer.ReadOnly = true;
            // 
            // colReviewRemarks
            // 
            this.colReviewRemarks.HeaderText = "Remarks";
            this.colReviewRemarks.MinimumWidth = 8;
            this.colReviewRemarks.Name = "colReviewRemarks";
            this.colReviewRemarks.ReadOnly = true;
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabHistory.Controls.Add(this.lblHistoryHeader);
            this.tabHistory.Controls.Add(this.dgvHistory);
            this.tabHistory.Location = new System.Drawing.Point(4, 34);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(892, 612);
            this.tabHistory.TabIndex = 3;
            this.tabHistory.Text = "Performance History";
            // 
            // lblHistoryHeader
            // 
            this.lblHistoryHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHistoryHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHistoryHeader.Name = "lblHistoryHeader";
            this.lblHistoryHeader.Size = new System.Drawing.Size(500, 32);
            this.lblHistoryHeader.TabIndex = 0;
            this.lblHistoryHeader.Text = "Performance History";
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistory.ColumnHeadersHeight = 34;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHistoryDate,
            this.colHistoryTest,
            this.colHistoryScore,
            this.colHistoryPercentage,
            this.colHistoryGrade});
            this.dgvHistory.Location = new System.Drawing.Point(20, 65);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowHeadersWidth = 62;
            this.dgvHistory.Size = new System.Drawing.Size(850, 530);
            this.dgvHistory.TabIndex = 1;
            // 
            // colHistoryDate
            // 
            this.colHistoryDate.HeaderText = "Date";
            this.colHistoryDate.MinimumWidth = 8;
            this.colHistoryDate.Name = "colHistoryDate";
            this.colHistoryDate.ReadOnly = true;
            // 
            // colHistoryTest
            // 
            this.colHistoryTest.HeaderText = "Test";
            this.colHistoryTest.MinimumWidth = 8;
            this.colHistoryTest.Name = "colHistoryTest";
            this.colHistoryTest.ReadOnly = true;
            // 
            // colHistoryScore
            // 
            this.colHistoryScore.HeaderText = "Score";
            this.colHistoryScore.MinimumWidth = 8;
            this.colHistoryScore.Name = "colHistoryScore";
            this.colHistoryScore.ReadOnly = true;
            // 
            // colHistoryPercentage
            // 
            this.colHistoryPercentage.HeaderText = "Percentage";
            this.colHistoryPercentage.MinimumWidth = 8;
            this.colHistoryPercentage.Name = "colHistoryPercentage";
            this.colHistoryPercentage.ReadOnly = true;
            // 
            // colHistoryGrade
            // 
            this.colHistoryGrade.HeaderText = "Grade";
            this.colHistoryGrade.MinimumWidth = 8;
            this.colHistoryGrade.Name = "colHistoryGrade";
            this.colHistoryGrade.ReadOnly = true;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnTakeTest);
            this.pnlSidebar.Controls.Add(this.btnResults);
            this.pnlSidebar.Controls.Add(this.btnHistory);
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
            // btnTakeTest
            // 
            this.btnTakeTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnTakeTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakeTest.ForeColor = System.Drawing.Color.White;
            this.btnTakeTest.Location = new System.Drawing.Point(10, 118);
            this.btnTakeTest.Name = "btnTakeTest";
            this.btnTakeTest.Size = new System.Drawing.Size(180, 40);
            this.btnTakeTest.TabIndex = 2;
            this.btnTakeTest.Text = "Take Test";
            this.btnTakeTest.UseVisualStyleBackColor = false;
            this.btnTakeTest.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnResults
            // 
            this.btnResults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResults.ForeColor = System.Drawing.Color.White;
            this.btnResults.Location = new System.Drawing.Point(10, 166);
            this.btnResults.Name = "btnResults";
            this.btnResults.Size = new System.Drawing.Size(180, 40);
            this.btnResults.TabIndex = 3;
            this.btnResults.Text = "Results and Feedback";
            this.btnResults.UseVisualStyleBackColor = false;
            this.btnResults.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(10, 214);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(180, 40);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "Performance History";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Location = new System.Drawing.Point(10, 260);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(175, 37);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tbcStudent);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "StudentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EduMetric Pro - Student";
            this.tbcStudent.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).EndInit();
            this.tabTakeTest.ResumeLayout(false);
            this.tabResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReview)).EndInit();
            this.tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TabControl tbcStudent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.Label lblDashboardHeader;
        private System.Windows.Forms.TabPage tabTakeTest;
        private System.Windows.Forms.Label lblTakeTestHeader;
        private System.Windows.Forms.TabPage tabResults;
        private System.Windows.Forms.Label lblResultsHeader;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.Label lblHistoryHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnTakeTest;
        private System.Windows.Forms.Button btnResults;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblTaken;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblUpcoming;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpcomingStatus;
        private System.Windows.Forms.DataGridView dgvUpcoming;
        private System.Windows.Forms.Label lblTest;
        private System.Windows.Forms.ComboBox cmbTest;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.ProgressBar prgExam;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton radChoiceA;
        private System.Windows.Forms.RadioButton radChoiceB;
        private System.Windows.Forms.RadioButton radChoiceC;
        private System.Windows.Forms.RadioButton radChoiceD;
        private System.Windows.Forms.CheckBox chkFlag;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.Label lblTopics;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopicsTopic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopicsCorrect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopicsItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopicsPercentage;
        private System.Windows.Forms.DataGridView dgvTopics;
        private System.Windows.Forms.Label lblReview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewQuestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewYourAnswer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewCorrectAnswer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReviewRemarks;
        private System.Windows.Forms.DataGridView dgvReview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryTest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryGrade;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Button btnLogout;
    }
}
