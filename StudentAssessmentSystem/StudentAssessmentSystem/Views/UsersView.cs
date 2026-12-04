using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class UsersView : BaseView
    {
        private DataGridView grid;
        private TextBox txtName, txtUser, txtPass;
        private ComboBox cboRole;

        public UsersView() : base("User Management")
        {
            grid = Ui.Grid(20, 60, 620, 480, "Full Name", "Username", "Role", "Status");
            grid.Rows.Add("Admin User", "admin", "Admin", "Active");
            grid.Rows.Add("Maria Santos", "msantos", "Teacher", "Active");
            grid.Rows.Add("Juan Dela Cruz", "jdelacruz", "Student", "Active");
            grid.Rows.Add("Ana Reyes", "areyes", "Student", "Inactive");
            Controls.Add(grid);

            Controls.Add(Ui.Lbl("Full Name", 670, 60, true));
            txtName = Ui.Txt(670, 82, 300);
            Controls.Add(txtName);
            Controls.Add(Ui.Lbl("Username", 670, 120, true));
            txtUser = Ui.Txt(670, 142, 300);
            Controls.Add(txtUser);
            Controls.Add(Ui.Lbl("Password", 670, 180, true));
            txtPass = Ui.Txt(670, 202, 300);
            txtPass.UseSystemPasswordChar = true;
            Controls.Add(txtPass);
            Controls.Add(Ui.Lbl("Role", 670, 240, true));
            cboRole = Ui.Combo(670, 262, 300, "Admin", "Teacher", "Student");
            Controls.Add(cboRole);

            Button add = Ui.Btn("Add", Ui.Good, 670, 320, 95);
            Button upd = Ui.Btn("Update", Ui.Primary, 775, 320, 95);
            Button del = Ui.Btn("Delete", Ui.Bad, 880, 320, 95);
            add.Click += (s, e) =>
            {
                if (txtName.Text == "" || txtUser.Text == "") { MessageBox.Show("Fill in all fields."); return; }
                grid.Rows.Add(txtName.Text, txtUser.Text, cboRole.Text, "Active");
                txtName.Clear(); txtUser.Clear(); txtPass.Clear();
            };
            upd.Click += (s, e) => Ui.UiOnly("Update user");
            del.Click += (s, e) =>
            {
                if (grid.CurrentRow != null) grid.Rows.Remove(grid.CurrentRow);
            };
            Controls.Add(add); Controls.Add(upd); Controls.Add(del);
        }
    }
}
