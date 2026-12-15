using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    // Helper para parehas tanan ang design sa mga forms
    public static class Ui
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Dark = Color.FromArgb(30, 41, 59);
        public static readonly Color Bg = Color.FromArgb(241, 245, 249);
        public static readonly Color Good = Color.FromArgb(22, 163, 74);
        public static readonly Color Warn = Color.FromArgb(217, 119, 6);
        public static readonly Color Bad = Color.FromArgb(220, 38, 38);

        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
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
                ForeColor = Dark
            };
        }

        public static TextBox Txt(int x, int y, int w = 220)
        {
            return new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 10) };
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
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            foreach (string c in cols) g.Columns.Add(c, c);
            return g;
        }

        public static Panel Card(string title, string value, Color color, int x, int y)
        {
            Panel p = new Panel { Location = new Point(x, y), Size = new Size(200, 85), BackColor = color };
            p.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(12, 8)
            });
            p.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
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
