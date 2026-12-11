using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    /// <summary>Every page has a big title, a friendly subtitle, and a Body panel to put controls in.</summary>
    public class BasePage : UserControl
    {
        protected Panel Body;

        public BasePage(string title, string subtitle)
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            Font = Theme.Body;

            var header = new Panel { Dock = DockStyle.Top, Height = 84 };
            header.Controls.Add(new Label
            {
                Text = title, Font = Theme.Title, ForeColor = Theme.TextDark,
                AutoSize = true, Location = new Point(24, 12)
            });
            header.Controls.Add(new Label
            {
                Text = subtitle, Font = Theme.Body, ForeColor = Theme.Muted,
                AutoSize = true, Location = new Point(27, 52)
            });

            Body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 4, 24, 24) };

            // Fill goes in first, Top second, so docking works out correctly.
            Controls.Add(Body);
            Controls.Add(header);
        }
    }
}
