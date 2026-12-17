using System.Drawing;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    internal static class UiTheme
    {
        internal static readonly Color Ink = Color.FromArgb(15, 23, 42);
        internal static readonly Color Primary = Color.FromArgb(79, 70, 229);
        internal static readonly Color Background = Color.FromArgb(245, 247, 251);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Muted = Color.FromArgb(100, 116, 139);
        internal static readonly Color Border = Color.FromArgb(203, 213, 225);
        internal static readonly Color Danger = Color.FromArgb(220, 38, 38);

        internal static void Apply(Form form)
        {
            form.Font = new Font("Segoe UI", 9F);
            form.BackColor = Background;
            ApplyControls(form.Controls);
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is TabPage) control.BackColor = Background;
                if (control is Label)
                {
                    var label = (Label)control;
                    label.Font = new Font("Segoe UI", label.Font.Size >= 14 ? label.Font.Size : 9F,
                        label.Font.Bold || label.Font.Size >= 14 ? FontStyle.Bold : FontStyle.Regular);
                    if (label.ForeColor == SystemColors.ControlText || label.ForeColor == SystemColors.WindowText) label.ForeColor = Ink;
                    if (label is LinkLabel)
                    {
                        ((LinkLabel)label).LinkColor = Primary;
                        ((LinkLabel)label).ActiveLinkColor = Color.FromArgb(67, 56, 202);
                        ((LinkLabel)label).VisitedLinkColor = Primary;
                    }
                }
                else if (control is TextBox || control is RichTextBox)
                {
                    control.Font = new Font("Segoe UI", 10F);
                    control.BackColor = Surface;
                    if (control is TextBox) ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox)
                {
                    control.Font = new Font("Segoe UI", 10F);
                    control.BackColor = Surface;
                }
                else if (control is DataGridView) ApplyGrid((DataGridView)control);
                else if (control is Button) ApplyButton((Button)control);

                if (control.HasChildren) ApplyControls(control.Controls);
            }
        }

        internal static void ApplyButton(Button button)
        {
            string text = (button.Text ?? "").ToLowerInvariant();
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            var color = text.Contains("deactivate") || text.Contains("delete") ? Danger : Primary;
            button.BackColor = button.Enabled ? color : Border;
            button.EnabledChanged += (s, e) =>
            {
                if (!button.Enabled && button.BackColor == color) button.BackColor = Border;
                else if (button.Enabled && button.BackColor == Border) button.BackColor = color;
            };
            button.ForeColor = Surface;
        }

        internal static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Ink;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Surface;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ink;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Surface;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 34;
            grid.RowTemplate.MinimumHeight = 34;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 8, 4, 8);
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string header = column.HeaderText;
                column.MinimumWidth = header == "Discrimination" ? 126 : header == "Subject" ? 112 : 64;
                column.FillWeight = header == "Subject" ? 145 : 100;
                if (header == "Remarks" || header == "Subject" || header == "Course" || header == "Question")
                    column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                if (header == "Question" || header == "Choice" || header == "Email" || header == "Remarks")
                    column.FillWeight = 180;
                else if (header == "ID" || header == "Item" || header == "Key" || header == "Student ID")
                    column.FillWeight = 65;
            }
            grid.AllowUserToResizeRows = false;
        }

        internal static void StyleSidebarAppearance(Panel sidebar, params Button[] buttons)
        {
            sidebar.BackColor = Ink;
            foreach (Button button in buttons)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
                button.BackColor = Ink;
                button.ForeColor = Color.FromArgb(226, 232, 240);
                button.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                button.Cursor = Cursors.Hand;
            }
        }

        internal static void SelectSidebarButton(Button active, params Button[] buttons)
        {
            foreach (Button button in buttons) button.BackColor = button == active ? Primary : Ink;
        }
    }
}
