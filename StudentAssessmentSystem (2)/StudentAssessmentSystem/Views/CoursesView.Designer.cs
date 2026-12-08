namespace StudentAssessmentSystem
{
    partial class CoursesView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabSubjects = new System.Windows.Forms.TabPage();
            this.gridSubjects = new System.Windows.Forms.DataGridView();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txt1 = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txt3 = new System.Windows.Forms.TextBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txt4 = new System.Windows.Forms.TextBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.tabSections = new System.Windows.Forms.TabPage();
            this.gridSections = new System.Windows.Forms.DataGridView();
            this.lbl5 = new System.Windows.Forms.Label();
            this.txt5 = new System.Windows.Forms.TextBox();
            this.lbl6 = new System.Windows.Forms.Label();
            this.txt6 = new System.Windows.Forms.TextBox();
            this.lbl7 = new System.Windows.Forms.Label();
            this.txt7 = new System.Windows.Forms.TextBox();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.tabStudents = new System.Windows.Forms.TabPage();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.lbl8 = new System.Windows.Forms.Label();
            this.txt8 = new System.Windows.Forms.TextBox();
            this.lbl9 = new System.Windows.Forms.Label();
            this.txt9 = new System.Windows.Forms.TextBox();
            this.lbl10 = new System.Windows.Forms.Label();
            this.txt10 = new System.Windows.Forms.TextBox();
            this.lbl11 = new System.Windows.Forms.Label();
            this.txt11 = new System.Windows.Forms.TextBox();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.tabTerms = new System.Windows.Forms.TabPage();
            this.gridTerms = new System.Windows.Forms.DataGridView();
            this.lbl12 = new System.Windows.Forms.Label();
            this.txt12 = new System.Windows.Forms.TextBox();
            this.lbl13 = new System.Windows.Forms.Label();
            this.txt13 = new System.Windows.Forms.TextBox();
            this.lbl14 = new System.Windows.Forms.Label();
            this.txt14 = new System.Windows.Forms.TextBox();
            this.lbl15 = new System.Windows.Forms.Label();
            this.txt15 = new System.Windows.Forms.TextBox();
            this.btn10 = new System.Windows.Forms.Button();
            this.btn11 = new System.Windows.Forms.Button();
            this.btn12 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Subjects, Sections & Students";
            this.lblTitle.Name = "lblTitle";
            //
            // tabMain
            //
            this.tabMain.Location = new System.Drawing.Point(20, 60);
            this.tabMain.Size = new System.Drawing.Size(920, 540);
            this.tabMain.Name = "tabMain";
            //
            // tabSubjects
            //
            this.tabSubjects.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.tabSubjects.Text = "Subjects";
            this.tabSubjects.UseVisualStyleBackColor = true;
            this.tabSubjects.Name = "tabSubjects";
            //
            // gridSubjects
            //
            this.gridSubjects_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSubjects_c0.HeaderText = "Code";
            this.gridSubjects_c0.Name = "gridSubjects_c0";
            this.gridSubjects_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSubjects_c1.HeaderText = "Subject Name";
            this.gridSubjects_c1.Name = "gridSubjects_c1";
            this.gridSubjects_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSubjects_c2.HeaderText = "Units";
            this.gridSubjects_c2.Name = "gridSubjects_c2";
            this.gridSubjects_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSubjects_c3.HeaderText = "Teacher";
            this.gridSubjects_c3.Name = "gridSubjects_c3";
            this.gridSubjects.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridSubjects_c0, this.gridSubjects_c1, this.gridSubjects_c2, this.gridSubjects_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridSubjects = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridSubjects.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridSubjects.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridSubjects.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridSubjects.ColumnHeadersDefaultCellStyle = hs_gridSubjects;
            this.gridSubjects.AllowUserToAddRows = false;
            this.gridSubjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSubjects.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridSubjects.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridSubjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSubjects.EnableHeadersVisualStyles = false;
            this.gridSubjects.Location = new System.Drawing.Point(10, 10);
            this.gridSubjects.ReadOnly = true;
            this.gridSubjects.RowHeadersVisible = false;
            this.gridSubjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSubjects.Size = new System.Drawing.Size(560, 440);
            this.gridSubjects.Name = "gridSubjects";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(590, 10);
            this.lbl1.Text = "Code";
            this.lbl1.Name = "lbl1";
            //
            // txt1
            //
            this.txt1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt1.Location = new System.Drawing.Point(590, 32);
            this.txt1.Size = new System.Drawing.Size(300, 25);
            this.txt1.Name = "txt1";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(590, 72);
            this.lbl2.Text = "Subject Name";
            this.lbl2.Name = "lbl2";
            //
            // txt2
            //
            this.txt2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt2.Location = new System.Drawing.Point(590, 94);
            this.txt2.Size = new System.Drawing.Size(300, 25);
            this.txt2.Name = "txt2";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(590, 134);
            this.lbl3.Text = "Units";
            this.lbl3.Name = "lbl3";
            //
            // txt3
            //
            this.txt3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt3.Location = new System.Drawing.Point(590, 156);
            this.txt3.Size = new System.Drawing.Size(300, 25);
            this.txt3.Name = "txt3";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(590, 196);
            this.lbl4.Text = "Teacher";
            this.lbl4.Name = "lbl4";
            //
            // txt4
            //
            this.txt4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt4.Location = new System.Drawing.Point(590, 218);
            this.txt4.Size = new System.Drawing.Size(300, 25);
            this.txt4.Name = "txt4";
            //
            // btn1
            //
            this.btn1.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn1.Location = new System.Drawing.Point(590, 268);
            this.btn1.Size = new System.Drawing.Size(95, 34);
            this.btn1.Text = "Add";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.FlatAppearance.BorderSize = 0;
            this.btn1.Click += new System.EventHandler(this.btnAdd_Click);
            this.btn1.Name = "btn1";
            //
            // btn2
            //
            this.btn2.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn2.Location = new System.Drawing.Point(695, 268);
            this.btn2.Size = new System.Drawing.Size(95, 34);
            this.btn2.Text = "Update";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.FlatAppearance.BorderSize = 0;
            this.btn2.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btn2.Name = "btn2";
            //
            // btn3
            //
            this.btn3.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn3.Location = new System.Drawing.Point(800, 268);
            this.btn3.Size = new System.Drawing.Size(95, 34);
            this.btn3.Text = "Delete";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.FlatAppearance.BorderSize = 0;
            this.btn3.Click += new System.EventHandler(this.btnDelete_Click);
            this.btn3.Name = "btn3";
            //
            // tabSections
            //
            this.tabSections.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.tabSections.Text = "Sections";
            this.tabSections.UseVisualStyleBackColor = true;
            this.tabSections.Name = "tabSections";
            //
            // gridSections
            //
            this.gridSections_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSections_c0.HeaderText = "Section";
            this.gridSections_c0.Name = "gridSections_c0";
            this.gridSections_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSections_c1.HeaderText = "Subject";
            this.gridSections_c1.Name = "gridSections_c1";
            this.gridSections_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSections_c2.HeaderText = "Teacher";
            this.gridSections_c2.Name = "gridSections_c2";
            this.gridSections_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridSections_c3.HeaderText = "Students";
            this.gridSections_c3.Name = "gridSections_c3";
            this.gridSections.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridSections_c0, this.gridSections_c1, this.gridSections_c2, this.gridSections_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridSections = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridSections.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridSections.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridSections.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridSections.ColumnHeadersDefaultCellStyle = hs_gridSections;
            this.gridSections.AllowUserToAddRows = false;
            this.gridSections.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridSections.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridSections.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridSections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSections.EnableHeadersVisualStyles = false;
            this.gridSections.Location = new System.Drawing.Point(10, 10);
            this.gridSections.ReadOnly = true;
            this.gridSections.RowHeadersVisible = false;
            this.gridSections.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSections.Size = new System.Drawing.Size(560, 440);
            this.gridSections.Name = "gridSections";
            //
            // lbl5
            //
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl5.Location = new System.Drawing.Point(590, 10);
            this.lbl5.Text = "Section Name";
            this.lbl5.Name = "lbl5";
            //
            // txt5
            //
            this.txt5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt5.Location = new System.Drawing.Point(590, 32);
            this.txt5.Size = new System.Drawing.Size(300, 25);
            this.txt5.Name = "txt5";
            //
            // lbl6
            //
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl6.Location = new System.Drawing.Point(590, 72);
            this.lbl6.Text = "Subject";
            this.lbl6.Name = "lbl6";
            //
            // txt6
            //
            this.txt6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt6.Location = new System.Drawing.Point(590, 94);
            this.txt6.Size = new System.Drawing.Size(300, 25);
            this.txt6.Name = "txt6";
            //
            // lbl7
            //
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl7.Location = new System.Drawing.Point(590, 134);
            this.lbl7.Text = "Teacher";
            this.lbl7.Name = "lbl7";
            //
            // txt7
            //
            this.txt7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt7.Location = new System.Drawing.Point(590, 156);
            this.txt7.Size = new System.Drawing.Size(300, 25);
            this.txt7.Name = "txt7";
            //
            // btn4
            //
            this.btn4.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btn4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn4.Location = new System.Drawing.Point(590, 206);
            this.btn4.Size = new System.Drawing.Size(95, 34);
            this.btn4.Text = "Add";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.FlatAppearance.BorderSize = 0;
            this.btn4.Click += new System.EventHandler(this.btnAdd_Click);
            this.btn4.Name = "btn4";
            //
            // btn5
            //
            this.btn5.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn5.Location = new System.Drawing.Point(695, 206);
            this.btn5.Size = new System.Drawing.Size(95, 34);
            this.btn5.Text = "Update";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.FlatAppearance.BorderSize = 0;
            this.btn5.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btn5.Name = "btn5";
            //
            // btn6
            //
            this.btn6.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btn6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn6.Location = new System.Drawing.Point(800, 206);
            this.btn6.Size = new System.Drawing.Size(95, 34);
            this.btn6.Text = "Delete";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.FlatAppearance.BorderSize = 0;
            this.btn6.Click += new System.EventHandler(this.btnDelete_Click);
            this.btn6.Name = "btn6";
            //
            // tabStudents
            //
            this.tabStudents.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.tabStudents.Text = "Students";
            this.tabStudents.UseVisualStyleBackColor = true;
            this.tabStudents.Name = "tabStudents";
            //
            // gridStudents
            //
            this.gridStudents_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStudents_c0.HeaderText = "Student ID";
            this.gridStudents_c0.Name = "gridStudents_c0";
            this.gridStudents_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStudents_c1.HeaderText = "Name";
            this.gridStudents_c1.Name = "gridStudents_c1";
            this.gridStudents_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStudents_c2.HeaderText = "Section";
            this.gridStudents_c2.Name = "gridStudents_c2";
            this.gridStudents_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridStudents_c3.HeaderText = "Email";
            this.gridStudents_c3.Name = "gridStudents_c3";
            this.gridStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridStudents_c0, this.gridStudents_c1, this.gridStudents_c2, this.gridStudents_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridStudents = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridStudents.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridStudents.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridStudents.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridStudents.ColumnHeadersDefaultCellStyle = hs_gridStudents;
            this.gridStudents.AllowUserToAddRows = false;
            this.gridStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridStudents.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridStudents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.EnableHeadersVisualStyles = false;
            this.gridStudents.Location = new System.Drawing.Point(10, 10);
            this.gridStudents.ReadOnly = true;
            this.gridStudents.RowHeadersVisible = false;
            this.gridStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridStudents.Size = new System.Drawing.Size(560, 440);
            this.gridStudents.Name = "gridStudents";
            //
            // lbl8
            //
            this.lbl8.AutoSize = true;
            this.lbl8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl8.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl8.Location = new System.Drawing.Point(590, 10);
            this.lbl8.Text = "Student ID";
            this.lbl8.Name = "lbl8";
            //
            // txt8
            //
            this.txt8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt8.Location = new System.Drawing.Point(590, 32);
            this.txt8.Size = new System.Drawing.Size(300, 25);
            this.txt8.Name = "txt8";
            //
            // lbl9
            //
            this.lbl9.AutoSize = true;
            this.lbl9.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl9.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl9.Location = new System.Drawing.Point(590, 72);
            this.lbl9.Text = "Full Name";
            this.lbl9.Name = "lbl9";
            //
            // txt9
            //
            this.txt9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt9.Location = new System.Drawing.Point(590, 94);
            this.txt9.Size = new System.Drawing.Size(300, 25);
            this.txt9.Name = "txt9";
            //
            // lbl10
            //
            this.lbl10.AutoSize = true;
            this.lbl10.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl10.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl10.Location = new System.Drawing.Point(590, 134);
            this.lbl10.Text = "Section";
            this.lbl10.Name = "lbl10";
            //
            // txt10
            //
            this.txt10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt10.Location = new System.Drawing.Point(590, 156);
            this.txt10.Size = new System.Drawing.Size(300, 25);
            this.txt10.Name = "txt10";
            //
            // lbl11
            //
            this.lbl11.AutoSize = true;
            this.lbl11.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl11.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl11.Location = new System.Drawing.Point(590, 196);
            this.lbl11.Text = "Email";
            this.lbl11.Name = "lbl11";
            //
            // txt11
            //
            this.txt11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt11.Location = new System.Drawing.Point(590, 218);
            this.txt11.Size = new System.Drawing.Size(300, 25);
            this.txt11.Name = "txt11";
            //
            // btn7
            //
            this.btn7.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btn7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn7.Location = new System.Drawing.Point(590, 268);
            this.btn7.Size = new System.Drawing.Size(95, 34);
            this.btn7.Text = "Add";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.FlatAppearance.BorderSize = 0;
            this.btn7.Click += new System.EventHandler(this.btnAdd_Click);
            this.btn7.Name = "btn7";
            //
            // btn8
            //
            this.btn8.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn8.Location = new System.Drawing.Point(695, 268);
            this.btn8.Size = new System.Drawing.Size(95, 34);
            this.btn8.Text = "Update";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.FlatAppearance.BorderSize = 0;
            this.btn8.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btn8.Name = "btn8";
            //
            // btn9
            //
            this.btn9.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btn9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn9.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn9.Location = new System.Drawing.Point(800, 268);
            this.btn9.Size = new System.Drawing.Size(95, 34);
            this.btn9.Text = "Delete";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.FlatAppearance.BorderSize = 0;
            this.btn9.Click += new System.EventHandler(this.btnDelete_Click);
            this.btn9.Name = "btn9";
            //
            // tabTerms
            //
            this.tabTerms.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.tabTerms.Text = "Academic Terms";
            this.tabTerms.UseVisualStyleBackColor = true;
            this.tabTerms.Name = "tabTerms";
            //
            // gridTerms
            //
            this.gridTerms_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTerms_c0.HeaderText = "Term";
            this.gridTerms_c0.Name = "gridTerms_c0";
            this.gridTerms_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTerms_c1.HeaderText = "School Year";
            this.gridTerms_c1.Name = "gridTerms_c1";
            this.gridTerms_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTerms_c2.HeaderText = "Start";
            this.gridTerms_c2.Name = "gridTerms_c2";
            this.gridTerms_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTerms_c3.HeaderText = "End";
            this.gridTerms_c3.Name = "gridTerms_c3";
            this.gridTerms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridTerms_c0, this.gridTerms_c1, this.gridTerms_c2, this.gridTerms_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridTerms = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridTerms.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridTerms.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridTerms.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridTerms.ColumnHeadersDefaultCellStyle = hs_gridTerms;
            this.gridTerms.AllowUserToAddRows = false;
            this.gridTerms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTerms.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridTerms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTerms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTerms.EnableHeadersVisualStyles = false;
            this.gridTerms.Location = new System.Drawing.Point(10, 10);
            this.gridTerms.ReadOnly = true;
            this.gridTerms.RowHeadersVisible = false;
            this.gridTerms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTerms.Size = new System.Drawing.Size(560, 440);
            this.gridTerms.Name = "gridTerms";
            //
            // lbl12
            //
            this.lbl12.AutoSize = true;
            this.lbl12.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl12.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl12.Location = new System.Drawing.Point(590, 10);
            this.lbl12.Text = "Term";
            this.lbl12.Name = "lbl12";
            //
            // txt12
            //
            this.txt12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt12.Location = new System.Drawing.Point(590, 32);
            this.txt12.Size = new System.Drawing.Size(300, 25);
            this.txt12.Name = "txt12";
            //
            // lbl13
            //
            this.lbl13.AutoSize = true;
            this.lbl13.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl13.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl13.Location = new System.Drawing.Point(590, 72);
            this.lbl13.Text = "School Year";
            this.lbl13.Name = "lbl13";
            //
            // txt13
            //
            this.txt13.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt13.Location = new System.Drawing.Point(590, 94);
            this.txt13.Size = new System.Drawing.Size(300, 25);
            this.txt13.Name = "txt13";
            //
            // lbl14
            //
            this.lbl14.AutoSize = true;
            this.lbl14.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl14.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl14.Location = new System.Drawing.Point(590, 134);
            this.lbl14.Text = "Start Date";
            this.lbl14.Name = "lbl14";
            //
            // txt14
            //
            this.txt14.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt14.Location = new System.Drawing.Point(590, 156);
            this.txt14.Size = new System.Drawing.Size(300, 25);
            this.txt14.Name = "txt14";
            //
            // lbl15
            //
            this.lbl15.AutoSize = true;
            this.lbl15.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl15.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl15.Location = new System.Drawing.Point(590, 196);
            this.lbl15.Text = "End Date";
            this.lbl15.Name = "lbl15";
            //
            // txt15
            //
            this.txt15.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt15.Location = new System.Drawing.Point(590, 218);
            this.txt15.Size = new System.Drawing.Size(300, 25);
            this.txt15.Name = "txt15";
            //
            // btn10
            //
            this.btn10.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btn10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn10.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn10.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn10.Location = new System.Drawing.Point(590, 268);
            this.btn10.Size = new System.Drawing.Size(95, 34);
            this.btn10.Text = "Add";
            this.btn10.UseVisualStyleBackColor = false;
            this.btn10.FlatAppearance.BorderSize = 0;
            this.btn10.Click += new System.EventHandler(this.btnAdd_Click);
            this.btn10.Name = "btn10";
            //
            // btn11
            //
            this.btn11.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn11.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn11.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn11.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn11.Location = new System.Drawing.Point(695, 268);
            this.btn11.Size = new System.Drawing.Size(95, 34);
            this.btn11.Text = "Update";
            this.btn11.UseVisualStyleBackColor = false;
            this.btn11.FlatAppearance.BorderSize = 0;
            this.btn11.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btn11.Name = "btn11";
            //
            // btn12
            //
            this.btn12.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btn12.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn12.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn12.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btn12.Location = new System.Drawing.Point(800, 268);
            this.btn12.Size = new System.Drawing.Size(95, 34);
            this.btn12.Text = "Delete";
            this.btn12.UseVisualStyleBackColor = false;
            this.btn12.FlatAppearance.BorderSize = 0;
            this.btn12.Click += new System.EventHandler(this.btnDelete_Click);
            this.btn12.Name = "btn12";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabMain);
            this.tabMain.Controls.Add(this.tabSubjects);
            this.tabSubjects.Controls.Add(this.gridSubjects);
            this.tabSubjects.Controls.Add(this.lbl1);
            this.tabSubjects.Controls.Add(this.txt1);
            this.tabSubjects.Controls.Add(this.lbl2);
            this.tabSubjects.Controls.Add(this.txt2);
            this.tabSubjects.Controls.Add(this.lbl3);
            this.tabSubjects.Controls.Add(this.txt3);
            this.tabSubjects.Controls.Add(this.lbl4);
            this.tabSubjects.Controls.Add(this.txt4);
            this.tabSubjects.Controls.Add(this.btn1);
            this.tabSubjects.Controls.Add(this.btn2);
            this.tabSubjects.Controls.Add(this.btn3);
            this.tabMain.Controls.Add(this.tabSections);
            this.tabSections.Controls.Add(this.gridSections);
            this.tabSections.Controls.Add(this.lbl5);
            this.tabSections.Controls.Add(this.txt5);
            this.tabSections.Controls.Add(this.lbl6);
            this.tabSections.Controls.Add(this.txt6);
            this.tabSections.Controls.Add(this.lbl7);
            this.tabSections.Controls.Add(this.txt7);
            this.tabSections.Controls.Add(this.btn4);
            this.tabSections.Controls.Add(this.btn5);
            this.tabSections.Controls.Add(this.btn6);
            this.tabMain.Controls.Add(this.tabStudents);
            this.tabStudents.Controls.Add(this.gridStudents);
            this.tabStudents.Controls.Add(this.lbl8);
            this.tabStudents.Controls.Add(this.txt8);
            this.tabStudents.Controls.Add(this.lbl9);
            this.tabStudents.Controls.Add(this.txt9);
            this.tabStudents.Controls.Add(this.lbl10);
            this.tabStudents.Controls.Add(this.txt10);
            this.tabStudents.Controls.Add(this.lbl11);
            this.tabStudents.Controls.Add(this.txt11);
            this.tabStudents.Controls.Add(this.btn7);
            this.tabStudents.Controls.Add(this.btn8);
            this.tabStudents.Controls.Add(this.btn9);
            this.tabMain.Controls.Add(this.tabTerms);
            this.tabTerms.Controls.Add(this.gridTerms);
            this.tabTerms.Controls.Add(this.lbl12);
            this.tabTerms.Controls.Add(this.txt12);
            this.tabTerms.Controls.Add(this.lbl13);
            this.tabTerms.Controls.Add(this.txt13);
            this.tabTerms.Controls.Add(this.lbl14);
            this.tabTerms.Controls.Add(this.txt14);
            this.tabTerms.Controls.Add(this.lbl15);
            this.tabTerms.Controls.Add(this.txt15);
            this.tabTerms.Controls.Add(this.btn10);
            this.tabTerms.Controls.Add(this.btn11);
            this.tabTerms.Controls.Add(this.btn12);
            //
            // CoursesView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "CoursesView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSubjects;
        private System.Windows.Forms.DataGridView gridSubjects;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSubjects_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSubjects_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSubjects_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSubjects_c3;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.TextBox txt3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.TextBox txt4;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.TabPage tabSections;
        private System.Windows.Forms.DataGridView gridSections;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSections_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSections_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSections_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridSections_c3;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.TextBox txt5;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.TextBox txt6;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.TextBox txt7;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.TabPage tabStudents;
        private System.Windows.Forms.DataGridView gridStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStudents_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStudents_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStudents_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridStudents_c3;
        private System.Windows.Forms.Label lbl8;
        private System.Windows.Forms.TextBox txt8;
        private System.Windows.Forms.Label lbl9;
        private System.Windows.Forms.TextBox txt9;
        private System.Windows.Forms.Label lbl10;
        private System.Windows.Forms.TextBox txt10;
        private System.Windows.Forms.Label lbl11;
        private System.Windows.Forms.TextBox txt11;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.TabPage tabTerms;
        private System.Windows.Forms.DataGridView gridTerms;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTerms_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTerms_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTerms_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTerms_c3;
        private System.Windows.Forms.Label lbl12;
        private System.Windows.Forms.TextBox txt12;
        private System.Windows.Forms.Label lbl13;
        private System.Windows.Forms.TextBox txt13;
        private System.Windows.Forms.Label lbl14;
        private System.Windows.Forms.TextBox txt14;
        private System.Windows.Forms.Label lbl15;
        private System.Windows.Forms.TextBox txt15;
        private System.Windows.Forms.Button btn10;
        private System.Windows.Forms.Button btn11;
        private System.Windows.Forms.Button btn12;
    }
}
