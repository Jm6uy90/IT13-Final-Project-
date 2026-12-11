using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class LoginForm : Form
    {
        public string Role { get; private set; }
        public string UserName { get; private set; }

        private TextBox txtUser, txtPass;
        private ComboBox cboRole;

        public LoginForm()
        {
            Text = "Login - Student Assessment System";
            Size = new Size(420, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            Label title = new Label
            {
                Text = "Student Assessment System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Ui.Primary,
                AutoSize = true,
                Location = new Point(55, 30)
            };
            Label sub = Ui.Lbl("with Item Analysis", 150, 65);

            Controls.Add(title);
            Controls.Add(sub);
            Controls.Add(Ui.Lbl("Username", 60, 110, true));
            txtUser = Ui.Txt(60, 132, 280);
            Controls.Add(txtUser);

            Controls.Add(Ui.Lbl("Password", 60, 170, true));
            txtPass = Ui.Txt(60, 192, 280);
            txtPass.UseSystemPasswordChar = true;
            Controls.Add(txtPass);

            Controls.Add(Ui.Lbl("Login as", 60, 230, true));
            cboRole = Ui.Combo(60, 252, 280, "Admin", "Teacher", "Student");
            Controls.Add(cboRole);

            Button btn = Ui.Btn("LOGIN", Ui.Primary, 60, 300, 280);
            btn.Click += BtnLogin_Click;
            Controls.Add(btn);
            AcceptButton = btn;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(763, 253);
            this.Name = "LoginForm";
            this.ResumeLayout(false);

        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            Role = cboRole.SelectedItem.ToString();
            UserName = string.IsNullOrWhiteSpace(txtUser.Text) ? Role : txtUser.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
