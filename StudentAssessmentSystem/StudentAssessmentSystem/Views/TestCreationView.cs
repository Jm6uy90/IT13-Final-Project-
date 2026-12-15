using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class TestCreationView : BaseView
    {
        public TestCreationView() : base("Create Test / Assessment")
        {
            Panel card = new Panel { Location = new Point(20, 60), Size = new Size(1060, 520), BackColor = Color.White };

            card.Controls.Add(Ui.Lbl("Test Title", 20, 20, true));
            card.Controls.Add(Ui.Txt(20, 42, 480));
            card.Controls.Add(Ui.Lbl("Description", 20, 80, true));
            TextBox desc = Ui.Txt(20, 102, 480);
            desc.Multiline = true; desc.Height = 60;
            card.Controls.Add(desc);

            card.Controls.Add(Ui.Lbl("Subject / Course", 20, 180, true));
            card.Controls.Add(Ui.Combo(20, 202, 230, "IC217 - Data Structures", "CCE105 - Data Structures 2"));
            card.Controls.Add(Ui.Lbl("Test Type", 270, 180, true));
            card.Controls.Add(Ui.Combo(270, 202, 230, "Quiz", "Exam", "Diagnostic", "Practice"));

            card.Controls.Add(Ui.Lbl("Duration (minutes)", 20, 245, true));
            NumericUpDown dur = new NumericUpDown { Location = new Point(20, 267), Width = 230, Minimum = 5, Maximum = 300, Value = 60 };
            card.Controls.Add(dur);
            card.Controls.Add(Ui.Lbl("Passing Score (%)", 270, 245, true));
            NumericUpDown pass = new NumericUpDown { Location = new Point(270, 267), Width = 230, Minimum = 1, Maximum = 100, Value = 60 };
            card.Controls.Add(pass);

            card.Controls.Add(Ui.Lbl("Number of Items", 20, 310, true));
            NumericUpDown items = new NumericUpDown { Location = new Point(20, 332), Width = 230, Minimum = 1, Maximum = 200, Value = 20 };
            card.Controls.Add(items);
            card.Controls.Add(Ui.Lbl("Total Points", 270, 310, true));
            NumericUpDown pts = new NumericUpDown { Location = new Point(270, 332), Width = 230, Minimum = 1, Maximum = 500, Value = 20 };
            card.Controls.Add(pts);

            card.Controls.Add(Ui.Lbl("Instructions", 540, 20, true));
            TextBox ins = Ui.Txt(540, 42, 490);
            ins.Multiline = true; ins.Height = 160;
            card.Controls.Add(ins);

            Button save = Ui.Btn("Save Test", Ui.Good, 20, 400, 140);
            Button clear = Ui.Btn("Clear", Ui.Warn, 170, 400, 100);
            save.Click += (s, e) => Ui.UiOnly("Test saved");
            card.Controls.Add(save);
            card.Controls.Add(clear);
            Controls.Add(card);
        }
    }
}
