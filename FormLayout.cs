using System;
using System.Drawing;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    internal static class FormLayout
    {
        // Positive sizes are logical pixels. Negative sizes share remaining space by weight.
        private static int Scale(int value)
        {
            return (int)Math.Round(value * SystemFonts.MessageBoxFont.Height / 16.0);
        }

        private static TableLayoutPanel Table(bool vertical, (int size, Control control)[] cells)
        {
            var table = new TableLayoutPanel
            {
                Margin = Padding.Empty, Dock = DockStyle.Fill,
                ColumnCount = vertical ? 1 : cells.Length,
                RowCount = vertical ? cells.Length : 1
            };
            // The implicit AutoSize cross-axis otherwise retains designer widths/heights.
            if (vertical) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            else table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.SuspendLayout();
            for (int i = 0; i < cells.Length; i++)
            {
                int size = cells[i].size;
                var type = size < 0 ? SizeType.Percent : SizeType.Absolute;
                int units = size < 0 ? -size : Scale(size);
                if (vertical) table.RowStyles.Add(new RowStyle(type, units));
                else table.ColumnStyles.Add(new ColumnStyle(type, units));
                Control control = cells[i].control;
                if (control == null) continue;
                control.AutoSize = control is TextBox box && !box.Multiline;
                control.Dock = DockStyle.Fill;
                control.Margin = control is TableLayoutPanel ? Padding.Empty : new Padding(Scale(5), Scale(3), Scale(5), Scale(3));
                control.TabIndex = i;
                if (control is Label label)
                {
                    label.TextAlign = ContentAlignment.MiddleLeft;
                    label.AutoEllipsis = true;
                    label.UseMnemonic = false;
                }
                if (control is ComboBox combo) combo.DropDownStyle = ComboBoxStyle.DropDownList;
                table.Controls.Add(control, vertical ? 0 : i, vertical ? i : 0);
            }
            table.ResumeLayout();
            return table;
        }

        internal static TableLayoutPanel Line(params (int width, Control control)[] cells)
        {
            return Table(false, cells);
        }

        internal static TableLayoutPanel Field(Label caption, Control input)
        {
            return Table(true, new (int, Control)[] { (24, caption), (-1, input) });
        }

        internal static TableLayoutPanel Actions(params Button[] buttons)
        {
            var cells = new (int, Control)[buttons.Length + 1];
            for (int i = 0; i < buttons.Length; i++)
                cells[i] = (Math.Max(116, buttons[i].Text.Length * 8 + 36), buttons[i]);
            cells[buttons.Length] = (-1, null);
            return Line(cells);
        }

        internal static TableLayoutPanel Metrics(params Label[] labels)
        {
            var cells = new (int, Control)[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                var label = labels[i];
                label.BackColor = UiTheme.Surface;
                label.ForeColor = UiTheme.Ink;
                label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                label.Padding = new Padding(Scale(10), 0, 0, 0);
                cells[i] = (-1, label);
            }
            return Line(cells);
        }

        internal static void Page(ScrollableControl parent, params (int height, Control control)[] rows)
        {
            parent.SuspendLayout();
            var table = Table(true, rows);
            if (rows[0].control is Label title && title.Font.Size < 14F)
                title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            table.Padding = new Padding(Scale(15), Scale(10), Scale(15), Scale(15));
            if (parent is TabPage)
            {
                parent.Padding = Padding.Empty;
                parent.AutoScroll = true;
                table.MinimumSize = new Size(Scale(650), Scale(470));
            }
            parent.Controls.Add(table);
            parent.ResumeLayout(true);
        }

        internal static void Window(Form form, int width, int height, int minimumWidth, int minimumHeight)
        {
            Size area = Screen.FromControl(form).WorkingArea.Size;
            var frame = new Size(form.Width - form.ClientSize.Width, form.Height - form.ClientSize.Height);
            form.MinimumSize = new Size(Math.Min(area.Width, Scale(minimumWidth) + frame.Width),
                Math.Min(area.Height, Scale(minimumHeight) + frame.Height));
            form.ClientSize = new Size(Math.Min(Scale(width), area.Width - frame.Width),
                Math.Min(Scale(height), area.Height - frame.Height));
        }

        internal static void Dashboard(Form form, Panel sidebar, Label brand, TabControl tabs,
            Button[] buttons, Button logout)
        {
            Window(form, 1160, 700, 900, 520);
            sidebar.Width = Scale(202);
            sidebar.BackColor = UiTheme.Ink;
            sidebar.AutoScroll = true;
            brand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            brand.ForeColor = Color.White;
            brand.Padding = new Padding(Scale(8), 0, 0, 0);
            var rows = new (int, Control)[buttons.Length + 3];
            rows[0] = (60, brand);
            for (int i = 0; i < buttons.Length; i++)
            {
                var button = buttons[i];
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(Scale(8), 0, 0, 0);
                button.UseMnemonic = false;
                rows[i + 1] = (43, button);
            }
            rows[buttons.Length + 1] = (-1, null);
            rows[buttons.Length + 2] = (44, logout);
            var menu = Table(true, rows);
            menu.Padding = new Padding(Scale(6));
            menu.MinimumSize = new Size(0, Scale(116 + 43 * buttons.Length));
            sidebar.Controls.Add(menu);
            // Keep native Ctrl+Tab navigation, with the sidebar as the visible selector.
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(0, 1);
            tabs.SelectedIndexChanged += (s, e) =>
            {
                int i = tabs.SelectedIndex;
                UiTheme.SelectSidebarButton(i >= 0 && i < buttons.Length ? buttons[i] : null, buttons);
            };
        }

        internal static void SignIn(Form form, Panel artwork, Panel content, Label title, Label subtitle,
            Label error, CheckBox showPassword, Button submit, LinkLabel link, params Control[] fields)
        {
            Window(form, 940, 600, 460, fields.Length == 2 ? 410 : 500);
            form.StartPosition = FormStartPosition.CenterScreen;
            var rows = new (int, Control)[fields.Length + 6];
            rows[0] = (40, title);
            rows[1] = (32, subtitle);
            for (int i = 0; i < fields.Length; i++) rows[2 + i] = (61, fields[i]);
            rows[fields.Length + 2] = (30, showPassword);
            rows[fields.Length + 3] = (42, error);
            rows[fields.Length + 4] = (48, submit);
            rows[fields.Length + 5] = (36, link);
            var card = Table(true, rows);
            card.Dock = DockStyle.None;
            card.Height = Scale(228 + fields.Length * 61);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            title.TextAlign = subtitle.TextAlign = link.TextAlign = ContentAlignment.MiddleCenter;
            error.ForeColor = UiTheme.Danger;
            content.AutoScroll = true; // Only needed if the work area is smaller than the form minimum.
            content.Controls.Add(card);
            Action resize = () =>
            {
                artwork.Visible = form.ClientSize.Width >= Scale(780);
                content.AutoScrollPosition = Point.Empty;
                artwork.Width = Math.Min(form.ClientSize.Width * 2 / 5, Scale(450));
                int width = Math.Min(Scale(fields.Length == 2 ? 370 : 460), content.ClientSize.Width - Scale(38));
                card.SetBounds(Math.Max(0, (content.ClientSize.Width - width) / 2),
                    Math.Max(0, (content.ClientSize.Height - card.Height) / 2), Math.Max(1, width), card.Height);
            };
            form.ClientSizeChanged += (s, e) => resize();
            form.Load += (s, e) => resize();
            resize();
        }
    }
}
