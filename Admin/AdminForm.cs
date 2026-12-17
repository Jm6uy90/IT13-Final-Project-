using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Student_Assessment_System_with_Item_Analysis.FormLayout;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class AdminForm : Form
    {
        private Button[] navButtons;

        public AdminForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            var enrollments = new Button { Name = "btnEnrollments", Text = "Enrolled Students" };
            var admins = new Button { Name = "btnAdmins", Text = "Administrators" };
            navButtons = new[] { btnDashboard, btnUsers, btnAcademic, button5, button8, button9, enrollments, admins, button15 };
            enrollments.Click += (s, e) => NavigateTo(tabPage4, enrollments);
            admins.Click += (s, e) => NavigateTo(tabPage5, admins);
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
            button18.Click += (s, e) => RunSafely(() => RefreshRoleUsers(dataGridView5, "Admin", textBox6.Text.Trim()));
            button19.Click += (s, e) => RunSafely(() => RefreshRoleUsers(dataGridView1, "Teacher", textBox7.Text.Trim()));

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Active", "Inactive" });
            comboBox1.SelectedIndex = 0;

            btnAcademic.Text = "Subject Setup";
            label5.Text = "Teachers";
            label6.Text = "Students";
            label18.Text = "Administrators";
            Dashboard(this, pnlSidebar, lblBrand, tbcAdmin, navButtons, button13);
            Page(tabDashboard, (48, lblDashboardHeader),
                (66, Metrics(lblTotalUsers, lblTotalTeachers, lblTotalStudents, lblTotalSubjects)),
                (36, lblActivity), (-1, dgvActivity));
            Page(tabUsers, (48, lblUsersHeader), (44, Actions(btnAddUser, btnUpdateUser, btnDeactivate)), (-1, dgvUsers));
            Page(Teacher, (48, lblAcademicHeader),
                (64, Line((-2, Field(lblCode, txtCode)), (-3, Field(label1, textBox1)),
                          (-3, Field(lblRecordType, textBox2)), (-2, Field(label2, comboBox1)))),
                (44, Actions(btnSaveRecord, button2, button1)), (-1, dgvRecords));
            label4.Visible = label8.Visible = false;
            SetupDirectory(tabPage1, label5, label19, textBox7, button19, label3, button3, button4, dataGridView1);
            SetupDirectory(tabPage2, label6, label16, textBox5, button14, label7, button6, button7, dataGridView2);
            SetupDirectory(tabPage5, label18, label14, textBox6, button18, label17, button16, button17, dataGridView5);
            button10.Text = "Save";
            label12.Visible = label13.Visible = false;
            Page(tabPage3, (48, label9), (64, Line((-1, Field(label10, textBox3)), (-1, Field(label11, textBox4)))),
                (44, Actions(button10, button12, button11)), (-1, dataGridView3));
            label15.Text = "Enrolled Students";
            Page(tabPage4, (48, label15), (-1, dataGridView4));
            Load += (s, e) => RefreshAll();
        }

        private static void SetupDirectory(TabPage page, Label header, Label caption, TextBox query, Button search,
            Label actions, Button activate, Button deactivate, DataGridView grid)
        {
            caption.Text = "Search by ID, name, username or email";
            actions.Visible = false;
            Page(page, (48, header), (28, caption),
                (44, Line((-1, query), (108, search), (108, activate), (118, deactivate))), (-1, grid));
            query.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                search.PerformClick();
            };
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
            if (grid == dataGridView2)
            {
                var courses = AppData.GetSectionEnrollments().AsEnumerable()
                    .Where(row => row.Field<string>("status") == "Active")
                    .ToLookup(row => Convert.ToInt32(row["student_id"]), row => row.Field<string>("subject_name"));
                foreach (DataGridViewRow row in grid.Rows)
                    row.Cells[Column5.Index].Value = string.Join(", ", courses[(int)row.Tag].Distinct());
            }
        }

        private static void FillUserGrid(DataGridView grid, DataTable users)
        {
            grid.Rows.Clear();
            foreach (DataRow user in users.Rows)
            {
                int index = grid.Rows.Add(user["id"], user["first_name"], user["middle_name"], user["last_name"],
                    user["email"], user["role"]);
                grid.Rows[index].Cells[grid.Columns.Count - 1].Value = user["status"];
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
            RunSafely(() =>
            {
                RefreshEnrolledStudents();
                RefreshRoleUsers(dataGridView2, "Student", textBox5.Text.Trim());
                RefreshDashboard();
            });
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
                if (tbcAdmin.SelectedTab != tabDashboard)
                    MessageBox.Show(this, "The operation failed. Check the entered data and database connection.",
                        "Administration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {

        }
    }
}
