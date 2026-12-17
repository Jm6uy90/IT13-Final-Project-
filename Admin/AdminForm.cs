using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class AdminForm : Form
    {
        private Button[] navButtons;

        public AdminForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            navButtons = new[] { btnDashboard, btnUsers, btnAcademic, button5, button8, button9, button15 };
            UiTheme.StyleSidebarAppearance(pnlSidebar, navButtons);
            UiTheme.SelectSidebarButton(btnDashboard, navButtons);

            button5.Click += (s, e) => NavigateTo(tabPage1, button5);
            button8.Click += (s, e) => NavigateTo(tabPage2, button8);
            button9.Click += (s, e) => NavigateTo(tabPage3, button9);
            button15.Text = "Sections & Enrollment";
            button15.Click += (s, e) => OpenSectionManager();
            button13.Click += (s, e) => Close();

            btnAddUser.Click += (s, e) => AddUser_Click();
            btnUpdateUser.Click += (s, e) => ChangeSelectedUserStatus(dgvUsers, "Active");
            btnDeactivate.Click += (s, e) => ChangeSelectedUserStatus(dgvUsers, "Inactive");
            btnSaveRecord.Click += (s, e) => SaveSubject_Click();
            button1.Click += (s, e) => ChangeSelectedSubjectStatus("Inactive");
            button2.Click += (s, e) => ChangeSelectedSubjectStatus("Active");
            button3.Click += (s, e) => ChangeSelectedUserStatus(dataGridView1, "Active");
            button4.Click += (s, e) => ChangeSelectedUserStatus(dataGridView1, "Inactive");
            button6.Click += (s, e) => ChangeSelectedUserStatus(dataGridView2, "Active");
            button7.Click += (s, e) => ChangeSelectedUserStatus(dataGridView2, "Inactive");
            button10.Click += (s, e) => SaveTeacherAssignment();
            button11.Click += (s, e) => ChangeSelectedAssignmentStatus("Inactive");
            button12.Click += (s, e) => ChangeSelectedAssignmentStatus("Active");
            button14.Click += (s, e) => SearchStudents();
            button16.Click += (s, e) => ChangeSelectedUserStatus(dataGridView5, "Active");
            button17.Click += (s, e) => ChangeSelectedUserStatus(dataGridView5, "Inactive");
            button18.Click += (s, e) => RefreshRoleUsers(dataGridView5, "Admin", textBox6.Text.Trim());
            button19.Click += (s, e) => RefreshRoleUsers(dataGridView1, "Teacher", textBox7.Text.Trim());

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Active", "Inactive" });
            comboBox1.SelectedIndex = 0;

            foreach (Button button in new[] { btnAddUser, btnUpdateUser, btnDeactivate, btnSaveRecord,
                button1, button2, button3, button4, button6, button7, button10, button11, button12,
                button14, button16, button17, button18, button19, button13 })
                UiTheme.ApplyButton(button);

            Load += (s, e) => RefreshAll();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;
            if (button == btnDashboard) NavigateTo(tabDashboard, button);
            else if (button == btnUsers) NavigateTo(tabUsers, button);
            else if (button == btnAcademic) NavigateTo(Teacher, button);
        }

        private void NavigateTo(TabPage page, Button button)
        {
            tbcAdmin.SelectedTab = page;
            UiTheme.SelectSidebarButton(button, navButtons);
            if (page == tabDashboard) RunSafely(RefreshDashboard);
            else if (page == tabUsers) RunSafely(RefreshUsers);
            else if (page == Teacher) RunSafely(RefreshSubjects);
            else if (page == tabPage1) RunSafely(() => RefreshRoleUsers(dataGridView1, "Teacher", textBox7.Text.Trim()));
            else if (page == tabPage2) RunSafely(() => RefreshRoleUsers(dataGridView2, "Student", textBox5.Text.Trim()));
            else if (page == tabPage3) RunSafely(RefreshTeacherAssignments);
            else if (page == tabPage4) RunSafely(RefreshEnrolledStudents);
            else if (page == tabPage5) RunSafely(() => RefreshRoleUsers(dataGridView5, "Admin", textBox6.Text.Trim()));
        }

        private void RefreshAll()
        {
            RunSafely(() =>
            {
                RefreshDashboard();
                RefreshUsers();
                RefreshSubjects();
                RefreshRoleUsers(dataGridView1, "Teacher", textBox7.Text.Trim());
                RefreshRoleUsers(dataGridView2, "Student", textBox5.Text.Trim());
                RefreshTeacherAssignments();
                RefreshEnrolledStudents();
                RefreshRoleUsers(dataGridView5, "Admin", textBox6.Text.Trim());
            });
        }

        private void RefreshDashboard()
        {
            lblTotalUsers.Text = "Users: " + AppData.Count();
            lblTotalTeachers.Text = "Teachers: " + AppData.Count("Teacher");
            lblTotalStudents.Text = "Students: " + AppData.Count("Student");
            lblTotalSubjects.Text = "Subjects: " + AppData.CountSubjects();
            lblActivity.Text = "Recent activity";
            lblActivity.ForeColor = UiTheme.Ink;
            dgvActivity.Rows.Clear();
            dgvActivity.Rows.Add(DateTime.Now.ToString("g"), "System", "Dashboard refreshed");
        }

        private void RefreshUsers()
        {
            FillUserGrid(dgvUsers, AppData.GetUsers());
        }

        private void RefreshRoleUsers(DataGridView grid, string role, string query)
        {
            FillUserGrid(grid, AppData.GetUsers(role, query));
        }

        private static void FillUserGrid(DataGridView grid, DataTable users)
        {
            grid.Rows.Clear();
            foreach (DataRow user in users.Rows)
            {
                int index = grid.Rows.Add(user["id"], user["first_name"], user["middle_name"], user["last_name"],
                    user["email"], user["role"], user["status"]);
                grid.Rows[index].Tag = Convert.ToInt32(user["id"]);
            }
        }

        private void RefreshSubjects()
        {
            dgvRecords.Rows.Clear();
            foreach (DataRow subject in AppData.GetSubjects().Rows)
            {
                int index = dgvRecords.Rows.Add(subject["code"], subject["name"], subject["topic"], subject["status"]);
                dgvRecords.Rows[index].Tag = Convert.ToInt32(subject["id"]);
            }
        }

        private void RefreshTeacherAssignments()
        {
            dataGridView3.Rows.Clear();
            foreach (DataRow assignment in AppData.GetTeacherAssignments().Rows)
            {
                int index = dataGridView3.Rows.Add(assignment["id"], assignment["teacher_id"],
                    assignment["subject_code"], assignment["role"], assignment["status"]);
                dataGridView3.Rows[index].Tag = Convert.ToInt32(assignment["id"]);
            }
        }

        private void RefreshEnrolledStudents()
        {
            dataGridView4.Rows.Clear();
            string[] headers = { "Student ID", "Student", "Section", "Course", "Academic term", "Status" };
            for (int i = 0; i < dataGridView4.Columns.Count && i < headers.Length; i++)
                dataGridView4.Columns[i].HeaderText = headers[i];
            foreach (DataRow enrollment in AppData.GetSectionEnrollments().Rows)
            {
                int index = dataGridView4.Rows.Add(enrollment["student_id"], enrollment["student_name"],
                    enrollment["section_name"], enrollment["subject_name"], enrollment["academic_term"], enrollment["status"]);
                dataGridView4.Rows[index].Tag = Convert.ToInt32(enrollment["id"]);
            }
        }

        private void OpenSectionManager()
        {
            using (var manager = new Student_Assessment_System_with_Item_Analysis.Admin.SectionManager())
                manager.ShowDialog(this);
            RunSafely(() => { RefreshEnrolledStudents(); RefreshDashboard(); });
        }

        private void AddUser_Click()
        {
            using (var dialog = new Student_Assessment_System_with_Item_Analysis.Admin.AddUser())
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshAll();
        }

        private void ChangeSelectedUserStatus(DataGridView grid, string status)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Tag == null)
            {
                MessageBox.Show(this, "Select a user first.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(grid.CurrentRow.Tag);
            RunSafely(() => { AppData.SetUserStatus(id, status); RefreshAll(); });
        }

        private void SaveSubject_Click()
        {
            string code = txtCode.Text.Trim();
            string name = textBox1.Text.Trim();
            string topic = textBox2.Text.Trim();
            if (code.Length == 0 || name.Length == 0)
            {
                MessageBox.Show(this, "Enter a subject code and name.", "Subject setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RunSafely(() =>
            {
                AppData.SaveSubject(name, code, topic, comboBox1.Text);
                txtCode.Clear(); textBox1.Clear(); textBox2.Clear(); comboBox1.SelectedIndex = 0;
                RefreshSubjects(); RefreshDashboard();
            });
        }

        private void ChangeSelectedSubjectStatus(string status)
        {
            if (dgvRecords.CurrentRow == null || dgvRecords.CurrentRow.Tag == null)
            {
                MessageBox.Show(this, "Select a subject first.", "Subject setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgvRecords.CurrentRow.Tag);
            RunSafely(() => { AppData.SetSubjectStatus(id, status); RefreshSubjects(); RefreshDashboard(); });
        }

        private void SaveTeacherAssignment()
        {
            int teacherId;
            string subjectCode = textBox4.Text.Trim();
            if (!int.TryParse(textBox3.Text.Trim(), out teacherId) || subjectCode.Length == 0)
            {
                MessageBox.Show(this, "Enter a teacher ID and subject code.", "Assigned teachers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RunSafely(() =>
            {
                AppData.SaveTeacherAssignment(teacherId, subjectCode);
                textBox3.Clear(); textBox4.Clear();
                RefreshTeacherAssignments();
            });
        }

        private void ChangeSelectedAssignmentStatus(string status)
        {
            if (dataGridView3.CurrentRow == null || dataGridView3.CurrentRow.Tag == null)
            {
                MessageBox.Show(this, "Select an assignment first.", "Assigned teachers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dataGridView3.CurrentRow.Tag);
            RunSafely(() => { AppData.SetTeacherAssignmentStatus(id, status); RefreshTeacherAssignments(); });
        }

        private void SearchStudents()
        {
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show(this, "Enter a student ID to search.", "Students", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RunSafely(() => RefreshRoleUsers(dataGridView2, "Student", textBox5.Text.Trim()));
        }

        private void RunSafely(Action action)
        {
            try
            {
                action();
                if (lblActivity.Text.StartsWith("Database operation failed", StringComparison.Ordinal))
                {
                    lblActivity.Text = "Recent activity";
                    lblActivity.ForeColor = UiTheme.Ink;
                }
            }
            catch (Exception)
            {
                lblActivity.Text = "Database operation failed; check the connection.";
                lblActivity.ForeColor = UiTheme.Danger;
            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {

        }
    }
}
