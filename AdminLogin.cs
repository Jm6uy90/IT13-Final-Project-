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
            FormLayout.SignIn(this, panel2, panel1, label3, lblSubtitle, lblError, checkBox1, LoginBtn, linkLabel1,
                FormLayout.Field(label1, textBox1), FormLayout.Field(label2, textBox2));
            textBox1.TextChanged += (s, e) => lblError.Visible = false;
            textBox2.TextChanged += (s, e) => lblError.Visible = false;
            linkLabel1.LinkClicked += (s, e) =>
            {
                textBox2.Clear();
                checkBox1.Checked = false;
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
                lblError.Text = "Sign -in is temporarily unavailable. Please try again later.";
                LoginBtn.Enabled = true;
                return;
            }

            if (!authenticated)
            {
                textBox2.Clear();
                lblError.Text = "Incorrect username or password, or your account has been deactivated.";
                lblError.Visible = true;
                textBox2.Focus();
                LoginBtn.Enabled = true;
                return;
            }

            textBox2.Clear();
            checkBox1.Checked = false;
            try
            {
                Form dashboard;
                switch (role)
                {
                    case "Teacher": dashboard = new TeacherForm(username); break;
                    case "Student": dashboard = new StudentForm(username); break;
                    case "Admin": dashboard = new AdminForm(); break;
                    default:
                        lblError.Text = "This account has no supported role.";
                        lblError.Visible = true;
                        return;
                }
                Hide();
                using (dashboard) dashboard.ShowDialog(this);
            }
            finally
            {
                LoginBtn.Enabled = true;
                Show();
                Activate();
                textBox2.Focus();
            }
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
