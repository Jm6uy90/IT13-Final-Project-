using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis.Admin
{
    public partial class AddUser : Form
    {
        public AddUser()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            textBox5.UseSystemPasswordChar = true;
            button1.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            button2.Click += Save_Click;
            if (cmbRole.Items.Count > 0 && cmbRole.SelectedIndex < 0) cmbRole.SelectedIndex = 0;
            if (comboBox1.Items.Count > 0 && comboBox1.SelectedIndex < 0) comboBox1.SelectedItem = "Active";
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            AcceptButton = button2;
            CancelButton = button1;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string first = textBox3.Text.Trim();
            string middle = textBox1.Text.Trim();
            string last = textBox2.Text.Trim();
            string email = textBox4.Text.Trim();
            string password = textBox5.Text;
            if (first.Length == 0 || last.Length == 0 || email.Length == 0 || password.Length == 0 ||
                cmbRole.SelectedIndex < 0 || comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Complete all required fields.", "Add user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!email.Contains("@"))
            {
                MessageBox.Show(this, "Enter a valid email address.", "Add user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show(this, "Use a password with at least 8 characters.", "Add user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable existing = AppData.GetUsers();
                string baseUsername = new string((first + "." + last).ToLowerInvariant()
                    .Where(c => char.IsLetterOrDigit(c) || c == '.').ToArray());
                if (baseUsername.Length == 0) baseUsername = "user";
                string username = baseUsername;
                int suffix = 2;
                while (existing.AsEnumerable().Any(row => string.Equals(Convert.ToString(row["username"]), username,
                    StringComparison.OrdinalIgnoreCase))) username = baseUsername + suffix++;

                AppData.CreateUser(first, middle, last, email, username, password, cmbRole.Text, comboBox1.Text);
                MessageBox.Show(this, "User created. Username: " + username, "Add user", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                label8.Text = "Could not save user: " + ex.Message;
                label8.ForeColor = UiTheme.Danger;
            }
        }
    }
}
