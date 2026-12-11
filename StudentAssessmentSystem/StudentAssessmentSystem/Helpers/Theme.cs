using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    /// <summary>
    /// One place for colors, fonts and styles. Change a color here and the whole app changes.
    /// </summary>
    public static class Theme
    {
        public static readonly Color Primary     = ColorTranslator.FromHtml("#0F766E");
        public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#0B5F59");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#115E59");
        public static readonly Color Background  = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color TextDark    = ColorTranslator.FromHtml("#1E293B");
        public static readonly Color Muted       = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Border      = ColorTranslator.FromHtml("#CBD5E1");
        public static readonly Color Good        = ColorTranslator.FromHtml("#16A34A");
        public static readonly Color Warn        = ColorTranslator.FromHtml("#D97706");
        public static readonly Color Bad         = ColorTranslator.FromHtml("#DC2626");

        public static readonly Font Body    = new Font("Segoe UI", 10f);
        public static readonly Font Small   = new Font("Segoe UI", 9f);
        public static readonly Font Heading = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font Title   = new Font("Segoe UI", 20f, FontStyle.Bold);

        public static void StyleButton(Button b, bool secondary = false)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Font = Body;
            b.Height = 38;
            b.Cursor = Cursors.Hand;
            if (secondary)
            {
                b.BackColor = Color.White;
                b.ForeColor = Primary;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Primary;
            }
            else
            {
                b.BackColor = Primary;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = PrimaryDark;
            }
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Border;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            g.DefaultCellStyle.Font = Body;
            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#CCFBF1");
            g.DefaultCellStyle.SelectionForeColor = TextDark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Background;
            g.RowTemplate.Height = 34;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>Use this on dialog forms: sets font, background and styles buttons/grids inside.</summary>
        public static void Apply(Control root)
        {
            root.BackColor = Background;
            root.Font = Body;
            StyleChildren(root);
        }

        private static void StyleChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                var b = c as Button;
                if (b != null) StyleButton(b, (b.Tag as string) == "secondary");

                var g = c as DataGridView;
                if (g != null) StyleGrid(g);

                if (c.HasChildren) StyleChildren(c);
            }
        }

        public static Color StatusColor(string interpretation)
        {
            switch (interpretation)
            {
                case "Easy": return Good;
                case "Difficult": return Bad;
                default: return Warn;
            }
        }

        public static Panel StatCard(string caption, string value, Color accent)
        {
            var p = new Panel { Width = 210, Height = 90, BackColor = Color.White, Margin = new Padding(0, 0, 16, 0) };
            var stripe = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = accent };
            var v = new Label
            {
                Text = value, Font = new Font("Segoe UI", 22f, FontStyle.Bold), ForeColor = TextDark,
                AutoSize = true, Location = new Point(18, 8)
            };
            var c = new Label
            {
                Text = caption, Font = Small, ForeColor = Muted, AutoSize = true, Location = new Point(20, 58)
            };
            p.Controls.Add(v);
            p.Controls.Add(c);
            p.Controls.Add(stripe);
            return p;
        }

        public static TableLayoutPanel FormTable()
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(20, 16, 20, 8), AutoScroll = true };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return t;
        }

        public static void AddRow(TableLayoutPanel t, string label, Control c, int height = 36)
        {
            int r = t.RowCount;
            t.RowCount = r + 1;
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            t.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, r);
            c.Dock = DockStyle.Fill;
            c.Margin = new Padding(3, 4, 3, 4);
            t.Controls.Add(c, 1, r);
        }

        public static Panel ButtonBar(Button ok, Button cancel)
        {
            var bar = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(20, 10, 20, 10) };
            ok.Width = 140; cancel.Width = 110;
            cancel.Tag = "secondary";
            ok.Location = new Point(0, 10);
            cancel.Location = new Point(0, 10);
            bar.Resize += (s, e) =>
            {
                ok.Left = bar.Width - 20 - ok.Width;
                cancel.Left = ok.Left - 12 - cancel.Width;
            };
            bar.Controls.Add(ok);
            bar.Controls.Add(cancel);
            return bar;
        }
    }
}
