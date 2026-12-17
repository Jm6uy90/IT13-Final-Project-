using System;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class FrmAdmin : Form
    {
        private readonly DbAuthService _auth = new DbAuthService();

        public FrmAdmin()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            textBox1.TextChanged += (s, e) => lblError.Visible = false;
            textBox2.TextChanged += (s, e) => lblError.Visible = false;
            linkLabel1.LinkClicked += (s, e) =>
            {
                Hide();
                using (Register register = new Register()) register.ShowDialog();
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    textBox1.Focus();
                }
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;
            if (username.Length == 0 || password.Length == 0)
            {
                lblError.Visible = true;
                lblError.Text = "Enter your username and password.";
                if (username.Length == 0) textBox1.Focus();
                else textBox2.Focus();
                return;
            }

            LoginBtn.Enabled = false;
            bool authenticated;
            string role;
            try
            {
                authenticated = _auth.Authenticate(username, password, out role);
            }
            catch (Exception)
            {
                lblError.Visible = true;
                lblError.Text = "Unable to sign in because the authentication service is unavailable. Please try again.";
                LoginBtn.Enabled = true;
                return;
            }

            if (!authenticated)
            {
                lblError.Visible = true;
                lblError.Text = "Invalid credentials or inactive account.";
                textBox2.Clear();
                textBox2.Focus();
                LoginBtn.Enabled = true;
                return;
            }

            Hide();
            Form dashboard;
            if (role == "Teacher") dashboard = new TeacherForm(username);
            else if (role == "Student") dashboard = new StudentForm(username);
            else dashboard = new AdminForm();
            using (dashboard) dashboard.ShowDialog(this);
            textBox2.Clear();
            lblError.Visible = false;
            LoginBtn.Enabled = true;
            Show();
            Activate();
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
