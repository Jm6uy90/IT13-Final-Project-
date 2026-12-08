using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class LoginForm : Form
    {
        public string Role { get; private set; }
        public string UserName { get; private set; }

        // Sample accounts lang (wala pay database)
        private string[,] accounts =
        {
            { "admin",   "admin123",   "Admin" },
            { "teacher", "teacher123", "Teacher" },
            { "student", "student123", "Student" }
        };

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim().ToLower();
            string pass = txtPass.Text;
            string role = cboRole.SelectedItem.ToString();

            for (int i = 0; i < accounts.GetLength(0); i++)
            {
                if (accounts[i, 0] == user && accounts[i, 1] == pass && accounts[i, 2] == role)
                {
                    Role = role;
                    UserName = user;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }

            MessageBox.Show("Wrong username, password, or role.\n\n" +
                "Sample accounts:\n" +
                "Admin:  admin / admin123\n" +
                "Teacher:  teacher / teacher123\n" +
                "Student:  student / student123",
                "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPass.Clear();
            txtPass.Focus();
        }
    }
}
