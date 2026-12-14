using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class FrmAdmin : Form
    {
        private readonly IAuthService _auth = new DbAuthService();

        public FrmAdmin()
        {
            InitializeComponent();

            ClientSize = new Size(1046, 664);
            MinimumSize = new Size(1046, 664);
            MaximumSize = new Size(1046, 664);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;

            // hide the error message as soon as the user edits anything
            textBox1.TextChanged += (s, e) => lblError.Visible = false;
            textBox2.TextChanged += (s, e) => lblError.Visible = false;
            cmbRole.SelectedIndexChanged += (s, e) => lblError.Visible = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Show Password toggle
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void ShowError(string message, Control focusTarget)
        {
            lblError.Text = message;
            lblError.Visible = true;
            focusTarget.Focus();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;
            string role = cmbRole.Text;

            // 1. validation
            if (username.Length == 0) { ShowError("Please enter your username.", textBox1); return; }
            if (password.Length == 0) { ShowError("Please enter your password.", textBox2); return; }
            if (role.Length == 0) { ShowError("Please select your role.", cmbRole); return; }

            // 2. authentication
            UserIdentity identity;
            try
            {
                identity = _auth.AuthenticateUser(username, password, role);
            }
            catch (Exception ex)
            {
                ShowError("Unable to connect to the database: " + ex.Message, textBox1);
                return;
            }

            if (identity == null)
            {
                textBox2.Clear();
                ShowError("Invalid username, password or role.", textBox2);
                return;
            }

            // 3. open the dashboard that matches the role
            Form form;
            if (role == "Teacher") form = new TeacherForm(identity);
            else if (role == "Student") form = new StudentForm(identity);
            else form = new AdminForm(identity);

            // closing a role window brings the login back
            form.FormClosed += (s, args) =>
            {
                textBox2.Clear();
                lblError.Visible = false;
                checkBox1.Checked = false;
                this.Show();
            };
            form.Show();
            this.Hide();
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {

        }

        private void SignINLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register createAdmin = new Register();
            createAdmin.FormClosed += (s, args) =>
            {
                textBox2.Clear();
                lblError.Visible = false;
                checkBox1.Checked = false;
                this.Show();
                this.Activate();
            };
            createAdmin.Show();
            this.Hide();
        }
    }
}
