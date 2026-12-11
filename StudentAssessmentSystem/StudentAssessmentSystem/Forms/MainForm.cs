using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class MainForm : Form
    {
        public bool LoggedOut { get; private set; }

        private class NavItem
        {
            public string Text;
            public Func<UserControl> Create;
            public string[] Roles;
            public NavItem(string text, Func<UserControl> create, params string[] roles)
            {
                Text = text; Create = create; Roles = roles;
            }
        }

        private readonly string role;
        private readonly string user;
        private readonly Panel content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
        private readonly FlowLayoutPanel menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.Primary
        };
        private readonly Dictionary<Button, NavItem> buttons = new Dictionary<Button, NavItem>();

        public MainForm(string role, string user)
        {
            this.role = role;
            this.user = user;

            Text = "Student Assessment System";
            Size = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Theme.Body;

            var items = new List<NavItem>
            {
                new NavItem("Dashboard",        () => new DashboardPage(),        "Admin", "Teacher"),
                new NavItem("Tests",            () => new TestsPage(),            "Admin", "Teacher"),
                new NavItem("Question Bank",    () => new QuestionsPage(),        "Admin", "Teacher"),
                new NavItem("Take a Test",      () => new TakeTestPage(),         "Student"),
                new NavItem("Results",          () => new ResultsPage(),          "Admin", "Teacher", "Student"),
                new NavItem("Item Analysis",    () => new ItemAnalysisPage(),     "Admin", "Teacher"),
                new NavItem("Class Performance",() => new ClassPerformancePage(), "Admin", "Teacher"),
                new NavItem("Reports",          () => new ReportsPage(),          "Admin", "Teacher"),
            };

            // Sidebar
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Theme.Primary };

            var top = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Theme.Primary };
            top.Controls.Add(new Label
            {
                Text = "Assessment\nSystem", ForeColor = Color.White, AutoSize = true,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold), Location = new Point(20, 16)
            });
            top.Controls.Add(new Label
            {
                Text = "Hi, " + user + "\n" + role, ForeColor = Color.FromArgb(204, 251, 241),
                AutoSize = true, Location = new Point(22, 74)
            });

            var logout = MakeNavButton("Log out");
            logout.Dock = DockStyle.Bottom;
            logout.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to sign out?", "Sign out",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    LoggedOut = true;
                    Close();
                }
            };

            foreach (var item in items.Where(i => i.Roles.Contains(role)))
            {
                var b = MakeNavButton(item.Text);
                buttons[b] = item;
                b.Click += (s, e) => ShowPage((Button)s);
                menu.Controls.Add(b);
            }

            sidebar.Controls.Add(menu);
            sidebar.Controls.Add(logout);
            sidebar.Controls.Add(top);

            Controls.Add(content);
            Controls.Add(sidebar);

            if (buttons.Count > 0) ShowPage(buttons.Keys.First());
        }

        private Button MakeNavButton(string text)
        {
            var b = new Button
            {
                Text = text, Size = new Size(220, 46), Margin = new Padding(0),
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0),
                Font = new Font("Segoe UI", 10.5f), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Theme.PrimaryHover;
            return b;
        }

        private void ShowPage(Button clicked)
        {
            foreach (var b in buttons.Keys) b.BackColor = (b == clicked) ? Theme.PrimaryDark : Theme.Primary;

            foreach (Control old in content.Controls.Cast<Control>().ToList())
            {
                content.Controls.Remove(old);
                old.Dispose();
            }
            content.Controls.Add(buttons[clicked].Create());
        }
    }
}
