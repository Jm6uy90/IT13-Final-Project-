using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class AdminForm : Form
    {
        private readonly AdminRepository _repository = new AdminRepository();

        public AdminForm(UserIdentity identity = null)
        {
            InitializeComponent();
            btnAddUser.Click += btnAddUser_Click;
            btnUpdateUser.Click += btnUpdateUser_Click;
            btnDeactivate.Click += btnDeactivate_Click;
            btnSaveRecord.Click += btnSaveRecord_Click;
            btnLogut.Click += btnLogut_Click;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            cmbRecordType.SelectedIndexChanged += cmbRecordType_SelectedIndexChanged;
            if (cmbRecordType.Items.Count > 0) cmbRecordType.SelectedIndex = 0;
            Shown += AdminForm_Shown;
        }

        private void AdminForm_Shown(object sender, EventArgs e)
        {
            Shown -= AdminForm_Shown;
            LoadDashboard();
            LoadUsers();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnDashboard opens tabDashboard, and so on
            tbcAdmin.SelectedTab = tbcAdmin.TabPages["tab" + ((Button)sender).Name.Substring(3)];

            if (tbcAdmin.SelectedTab == tabDashboard) LoadDashboard();
            else if (tbcAdmin.SelectedTab == tabUsers) LoadUsers();
            else if (tbcAdmin.SelectedTab == tabAcademic) LoadAcademicRecords();
        }

        private void LoadDashboard()
        {
            try
            {
                DashboardStats stats = _repository.GetDashboardStats();
                lblTotalUsers.Text = "Users: " + stats.Users;
                lblTotalTeachers.Text = "Teachers: " + stats.Teachers;
                lblTotalStudents.Text = "Students: " + stats.Students;
                lblTotalSubjects.Text = "Subjects: " + stats.Subjects;
                dgvActivity.AutoGenerateColumns = false;
                colActivityDate.DataPropertyName = "ActivityDate";
                colActivityUser.DataPropertyName = "ActivityUser";
                colActivityAction.DataPropertyName = "ActivityAction";
                dgvActivity.DataSource = _repository.GetRecentActivity();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnLogut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Close();
        }

        private void LoadUsers()
        {
            try
            {
                dgvUsers.AutoGenerateColumns = false;
                colUsersId.DataPropertyName = "Id";
                colUsersUsername.DataPropertyName = "Username";
                colUsersFullName.DataPropertyName = "FullName";
                colUsersEmail.DataPropertyName = "Email";
                colUsersRole.DataPropertyName = "Role";
                colUsersStatus.DataPropertyName = "Status";
                dgvUsers.DataSource = _repository.GetUsers();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void LoadAcademicRecords()
        {
            if (string.IsNullOrWhiteSpace(cmbRecordType.Text)) return;

            try
            {
                dgvRecords.AutoGenerateColumns = false;
                colRecordsCode.DataPropertyName = "Code";
                colRecordsName.DataPropertyName = "Name";
                colRecordsDetails.DataPropertyName = "Details";
                colRecordsStatus.DataPropertyName = "Status";
                dgvRecords.DataSource = _repository.GetAcademicRecords(cmbRecordType.Text);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!ValidateUserFields(true)) return;

            try
            {
                _repository.AddUser(textBox1.Text, txtFullName.Text, txtEmail.Text, txtPassword.Text, cmbRole.Text);
                LoadUsers();
                ClearUserFields();
                MessageBox.Show("User added successfully.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("The email or username is already registered.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            int userId;
            if (!TryGetSelectedUserId(out userId) || !ValidateUserFields(false)) return;

            try
            {
                _repository.UpdateUser(userId, textBox1.Text, txtFullName.Text, txtEmail.Text, txtPassword.Text, cmbRole.Text);
                LoadUsers();
                MessageBox.Show("User updated successfully.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("The email is already registered.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            int userId;
            if (!TryGetSelectedUserId(out userId)) return;

            if (MessageBox.Show("Deactivate the selected user?", "Users", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _repository.DeactivateUser(userId);
                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            if (cmbRecordType.Text != "Subject")
            {
                MessageBox.Show("Only Subject records can be created with the current controls.", "Academic Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter both a subject code and name.", "Academic Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repository.AddSubject(txtCode.Text, txtName.Text);
                LoadAcademicRecords();
                txtCode.Clear();
                txtName.Clear();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("The subject code is already registered.", "Academic Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            textBox1.Text = Convert.ToString(dgvUsers.CurrentRow.Cells[colUsersUsername.Index].Value);
            txtFullName.Text = Convert.ToString(dgvUsers.CurrentRow.Cells[colUsersFullName.Index].Value);
            txtEmail.Text = Convert.ToString(dgvUsers.CurrentRow.Cells[colUsersEmail.Index].Value);
            cmbRole.Text = Convert.ToString(dgvUsers.CurrentRow.Cells[colUsersRole.Index].Value);
            txtPassword.Clear();
        }

        private void cmbRecordType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAcademicRecords();
        }

        private bool TryGetSelectedUserId(out int userId)
        {
            userId = 0;
            if (dgvUsers.CurrentRow == null || !int.TryParse(Convert.ToString(dgvUsers.CurrentRow.Cells[colUsersId.Index].Value), out userId))
            {
                MessageBox.Show("Select a user first.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateUserFields(bool passwordRequired)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(cmbRole.Text) || (passwordRequired && txtPassword.Text.Length < 8))
            {
                MessageBox.Show(passwordRequired ? "Enter a username, full name, email, role, and a password of at least 8 characters." : "Enter a username, full name, email, and role.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearUserFields()
        {
            textBox1.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }

        private static void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show("Database operation failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
