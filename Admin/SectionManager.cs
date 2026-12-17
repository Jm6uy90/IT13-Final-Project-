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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.Course.SuspendLayout();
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
            this.Course.Controls.Add(this.label1);
            this.Course.Location = new System.Drawing.Point(4, 29);
            this.Course.Name = "Course";
            this.Course.Padding = new System.Windows.Forms.Padding(3);
            this.Course.Size = new System.Drawing.Size(1101, 553);
            this.Course.TabIndex = 0;
            this.Course.Text = "Course Section";
            this.Course.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(192, 67);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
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
            // SectionManager
            // 
            this.ClientSize = new System.Drawing.Size(1109, 586);
            this.Controls.Add(this.tabControl1);
            this.Name = "SectionManager";
            this.Load += new System.EventHandler(this.SectionManager_Load);
            this.tabControl1.ResumeLayout(false);
            this.Course.ResumeLayout(false);
            this.Course.PerformLayout();
            this.ResumeLayout(false);

        }

        private void SectionManager_Load(object sender, EventArgs e)
        {

        }
    }
}
