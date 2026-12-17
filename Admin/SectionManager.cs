using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis.Admin
{
    public sealed class SectionManager : Form
    {
        private readonly ComboBox cmbSubject = new ComboBox();
        private readonly TextBox txtSectionName = new TextBox();
        private readonly TextBox txtAcademicTerm = new TextBox();
        private readonly Button btnSaveSection = new Button { Text = "Create section" };
        private readonly DataGridView dgvSections = new DataGridView();
        private readonly Label lblSectionStatus = new Label();
        private readonly TextBox txtStudentId = new TextBox();
        private readonly ComboBox cmbEnrollmentSection = new ComboBox();
        private readonly Button btnEnroll = new Button { Text = "Enroll student" };
        private readonly Button btnToggleEnrollment = new Button { Text = "Deactivate enrollment" };
        private readonly DataGridView dgvEnrollments = new DataGridView();
        private TabControl tabControl1;
        private TabPage Course;
        private TabPage tabPage2;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private Button button1;
        private TextBox textBox2;
        private Label label3;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Label label4;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn Column6;
        private TextBox textBox4;
        private TextBox textBox3;
        private Button button3;
        private Button button2;
        private Label label7;
        private Label label6;
        private Label label5;
        private readonly Label lblEnrollmentStatus = new Label();

        public SectionManager()
        {
            Text = "Course Sections and Student Enrollment";
            StartPosition = FormStartPosition.CenterParent;
            FormLayout.Window(this, 1000, 650, 850, 500);

            var tabs = new TabControl { Dock = DockStyle.Fill };
            var sectionsTab = new TabPage("Course Sections");
            var enrollmentTab = new TabPage("Student Enrollment");
            tabs.TabPages.Add(sectionsTab);
            tabs.TabPages.Add(enrollmentTab);
            Controls.Add(tabs);

            BuildSectionsTab(sectionsTab);
            BuildEnrollmentTab(enrollmentTab);
            UiTheme.Apply(this);

            btnSaveSection.Click += (s, e) => SaveSection();
            btnEnroll.Click += (s, e) => EnrollStudent();
            btnToggleEnrollment.Click += (s, e) => ToggleEnrollment();
            dgvEnrollments.SelectionChanged += (s, e) => UpdateToggleText();
            Load += (s, e) => RefreshAll();
        }

        private void BuildSectionsTab(TabPage page)
        {
            var input = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 94,
                Padding = new Padding(16, 12, 16, 8),
                ColumnCount = 4,
                RowCount = 2
            };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            input.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            input.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            PlaceCell(input, new Label { Text = "Course / subject", Dock = DockStyle.Fill }, 0, 0);
            PlaceCell(input, new Label { Text = "Section name", Dock = DockStyle.Fill }, 1, 0);
            PlaceCell(input, new Label { Text = "Academic term", Dock = DockStyle.Fill }, 2, 0);
            PlaceCell(input, cmbSubject, 0, 1);
            PlaceCell(input, txtSectionName, 1, 1);
            PlaceCell(input, txtAcademicTerm, 2, 1);
            PlaceCell(input, btnSaveSection, 3, 1);

            ConfigureGrid(dgvSections);
            dgvSections.Columns.Add("code", "Course code");
            dgvSections.Columns.Add("subject", "Course");
            dgvSections.Columns.Add("section", "Section");
            dgvSections.Columns.Add("term", "Academic term");
            dgvSections.Columns.Add("status", "Status");
            lblSectionStatus.Dock = DockStyle.Bottom;
            lblSectionStatus.Height = 30;
            lblSectionStatus.Padding = new Padding(16, 6, 0, 0);
            page.Controls.Add(dgvSections);
            page.Controls.Add(lblSectionStatus);
            page.Controls.Add(input);
        }

        private void BuildEnrollmentTab(TabPage page)
        {
            var input = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 94,
                Padding = new Padding(16, 12, 16, 8),
                ColumnCount = 4,
                RowCount = 2
            };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 136F));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 182F));
            input.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            input.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cmbEnrollmentSection.DropDownStyle = ComboBoxStyle.DropDownList;
            PlaceCell(input, new Label { Text = "Student ID", Dock = DockStyle.Fill }, 0, 0);
            PlaceCell(input, new Label { Text = "Section", Dock = DockStyle.Fill }, 1, 0);
            PlaceCell(input, new Label { Text = "Add", Dock = DockStyle.Fill }, 2, 0);
            PlaceCell(input, new Label { Text = "Selected enrollment", Dock = DockStyle.Fill }, 3, 0);
            PlaceCell(input, txtStudentId, 0, 1);
            PlaceCell(input, cmbEnrollmentSection, 1, 1);
            PlaceCell(input, btnEnroll, 2, 1);
            PlaceCell(input, btnToggleEnrollment, 3, 1);

            ConfigureGrid(dgvEnrollments);
            dgvEnrollments.Columns.Add("studentId", "Student ID");
            dgvEnrollments.Columns.Add("student", "Student");
            dgvEnrollments.Columns.Add("section", "Section");
            dgvEnrollments.Columns.Add("course", "Course");
            dgvEnrollments.Columns.Add("term", "Academic term");
            dgvEnrollments.Columns.Add("status", "Status");
            lblEnrollmentStatus.Dock = DockStyle.Bottom;
            lblEnrollmentStatus.Height = 30;
            lblEnrollmentStatus.Padding = new Padding(16, 6, 0, 0);
            page.Controls.Add(dgvEnrollments);
            page.Controls.Add(lblEnrollmentStatus);
            page.Controls.Add(input);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
        }

        private static void PlaceCell(TableLayoutPanel panel, Control control, int column, int row)
        {
            control.Margin = new Padding(4);
            if (control is Label) ((Label)control).TextAlign = ContentAlignment.MiddleLeft;
            if (control is Button || control is TextBox || control is ComboBox) control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, column, row);
        }

        private void RefreshAll()
        {
            try
            {
                RefreshSubjectsAndSections();
                RefreshEnrollments();
                lblSectionStatus.Text = "Ready";
                lblEnrollmentStatus.Text = "Ready";
            }
            catch (Exception)
            {
                SetStatus("Could not load sections or enrollments. Check the database connection.", UiTheme.Danger);
            }
        }

        private void RefreshSubjectsAndSections()
        {
            DataTable subjects = AppData.GetSubjects();
            subjects.Columns.Add("display_name", typeof(string));
            foreach (DataRow row in subjects.Rows)
                row["display_name"] = Convert.ToString(row["code"]) + " | " + Convert.ToString(row["name"]);
            var activeSubjects = new DataView(subjects) { RowFilter = "status = 'Active'" };
            cmbSubject.DataSource = activeSubjects;
            cmbSubject.DisplayMember = "display_name";
            cmbSubject.ValueMember = "code";

            DataTable sections = AppData.GetSections();
            sections.Columns.Add("display_name", typeof(string));
            foreach (DataRow row in sections.Rows)
                row["display_name"] = Convert.ToString(row["subject_code"]) + " | " + Convert.ToString(row["name"]) + " | " + Convert.ToString(row["term"]);
            cmbEnrollmentSection.DataSource = new DataView(sections) { RowFilter = "status = 'Active'" };
            cmbEnrollmentSection.DisplayMember = "display_name";
            cmbEnrollmentSection.ValueMember = "id";

            dgvSections.Rows.Clear();
            foreach (DataRow row in sections.Rows)
            {
                int index = dgvSections.Rows.Add(row["subject_code"], row["subject_name"], row["name"], row["term"], row["status"]);
                dgvSections.Rows[index].Tag = Convert.ToInt32(row["id"]);
            }
        }

        private void RefreshEnrollments()
        {
            dgvEnrollments.Rows.Clear();
            foreach (DataRow row in AppData.GetSectionEnrollments().Rows)
            {
                int index = dgvEnrollments.Rows.Add(row["student_id"], row["student_name"], row["section_name"],
                    row["subject_name"], row["academic_term"], row["status"]);
                dgvEnrollments.Rows[index].Tag = Convert.ToInt32(row["id"]);
            }
            UpdateToggleText();
        }

        private void SaveSection()
        {
            if (cmbSubject.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtSectionName.Text) || string.IsNullOrWhiteSpace(txtAcademicTerm.Text))
            {
                SetStatus("Select a course and enter a section name and academic term.", UiTheme.Danger);
                return;
            }
            try
            {
                AppData.SaveSection(Convert.ToString(cmbSubject.SelectedValue), txtSectionName.Text.Trim(), txtAcademicTerm.Text.Trim());
                txtSectionName.Clear();
                RefreshSubjectsAndSections();
                lblSectionStatus.Text = "Section created.";
                lblSectionStatus.ForeColor = UiTheme.Muted;
            }
            catch (Exception ex)
            {
                lblSectionStatus.Text = "Section could not be saved: " + ex.Message;
                lblSectionStatus.ForeColor = UiTheme.Danger;
            }
        }

        private void EnrollStudent()
        {
            int studentId;
            if (!int.TryParse(txtStudentId.Text.Trim(), out studentId) || cmbEnrollmentSection.SelectedIndex < 0)
            {
                SetStatus("Enter an active student's ID and select a section.", UiTheme.Danger);
                return;
            }
            try
            {
                AppData.EnrollStudent(studentId, Convert.ToInt32(cmbEnrollmentSection.SelectedValue));
                txtStudentId.Clear();
                RefreshEnrollments();
                lblEnrollmentStatus.Text = "Student enrolled.";
                lblEnrollmentStatus.ForeColor = UiTheme.Muted;
            }
            catch (Exception ex)
            {
                lblEnrollmentStatus.Text = "Enrollment could not be saved: " + ex.Message;
                lblEnrollmentStatus.ForeColor = UiTheme.Danger;
            }
        }

        private void ToggleEnrollment()
        {
            if (dgvEnrollments.CurrentRow == null || dgvEnrollments.CurrentRow.Tag == null)
            {
                lblEnrollmentStatus.Text = "Select an enrollment first.";
                lblEnrollmentStatus.ForeColor = UiTheme.Danger;
                return;
            }
            int id = Convert.ToInt32(dgvEnrollments.CurrentRow.Tag);
            string currentStatus = Convert.ToString(dgvEnrollments.CurrentRow.Cells["status"].Value);
            string status = currentStatus == "Active" ? "Inactive" : "Active";
            try
            {
                AppData.SetStudentSectionStatus(id, status);
                RefreshEnrollments();
                lblEnrollmentStatus.Text = "Enrollment " + status.ToLowerInvariant() + ".";
                lblEnrollmentStatus.ForeColor = UiTheme.Muted;
            }
            catch (Exception ex)
            {
                lblEnrollmentStatus.Text = "Enrollment could not be updated: " + ex.Message;
                lblEnrollmentStatus.ForeColor = UiTheme.Danger;
            }
        }

        private void UpdateToggleText()
        {
            btnToggleEnrollment.Enabled = dgvEnrollments.CurrentRow != null;
            if (dgvEnrollments.CurrentRow == null) btnToggleEnrollment.Text = "Deactivate enrollment";
            else btnToggleEnrollment.Text = Convert.ToString(dgvEnrollments.CurrentRow.Cells["status"].Value) == "Active"
                ? "Deactivate" : "Reactivate";
            if (btnToggleEnrollment.Enabled)
                btnToggleEnrollment.BackColor = btnToggleEnrollment.Text == "Deactivate" ? UiTheme.Danger : UiTheme.Primary;
        }

        private void SetStatus(string message, Color color)
        {
            lblSectionStatus.Text = message;
            lblSectionStatus.ForeColor = color;
            lblEnrollmentStatus.Text = message;
            lblEnrollmentStatus.ForeColor = color;
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Course = new System.Windows.Forms.TabPage();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.Course.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Course);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1109, 586);
            this.tabControl1.TabIndex = 0;
            // 
            // Course
            // 
            this.Course.Controls.Add(this.dataGridView1);
            this.Course.Controls.Add(this.button1);
            this.Course.Controls.Add(this.textBox2);
            this.Course.Controls.Add(this.label3);
            this.Course.Controls.Add(this.textBox1);
            this.Course.Controls.Add(this.label2);
            this.Course.Controls.Add(this.comboBox1);
            this.Course.Controls.Add(this.label1);
            this.Course.Location = new System.Drawing.Point(4, 29);
            this.Course.Name = "Course";
            this.Course.Padding = new System.Windows.Forms.Padding(3);
            this.Course.Size = new System.Drawing.Size(1101, 553);
            this.Course.TabIndex = 0;
            this.Course.Text = "Course Section";
            this.Course.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(272, 60);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(190, 29);
            this.textBox1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(267, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Section Name";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(22, 61);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(208, 28);
            this.comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Course/Subject";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Controls.Add(this.textBox4);
            this.tabPage2.Controls.Add(this.textBox3);
            this.tabPage2.Controls.Add(this.button3);
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1101, 553);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Student Enrollment";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(496, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 28);
            this.label3.TabIndex = 4;
            this.label3.Text = "Academic Term";
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(501, 60);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(190, 29);
            this.textBox2.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.SlateBlue;
            this.button1.Location = new System.Drawing.Point(722, 42);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(162, 47);
            this.button1.TabIndex = 6;
            this.button1.Text = "Create Section";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dataGridView1.Location = new System.Drawing.Point(0, 119);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1105, 434);
            this.dataGridView1.TabIndex = 7;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Course Code";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Course";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Section";
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Academic Term";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Status";
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(18, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 28);
            this.label4.TabIndex = 3;
            this.label4.Text = "Student ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(283, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Section";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(838, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(179, 28);
            this.label6.TabIndex = 5;
            this.label6.Text = "Select Enrollment";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(705, 19);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 28);
            this.label7.TabIndex = 6;
            this.label7.Text = "Add";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.SlateBlue;
            this.button2.Location = new System.Drawing.Point(666, 50);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(162, 47);
            this.button2.TabIndex = 7;
            this.button2.Text = "Create Section";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(855, 50);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(162, 47);
            this.button3.TabIndex = 8;
            this.button3.Text = "Create Section";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(288, 59);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(320, 29);
            this.textBox3.TabIndex = 9;
            // 
            // textBox4
            // 
            this.textBox4.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(23, 59);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(220, 29);
            this.textBox4.TabIndex = 10;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.Column6});
            this.dataGridView2.Location = new System.Drawing.Point(0, 123);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.RowTemplate.Height = 28;
            this.dataGridView2.Size = new System.Drawing.Size(1101, 434);
            this.dataGridView2.TabIndex = 11;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Student ID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Student";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Section";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Course";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Academic Term";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Status";
            this.Column6.MinimumWidth = 8;
            this.Column6.Name = "Column6";
            // 
            // SectionManager
            // 
            this.ClientSize = new System.Drawing.Size(1109, 586);
            this.Controls.Add(this.tabControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SectionManager";
            this.Load += new System.EventHandler(this.SectionManager_Load);
            this.tabControl1.ResumeLayout(false);
            this.Course.ResumeLayout(false);
            this.Course.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);

        }

        private void SectionManager_Load(object sender, EventArgs e)
        {

        }

      

        private void label2_Click_1(object sender, EventArgs e)
        {

        }
    }
}
