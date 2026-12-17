using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class MainForm : Form
    {
        private Panel sidebar, content;
        private Button activeBtn;
        private string role;

        public MainForm(string role, string userName)
        {
            this.role = role;
            Text = "Campus Assess | " + role;
            Size = new Size(1360, 820);
            MinimumSize = new Size(1120, 700);
            StartPosition = FormStartPosition.CenterScreen;

            content = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Bg, AutoScroll = true, Padding = new Padding(14) };
            sidebar = new Panel { Dock = DockStyle.Left, Width = 238, BackColor = Ui.Dark };

            Panel top = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.White, Padding = new Padding(22, 0, 22, 0) };
            top.Controls.Add(new Label
            {
                Text = "Good day, " + userName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Ui.Dark,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(1030, 22)
            });
            top.Controls.Add(new Label { Text = role + "  •  Campus Assess", Font = new Font("Segoe UI", 9), ForeColor = Ui.Muted, AutoSize = true, Location = new Point(22, 24) });

            Controls.Add(content);
            Controls.Add(top);
            Controls.Add(sidebar);

            BuildMenu();
        }

        private void BuildMenu()
        {
            Label logo = new Label
            {
                Text = "CA  |  CAMPUS ASSESS",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 76,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            // Menu depende sa role
            List<KeyValuePair<string, Func<UserControl>>> items = new List<KeyValuePair<string, Func<UserControl>>>();
            items.Add(Item("Dashboard", () => new DashboardView()));
            if (role == "Admin")
            {
                items.Add(Item("User Management", () => new UsersView()));
                items.Add(Item("Subjects & Sections", () => new CoursesView()));
            }
            if (role == "Admin" || role == "Teacher")
            {
                items.Add(Item("Create Test", () => new TestCreationView()));
                items.Add(Item("Question Bank", () => new QuestionBankView()));
                items.Add(Item("Test Administration", () => new TestAdminView()));
                items.Add(Item("Item Analysis", () => new ItemAnalysisView()));
            }
            if (role == "Student")
            {
                items.Add(Item("Take Test", () => new TakeTestView()));
            }
            items.Add(Item("Reports", () => new ReportsView()));

            // reverse kay Dock=Top ang last added mao ang pinaka-ubos
            for (int i = items.Count - 1; i >= 0; i--)
            {
                KeyValuePair<string, Func<UserControl>> it = items[i];
                Button b = new Button
                {
                    Text = "   " + it.Key,
                    Dock = DockStyle.Top,
                    Height = 46,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    BackColor = Ui.Dark,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10),
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) => { Highlight((Button)s); Show(it.Value()); };
                sidebar.Controls.Add(b);
            }
            sidebar.Controls.Add(logo);

            Button logout = Ui.Btn("Sign out", Color.FromArgb(51, 58, 77), 0, 0, 220);
            logout.Dock = DockStyle.Bottom;
            logout.Height = 50;
            logout.Click += (s, e) => Application.Restart();
            sidebar.Controls.Add(logout);

            // buksan ang Dashboard sa sugod
            foreach (Control c in sidebar.Controls)
            {
                if (c is Button && c.Text.Trim() == "Dashboard") { ((Button)c).PerformClick(); break; }
            }
        }

        private static KeyValuePair<string, Func<UserControl>> Item(string name, Func<UserControl> f)
        {
            return new KeyValuePair<string, Func<UserControl>>(name, f);
        }

        private void Highlight(Button b)
        {
            if (activeBtn != null) activeBtn.BackColor = Ui.Dark;
            activeBtn = b;
            activeBtn.BackColor = Ui.Primary;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 313);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void Show(UserControl view)
        {
            view.Dock = DockStyle.Fill;
            while (content.Controls.Count > 0)
            {
                Control old = content.Controls[0];
                content.Controls.RemoveAt(0);
                old.Dispose();
            }
            content.Controls.Add(view);
        }
    }
}
