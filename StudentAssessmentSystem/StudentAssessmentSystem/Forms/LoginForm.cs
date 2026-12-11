using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class LoginForm : Form
    {
        public string Role { get; private set; }
        public string UserName { get; private set; }

        private readonly TextBox txtUser = new TextBox();
        private readonly TextBox txtPass = new TextBox { UseSystemPasswordChar = true };
        private readonly ComboBox cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

        public LoginForm()
        {
            Text = "Student Assessment System";
            ClientSize = new Size(820, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = Theme.Body;
            BackColor = Color.White;

            // Left side: friendly welcome
            var left = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Theme.Primary };
            left.Controls.Add(new Label
            {
                Text = "Student Assessment\nSystem", ForeColor = Color.White,
                Font = new Font("Segoe UI", 24f, FontStyle.Bold), AutoSize = true, Location = new Point(36, 150)
            });
            left.Controls.Add(new Label
            {
                Text = "Make every test count.\nSee how your students grow.", ForeColor = Color.FromArgb(204, 251, 241),
                Font = new Font("Segoe UI", 12f), AutoSize = true, Location = new Point(38, 260)
            });

            // Right side: sign-in card
            var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            int x = 50, w = 340;

            right.Controls.Add(new Label { Text = "Welcome back!", Font = Theme.Title, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(x, 50) });
            right.Controls.Add(new Label { Text = "Sign in to continue.", ForeColor = Theme.Muted, AutoSize = true, Location = new Point(x + 2, 92) });

            right.Controls.Add(new Label { Text = "I am a...", AutoSize = true, Location = new Point(x, 140) });
            cboRole.Items.AddRange(new object[] { "Teacher", "Student", "Admin" });
            cboRole.SelectedIndex = 0;
            cboRole.SetBounds(x, 162, w, 30);
            right.Controls.Add(cboRole);

            right.Controls.Add(new Label { Text = "Username", AutoSize = true, Location = new Point(x, 206) });
            txtUser.SetBounds(x, 228, w, 30);
            right.Controls.Add(txtUser);

            right.Controls.Add(new Label { Text = "Password", AutoSize = true, Location = new Point(x, 272) });
            txtPass.SetBounds(x, 294, w, 30);
            right.Controls.Add(txtPass);

            var signIn = new Button { Text = "Sign in", Width = w };
            Theme.StyleButton(signIn);
            signIn.Location = new Point(x, 348);
            signIn.Click += SignIn_Click;
            right.Controls.Add(signIn);

            right.Controls.Add(new Label
            {
                Text = "This is a UI preview. Any username and password will work.",
                Font = Theme.Small, ForeColor = Theme.Muted, AutoSize = true, Location = new Point(x, 402)
            });

            Controls.Add(right);
            Controls.Add(left);
            AcceptButton = signIn;
        }

        private void SignIn_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "")
            {
                MessageBox.Show("Oops, please enter your username.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUser.Focus();
                return;
            }
            if (txtPass.Text == "")
            {
                MessageBox.Show("Please enter your password.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPass.Focus();
                return;
            }

            Role = cboRole.SelectedItem.ToString();
            UserName = txtUser.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}
