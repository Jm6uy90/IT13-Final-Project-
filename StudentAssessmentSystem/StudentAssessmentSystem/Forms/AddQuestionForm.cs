using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class AddQuestionForm : Form
    {
        public QuestionInfo Result { get; private set; }

        private readonly string nextId;
        private readonly TextBox txtQuestion = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };
        private readonly ComboBox cboTopic = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
        private readonly ComboBox cboDifficulty = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboCognitive = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown numPoints = new NumericUpDown { Minimum = 1, Maximum = 20, Value = 1 };
        private readonly TextBox[] choices = new TextBox[4];
        private readonly RadioButton[] correct = new RadioButton[4];

        public AddQuestionForm(string nextId, IEnumerable<string> topics)
        {
            this.nextId = nextId;
            Text = "Add a question";
            ClientSize = new Size(580, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            foreach (var t in topics) cboTopic.Items.Add(t);
            cboDifficulty.Items.AddRange(new object[] { "Easy", "Average", "Difficult" });
            cboDifficulty.SelectedIndex = 1;
            cboCognitive.Items.AddRange(new object[] { "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create" });
            cboCognitive.SelectedIndex = 0;

            var t2 = Theme.FormTable();
            Theme.AddRow(t2, "Question", txtQuestion, 100);
            Theme.AddRow(t2, "Topic", cboTopic);
            Theme.AddRow(t2, "Difficulty", cboDifficulty);
            Theme.AddRow(t2, "Thinking level", cboCognitive);
            Theme.AddRow(t2, "Points", numPoints);
            Theme.AddRow(t2, "", new Label
            {
                Text = "Type the choices, then tick the circle beside the right answer.",
                ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleLeft
            }, 30);

            for (int i = 0; i < 4; i++)
            {
                var row = new Panel();
                choices[i] = new TextBox { Dock = DockStyle.Fill };
                correct[i] = new RadioButton { Dock = DockStyle.Left, Width = 28, Text = "" };
                row.Controls.Add(choices[i]);
                row.Controls.Add(correct[i]);
                Theme.AddRow(t2, "Choice " + (char)('A' + i), row);
            }

            var save = new Button { Text = "Save question" };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            save.Click += Save_Click;

            Controls.Add(t2);
            Controls.Add(Theme.ButtonBar(save, cancel));
            CancelButton = cancel;
            Theme.Apply(this);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (txtQuestion.Text.Trim() == "")
            {
                MessageBox.Show("Oops, please type the question first.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQuestion.Focus();
                return;
            }
            foreach (var c in choices)
            {
                if (c.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill in all four choices.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    c.Focus();
                    return;
                }
            }
            bool picked = false;
            foreach (var r in correct) if (r.Checked) picked = true;
            if (!picked)
            {
                MessageBox.Show("Please mark which choice is the correct answer.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Result = new QuestionInfo
            {
                Id = nextId,
                Topic = cboTopic.Text.Trim() == "" ? "General" : cboTopic.Text.Trim(),
                Difficulty = cboDifficulty.SelectedItem.ToString(),
                Cognitive = cboCognitive.SelectedItem.ToString(),
                Text = txtQuestion.Text.Trim(),
                Points = (int)numPoints.Value
            };
            DialogResult = DialogResult.OK;
        }
    }
}
