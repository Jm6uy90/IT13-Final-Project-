using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class TestAdminView : BaseView
    {
        public TestAdminView() : base("Test Administration")
        {
            Panel card = new Panel { Location = new Point(20, 60), Size = new Size(1060, 500), BackColor = Color.White };

            card.Controls.Add(Ui.Lbl("Select Test", 20, 20, true));
            card.Controls.Add(Ui.Combo(20, 42, 350, "Midterm Exam - Data Structures", "Quiz 3 - Programming 2"));

            card.Controls.Add(Ui.Lbl("Assign to Section(s)", 20, 90, true));
            CheckedListBox sections = new CheckedListBox { Location = new Point(20, 112), Size = new Size(350, 130), CheckOnClick = true };
            sections.Items.AddRange(new object[] { "BSCpE 2A", "BSCpE 2B", "BSIT 2A", "BSIT 2B" });
            card.Controls.Add(sections);

            card.Controls.Add(Ui.Lbl("Schedule", 20, 260, true));
            card.Controls.Add(new DateTimePicker { Location = new Point(20, 282), Width = 350, Format = DateTimePickerFormat.Long });

            card.Controls.Add(Ui.Lbl("Test Settings", 430, 20, true));
            string[] opts = { "Randomize questions", "Randomize choices", "Show correct answers after submission", "Allow review of answers", "Auto-submit when time expires" };
            for (int i = 0; i < opts.Length; i++)
                card.Controls.Add(new CheckBox { Text = opts[i], Location = new Point(430, 50 + i * 34), AutoSize = true, Font = new Font("Segoe UI", 10) });

            Button assign = Ui.Btn("Assign & Publish", Ui.Good, 20, 350, 170);
            assign.Click += (s, e) => Ui.UiOnly("Test assigned to selected sections");
            card.Controls.Add(assign);
            Controls.Add(card);
        }
    }
}
