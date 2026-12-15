using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class UsersView : UserControl
    {
        public UsersView()
        {
            InitializeComponent();
            gridUsers.Rows.Add("Admin User", "admin", "Admin", "Active");
            gridUsers.Rows.Add("Maria Santos", "msantos", "Teacher", "Active");
            gridUsers.Rows.Add("Juan Dela Cruz", "jdelacruz", "Student", "Active");
            gridUsers.Rows.Add("Ana Reyes", "areyes", "Student", "Inactive");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtUser.Text == "")
            {
                MessageBox.Show("Fill in all fields.");
                return;
            }
            gridUsers.Rows.Add(txtName.Text, txtUser.Text, cboRole.Text, "Active");
            txtName.Clear();
            txtUser.Clear();
            txtPass.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Ui.UiOnly("Update user");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow != null) gridUsers.Rows.Remove(gridUsers.CurrentRow);
        }
    }
}
