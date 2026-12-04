using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class QuestionBankView : BaseView
    {
        public QuestionBankView() : base("Question Bank")
        {
            DataGridView g = Ui.Grid(20, 60, 520, 520, "Question", "Topic", "Difficulty", "Points");
            g.Rows.Add("What is encapsulation?", "OOP", "Easy", "1");
            g.Rows.Add("Which sorting is O(n log n)?", "Sorting", "Average", "1");
            g.Rows.Add("What is polymorphism?", "OOP", "Difficult", "1");
            Controls.Add(g);

            Panel card = new Panel { Location = new Point(560, 60), Size = new Size(520, 520), BackColor = Color.White };
            card.Controls.Add(Ui.Lbl("Question Text (Multiple Choice)", 15, 12, true));
            TextBox q = Ui.Txt(15, 34, 485);
            q.Multiline = true; q.Height = 70;
            card.Controls.Add(q);

            card.Controls.Add(Ui.Lbl("Topic", 15, 115, true));
            card.Controls.Add(Ui.Txt(15, 137, 235));
            card.Controls.Add(Ui.Lbl("Points", 265, 115, true));
            card.Controls.Add(new NumericUpDown { Location = new Point(265, 137), Width = 235, Minimum = 1, Value = 1 });

            card.Controls.Add(Ui.Lbl("Difficulty", 15, 175, true));
            card.Controls.Add(Ui.Combo(15, 197, 235, "Easy", "Average", "Difficult"));
            card.Controls.Add(Ui.Lbl("Cognitive Level", 265, 175, true));
            card.Controls.Add(Ui.Combo(265, 197, 235, "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create"));

            card.Controls.Add(Ui.Lbl("Choices (select the correct answer)", 15, 240, true));
            string[] letters = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                RadioButton rb = new RadioButton { Text = letters[i], Location = new Point(15, 268 + i * 36), Width = 45, Checked = (i == 0) };
                card.Controls.Add(rb);
                card.Controls.Add(Ui.Txt(65, 266 + i * 36, 435));
            }

            card.Controls.Add(new CheckBox { Text = "Randomize choices", Location = new Point(15, 420), AutoSize = true });
            Button img = Ui.Btn("Add Image (optional)", Ui.Dark, 250, 415, 180);
            img.Click += (s, e) => Ui.UiOnly("Browse image");
            card.Controls.Add(img);

            Button save = Ui.Btn("Save Question", Ui.Good, 15, 465, 150);
            save.Click += (s, e) => Ui.UiOnly("Question saved");
            card.Controls.Add(save);
            card.Controls.Add(Ui.Btn("Delete", Ui.Bad, 175, 465, 100));
            Controls.Add(card);
        }
    }
}
