using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using static Student_Assessment_System_with_Item_Analysis.FormLayout;

namespace Student_Assessment_System_with_Item_Analysis.Admin
{
    public partial class AddUser : Form
    {
        public AddUser()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            Text = "Add user";
            StartPosition = FormStartPosition.CenterParent;
            Window(this, 580, 404, 460, 388);
            label9.Visible = textBox6.Visible = false;
            label3.Text = "Middle name (optional)";
            Page(this, (56, label8),
                (62, Line((-1, Field(label1, textBox3)), (-1, Field(label3, textBox1)))),
                (62, Line((-1, Field(label2, textBox2)), (-1, Field(label4, textBox4)))),
                (62, Line((-1, Field(label6, cmbRole)), (-1, Field(label7, comboBox1)))),
                (62, Field(label5, textBox5)), (-1, null),
                (44, Line((-1, null), (120, button1), (120, button2))));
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
                MessageBox.Show(this, "Could not save user: " + ex.Message, "Add user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
