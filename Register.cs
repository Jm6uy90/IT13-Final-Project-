using System;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            panel3.Visible = false;
            // The artwork in pictureBox3 already includes the logo and tagline.
            pictureBox1.Visible = pictureBox2.Visible = AdminLogin.Visible = lblTagline.Visible = false;
            label6.Text = "Middle name (optional)";
            FormLayout.SignIn(this, panel2, panel1, label3, lblSubtitle, lblError, checkBox1, LoginBtn, linkLabel1,
                FormLayout.Line((-1, FormLayout.Field(label5, textBox4)), (-1, FormLayout.Field(label6, textBox3))),
                FormLayout.Line((-1, FormLayout.Field(label7, textBox5)), (-1, FormLayout.Field(label4, textBox6))),
                FormLayout.Field(label1, textBox1), FormLayout.Field(label2, textBox2));
            Text = "Create administrator account";
            textBox2.UseSystemPasswordChar = true;
            checkBox1.CheckedChanged += (s, e) => textBox2.UseSystemPasswordChar = !checkBox1.Checked;
            LoginBtn.Click += RegisterAdmin_Click;
            linkLabel1.LinkClicked += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            TextBox[] fields = { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };
            foreach (TextBox field in fields) field.TextChanged += (s, e) => lblError.Visible = false;
            AcceptButton = LoginBtn;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void RegisterAdmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))
            {
                ShowError("Complete all required fields before registering.");
                return;
            }
            if (!textBox6.Text.Contains("@"))
            {
                ShowError("Enter a valid email address.");
                return;
            }
            if (textBox2.Text.Length < 8)
            {
                ShowError("Use a password with at least 8 characters.");
                return;
            }
            try
            {
                AppData.CreateUser(textBox4.Text.Trim(), textBox3.Text.Trim(), textBox5.Text.Trim(),
                    textBox6.Text.Trim(), textBox1.Text.Trim(), textBox2.Text, "Admin", "Active");
                MessageBox.Show(this, "Administrator account created. You can now sign in with this account.",
                    "Registration complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Could not register this account: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
