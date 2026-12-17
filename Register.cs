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
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox6.Text))
            {
                ShowValidation("Complete all fields before registering.");
                return;
            }
            if (!textBox6.Text.Contains("@"))
            {
                ShowValidation("Enter a valid email address.");
                return;
            }
            if (textBox2.Text.Length < 8)
            {
                ShowValidation("Use a password with at least 8 characters.");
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

        private void ShowValidation(string message)
        {
            ShowError(message);
            MessageBox.Show(this, message, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
