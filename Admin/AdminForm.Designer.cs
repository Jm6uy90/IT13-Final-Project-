namespace Student_Assessment_System_with_Item_Analysis
{
    partial class AdminForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogut = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnAcademic = new System.Windows.Forms.Button();
            this.tabAcademic = new System.Windows.Forms.TabPage();
            this.lblAcademicHeader = new System.Windows.Forms.Label();
            this.lblRecordType = new System.Windows.Forms.Label();
            this.cmbRecordType = new System.Windows.Forms.ComboBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnSaveRecord = new System.Windows.Forms.Button();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.colRecordsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecordsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecordsDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecordsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.lblUsersHeader = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUsersId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsersUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsersFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsersEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsersRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsersStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.lblDashboardHeader = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.lblTotalTeachers = new System.Windows.Forms.Label();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.lblTotalSubjects = new System.Windows.Forms.Label();
            this.lblActivity = new System.Windows.Forms.Label();
            this.dgvActivity = new System.Windows.Forms.DataGridView();
            this.colActivityDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbcAdmin = new System.Windows.Forms.TabControl();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.pnlSidebar.SuspendLayout();
            this.tabAcademic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).BeginInit();
            this.tbcAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlSidebar.Controls.Add(this.btnLogut);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnAcademic);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 650);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnLogut
            // 
            this.btnLogut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnLogut.FlatAppearance.BorderSize = 0;
            this.btnLogut.Location = new System.Drawing.Point(10, 212);
            this.btnLogut.Name = "btnLogut";
            this.btnLogut.Size = new System.Drawing.Size(180, 39);
            this.btnLogut.TabIndex = 4;
            this.btnLogut.Text = "Log Out";
            this.btnLogut.UseVisualStyleBackColor = false;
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
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(10, 118);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(180, 40);
            this.btnUsers.TabIndex = 2;
            this.btnUsers.Text = "User Management";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // btnAcademic
            // 
            this.btnAcademic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnAcademic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcademic.ForeColor = System.Drawing.Color.White;
            this.btnAcademic.Location = new System.Drawing.Point(10, 166);
            this.btnAcademic.Name = "btnAcademic";
            this.btnAcademic.Size = new System.Drawing.Size(180, 40);
            this.btnAcademic.TabIndex = 3;
            this.btnAcademic.Text = "Academic Setup";
            this.btnAcademic.UseVisualStyleBackColor = false;
            this.btnAcademic.Click += new System.EventHandler(this.SidebarButton_Click);
            // 
            // tabAcademic
            // 
            this.tabAcademic.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabAcademic.Controls.Add(this.lblAcademicHeader);
            this.tabAcademic.Controls.Add(this.lblRecordType);
            this.tabAcademic.Controls.Add(this.cmbRecordType);
            this.tabAcademic.Controls.Add(this.lblCode);
            this.tabAcademic.Controls.Add(this.txtCode);
            this.tabAcademic.Controls.Add(this.txtName);
            this.tabAcademic.Controls.Add(this.lblName);
            this.tabAcademic.Controls.Add(this.btnSaveRecord);
            this.tabAcademic.Controls.Add(this.dgvRecords);
            this.tabAcademic.Location = new System.Drawing.Point(4, 34);
            this.tabAcademic.Name = "tabAcademic";
            this.tabAcademic.Size = new System.Drawing.Size(892, 612);
            this.tabAcademic.TabIndex = 2;
            this.tabAcademic.Text = "Academic Setup";
            // 
            // lblAcademicHeader
            // 
            this.lblAcademicHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAcademicHeader.Location = new System.Drawing.Point(20, 15);
            this.lblAcademicHeader.Name = "lblAcademicHeader";
            this.lblAcademicHeader.Size = new System.Drawing.Size(500, 32);
            this.lblAcademicHeader.TabIndex = 0;
            this.lblAcademicHeader.Text = "Academic Setup";
            // 
            // lblRecordType
            // 
            this.lblRecordType.Location = new System.Drawing.Point(20, 60);
            this.lblRecordType.Name = "lblRecordType";
            this.lblRecordType.Size = new System.Drawing.Size(200, 18);
            this.lblRecordType.TabIndex = 1;
            this.lblRecordType.Text = "Record type";
            // 
            // cmbRecordType
            // 
            this.cmbRecordType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecordType.Items.AddRange(new object[] {
            "Subject",
            "Section",
            "Academic term",
            "Teacher assignment"});
            this.cmbRecordType.Location = new System.Drawing.Point(20, 80);
            this.cmbRecordType.Name = "cmbRecordType";
            this.cmbRecordType.Size = new System.Drawing.Size(200, 33);
            this.cmbRecordType.TabIndex = 2;
            // 
            // lblCode
            // 
            this.lblCode.Location = new System.Drawing.Point(235, 60);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(150, 18);
            this.lblCode.TabIndex = 3;
            this.lblCode.Text = "Code";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(235, 80);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(150, 31);
            this.txtCode.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(400, 80);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 31);
            this.txtName.TabIndex = 6;
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(400, 60);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(300, 18);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "Name";
            // 
            // btnSaveRecord
            // 
            this.btnSaveRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnSaveRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRecord.ForeColor = System.Drawing.Color.White;
            this.btnSaveRecord.Location = new System.Drawing.Point(720, 78);
            this.btnSaveRecord.Name = "btnSaveRecord";
            this.btnSaveRecord.Size = new System.Drawing.Size(110, 28);
            this.btnSaveRecord.TabIndex = 7;
            this.btnSaveRecord.Text = "Save";
            this.btnSaveRecord.UseVisualStyleBackColor = false;
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecords.ColumnHeadersHeight = 34;
            this.dgvRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRecordsCode,
            this.colRecordsName,
            this.colRecordsDetails,
            this.colRecordsStatus});
            this.dgvRecords.Location = new System.Drawing.Point(20, 120);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.RowHeadersWidth = 62;
            this.dgvRecords.Size = new System.Drawing.Size(850, 475);
            this.dgvRecords.TabIndex = 8;
            // 
            // colRecordsCode
            // 
            this.colRecordsCode.HeaderText = "Code";
            this.colRecordsCode.MinimumWidth = 8;
            this.colRecordsCode.Name = "colRecordsCode";
            this.colRecordsCode.ReadOnly = true;
            // 
            // colRecordsName
            // 
            this.colRecordsName.HeaderText = "Name";
            this.colRecordsName.MinimumWidth = 8;
            this.colRecordsName.Name = "colRecordsName";
            this.colRecordsName.ReadOnly = true;
            // 
            // colRecordsDetails
            // 
            this.colRecordsDetails.HeaderText = "Details";
            this.colRecordsDetails.MinimumWidth = 8;
            this.colRecordsDetails.Name = "colRecordsDetails";
            this.colRecordsDetails.ReadOnly = true;
            // 
            // colRecordsStatus
            // 
            this.colRecordsStatus.HeaderText = "Status";
            this.colRecordsStatus.MinimumWidth = 8;
            this.colRecordsStatus.Name = "colRecordsStatus";
            this.colRecordsStatus.ReadOnly = true;
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabUsers.Controls.Add(this.textBox1);
            this.tabUsers.Controls.Add(this.label1);
            this.tabUsers.Controls.Add(this.lblUsersHeader);
            this.tabUsers.Controls.Add(this.lblFullName);
            this.tabUsers.Controls.Add(this.txtFullName);
            this.tabUsers.Controls.Add(this.txtEmail);
            this.tabUsers.Controls.Add(this.txtPassword);
            this.tabUsers.Controls.Add(this.lblEmail);
            this.tabUsers.Controls.Add(this.lblPassword);
            this.tabUsers.Controls.Add(this.lblRole);
            this.tabUsers.Controls.Add(this.cmbRole);
            this.tabUsers.Controls.Add(this.btnAddUser);
            this.tabUsers.Controls.Add(this.btnUpdateUser);
            this.tabUsers.Controls.Add(this.btnDeactivate);
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Location = new System.Drawing.Point(4, 34);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(892, 612);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "User Management";
            // 
            // lblUsersHeader
            // 
            this.lblUsersHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblUsersHeader.Location = new System.Drawing.Point(20, 15);
            this.lblUsersHeader.Name = "lblUsersHeader";
            this.lblUsersHeader.Size = new System.Drawing.Size(500, 32);
            this.lblUsersHeader.TabIndex = 0;
            this.lblUsersHeader.Text = "User Management";
            // 
            // lblFullName
            // 
            this.lblFullName.Location = new System.Drawing.Point(20, 60);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(270, 18);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full name";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(20, 80);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(270, 31);
            this.txtFullName.TabIndex = 2;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(305, 80);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(270, 31);
            this.txtEmail.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(590, 80);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(280, 31);
            this.txtPassword.TabIndex = 6;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(305, 60);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(270, 18);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(590, 60);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(280, 18);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Temporary password";
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(20, 110);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(200, 18);
            this.lblRole.TabIndex = 7;
            this.lblRole.Text = "Role";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] {
            "Student",
            "Teacher",
            "Admin"});
            this.cmbRole.Location = new System.Drawing.Point(20, 130);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(200, 33);
            this.cmbRole.TabIndex = 8;
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(528, 135);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(110, 28);
            this.btnAddUser.TabIndex = 9;
            this.btnAddUser.Text = "Add";
            this.btnAddUser.UseVisualStyleBackColor = false;
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnUpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateUser.ForeColor = System.Drawing.Color.White;
            this.btnUpdateUser.Location = new System.Drawing.Point(644, 135);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(110, 28);
            this.btnUpdateUser.TabIndex = 10;
            this.btnUpdateUser.Text = "Update";
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeactivate.ForeColor = System.Drawing.Color.White;
            this.btnDeactivate.Location = new System.Drawing.Point(760, 132);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(110, 28);
            this.btnDeactivate.TabIndex = 11;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeight = 34;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUsersId,
            this.colUsersUsername,
            this.colUsersFullName,
            this.colUsersEmail,
            this.colUsersRole,
            this.colUsersStatus});
            this.dgvUsers.Location = new System.Drawing.Point(20, 175);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowHeadersWidth = 62;
            this.dgvUsers.Size = new System.Drawing.Size(850, 420);
            this.dgvUsers.TabIndex = 12;
            // 
            // colUsersId
            // 
            this.colUsersId.HeaderText = "ID";
            this.colUsersId.MinimumWidth = 8;
            this.colUsersId.Name = "colUsersId";
            this.colUsersId.ReadOnly = true;
            // 
            // colUsersUsername
            // 
            this.colUsersUsername.HeaderText = "Username";
            this.colUsersUsername.MinimumWidth = 8;
            this.colUsersUsername.Name = "colUsersUsername";
            this.colUsersUsername.ReadOnly = true;
            // 
            // colUsersFullName
            // 
            this.colUsersFullName.HeaderText = "Full Name";
            this.colUsersFullName.MinimumWidth = 8;
            this.colUsersFullName.Name = "colUsersFullName";
            this.colUsersFullName.ReadOnly = true;
            // 
            // colUsersEmail
            // 
            this.colUsersEmail.HeaderText = "Email";
            this.colUsersEmail.MinimumWidth = 8;
            this.colUsersEmail.Name = "colUsersEmail";
            this.colUsersEmail.ReadOnly = true;
            // 
            // colUsersRole
            // 
            this.colUsersRole.HeaderText = "Role";
            this.colUsersRole.MinimumWidth = 8;
            this.colUsersRole.Name = "colUsersRole";
            this.colUsersRole.ReadOnly = true;
            // 
            // colUsersStatus
            // 
            this.colUsersStatus.HeaderText = "Status";
            this.colUsersStatus.MinimumWidth = 8;
            this.colUsersStatus.Name = "colUsersStatus";
            this.colUsersStatus.ReadOnly = true;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabDashboard.Controls.Add(this.lblDashboardHeader);
            this.tabDashboard.Controls.Add(this.lblTotalUsers);
            this.tabDashboard.Controls.Add(this.lblTotalTeachers);
            this.tabDashboard.Controls.Add(this.lblTotalStudents);
            this.tabDashboard.Controls.Add(this.lblTotalSubjects);
            this.tabDashboard.Controls.Add(this.lblActivity);
            this.tabDashboard.Controls.Add(this.dgvActivity);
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
            this.lblDashboardHeader.Size = new System.Drawing.Size(500, 50);
            this.lblDashboardHeader.TabIndex = 0;
            this.lblDashboardHeader.Text = "Dashboard";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.BackColor = System.Drawing.Color.White;
            this.lblTotalUsers.Location = new System.Drawing.Point(20, 65);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(200, 60);
            this.lblTotalUsers.TabIndex = 1;
            this.lblTotalUsers.Text = "Users: 0";
            this.lblTotalUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalTeachers
            // 
            this.lblTotalTeachers.BackColor = System.Drawing.Color.White;
            this.lblTotalTeachers.Location = new System.Drawing.Point(235, 65);
            this.lblTotalTeachers.Name = "lblTotalTeachers";
            this.lblTotalTeachers.Size = new System.Drawing.Size(200, 60);
            this.lblTotalTeachers.TabIndex = 2;
            this.lblTotalTeachers.Text = "Teachers: 0";
            this.lblTotalTeachers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalStudents
            // 
            this.lblTotalStudents.BackColor = System.Drawing.Color.White;
            this.lblTotalStudents.Location = new System.Drawing.Point(450, 65);
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.Size = new System.Drawing.Size(200, 60);
            this.lblTotalStudents.TabIndex = 3;
            this.lblTotalStudents.Text = "Students: 0";
            this.lblTotalStudents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalSubjects
            // 
            this.lblTotalSubjects.BackColor = System.Drawing.Color.White;
            this.lblTotalSubjects.Location = new System.Drawing.Point(665, 65);
            this.lblTotalSubjects.Name = "lblTotalSubjects";
            this.lblTotalSubjects.Size = new System.Drawing.Size(200, 60);
            this.lblTotalSubjects.TabIndex = 4;
            this.lblTotalSubjects.Text = "Subjects: 0";
            this.lblTotalSubjects.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblActivity
            // 
            this.lblActivity.Location = new System.Drawing.Point(20, 145);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(300, 18);
            this.lblActivity.TabIndex = 5;
            this.lblActivity.Text = "Recent activity";
            // 
            // dgvActivity
            // 
            this.dgvActivity.AllowUserToAddRows = false;
            this.dgvActivity.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvActivity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvActivity.ColumnHeadersHeight = 34;
            this.dgvActivity.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colActivityDate,
            this.colActivityUser,
            this.colActivityAction});
            this.dgvActivity.Location = new System.Drawing.Point(20, 168);
            this.dgvActivity.Name = "dgvActivity";
            this.dgvActivity.ReadOnly = true;
            this.dgvActivity.RowHeadersVisible = false;
            this.dgvActivity.RowHeadersWidth = 62;
            this.dgvActivity.Size = new System.Drawing.Size(850, 430);
            this.dgvActivity.TabIndex = 6;
            // 
            // colActivityDate
            // 
            this.colActivityDate.HeaderText = "Date";
            this.colActivityDate.MinimumWidth = 8;
            this.colActivityDate.Name = "colActivityDate";
            this.colActivityDate.ReadOnly = true;
            // 
            // colActivityUser
            // 
            this.colActivityUser.HeaderText = "User";
            this.colActivityUser.MinimumWidth = 8;
            this.colActivityUser.Name = "colActivityUser";
            this.colActivityUser.ReadOnly = true;
            // 
            // colActivityAction
            // 
            this.colActivityAction.HeaderText = "Action";
            this.colActivityAction.MinimumWidth = 8;
            this.colActivityAction.Name = "colActivityAction";
            this.colActivityAction.ReadOnly = true;
            // 
            // tbcAdmin
            // 
            this.tbcAdmin.Controls.Add(this.tabDashboard);
            this.tbcAdmin.Controls.Add(this.tabUsers);
            this.tbcAdmin.Controls.Add(this.tabAcademic);
            this.tbcAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcAdmin.Location = new System.Drawing.Point(200, 0);
            this.tbcAdmin.Name = "tbcAdmin";
            this.tbcAdmin.SelectedIndex = 0;
            this.tbcAdmin.Size = new System.Drawing.Size(900, 650);
            this.tbcAdmin.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(231, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 25);
            this.label1.TabIndex = 13;
            this.label1.Text = "Username:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(332, 134);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(188, 31);
            this.textBox1.TabIndex = 14;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tbcAdmin);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EduMetric Pro - Admin";
            this.pnlSidebar.ResumeLayout(false);
            this.tabAcademic.ResumeLayout(false);
            this.tabAcademic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).EndInit();
            this.tbcAdmin.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnAcademic;
        private System.Windows.Forms.TabPage tabAcademic;
        private System.Windows.Forms.Label lblAcademicHeader;
        private System.Windows.Forms.Label lblRecordType;
        private System.Windows.Forms.ComboBox cmbRecordType;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnSaveRecord;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecordsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecordsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecordsDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecordsStatus;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.Label lblUsersHeader;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsersStatus;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.Label lblDashboardHeader;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalTeachers;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.Label lblTotalSubjects;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityAction;
        private System.Windows.Forms.TabControl tbcAdmin;
        private System.Windows.Forms.Button btnLogut;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
    }
}
