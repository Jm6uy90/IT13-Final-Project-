using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    // Helper para parehas tanan ang design sa mga forms
    public static class Ui
    {
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryLight = Color.FromArgb(238, 242, 255);
        public static readonly Color Dark = Color.FromArgb(24, 31, 51);
        public static readonly Color Bg = Color.FromArgb(246, 247, 251);
        public static readonly Color Good = Color.FromArgb(5, 150, 105);
        public static readonly Color Warn = Color.FromArgb(217, 119, 6);
        public static readonly Color Bad = Color.FromArgb(220, 38, 38);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Line = Color.FromArgb(226, 232, 240);

        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Dark,
                AutoSize = true,
                Location = new Point(20, 15)
            };
        }

        public static Label Lbl(string text, int x, int y, bool bold = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 9.5f, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? Dark : Muted
            };
        }

        public static TextBox Txt(int x, int y, int w = 220)
        {
            return new TextBox { Location = new Point(x, y), Width = w, Height = 30, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
        }

        public static ComboBox Combo(int x, int y, int w, params string[] items)
        {
            ComboBox cb = new ComboBox
            {
                Location = new Point(x, y),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cb.Items.AddRange(items);
            if (items.Length > 0) cb.SelectedIndex = 0;
            return cb;
        }

        public static Button Btn(string text, Color color, int x, int y, int w = 120)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 34),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static DataGridView Grid(int x, int y, int w, int h, params string[] cols)
        {
            DataGridView g = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            g.ColumnHeadersHeight = 38;
            g.RowTemplate.Height = 34;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            g.DefaultCellStyle.ForeColor = Dark;
            g.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            g.DefaultCellStyle.SelectionForeColor = Dark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.GridColor = Line;
            foreach (string c in cols) g.Columns.Add(c, c);
            return g;
        }

        public static Panel Card(string title, string value, Color color, int x, int y)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(200, 92), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(12, 8)
            });
            p.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Muted,
                AutoSize = true,
                Location = new Point(14, 55)
            });
            return p;
        }

        public static void UiOnly(string action)
        {
            MessageBox.Show(action + "\n\n(UI lang ni. Wala pay backend/database.)", "Student Assessment System",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // Base class sa tanan nga views (OOP - Inheritance)
    public class BaseView : UserControl
    {
        public BaseView(string title)
        {
            Dock = DockStyle.Fill;
            BackColor = Ui.Bg;
            Controls.Add(Ui.Title(title));
        }
    }
}
