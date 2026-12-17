using System;
using System.Linq;
using System.Windows.Forms;
using static Student_Assessment_System_with_Item_Analysis.FormLayout;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class Question : Form
    {
        private readonly string teacherUsername;

        public Question() : this(null)
        {
        }

        public Question(string teacherUsername)
        {
            InitializeComponent();
            UiTheme.Apply(this);
            this.teacherUsername = teacherUsername;
            Text = "Add question";
            StartPosition = FormStartPosition.CenterParent;
            Window(this, 760, 610, 560, 520);
            btnDeleteQuestion.Text = "Clear";
            Page(panel1, (52, lblQuestionBankHeader),
                (62, Line((-2, Field(lblSubject, cmbSubject)), (-2, Field(lblTopic, txtTopic)), (-1, Field(lblPoints, numPoints)))),
                (62, Line((-2, Field(lblDifficulty, cmbDifficulty)), (-2, Field(lblCognitive, cmbCognitive)), (-1, Field(lblCorrect, cmbCorrect)))),
                (-1, Field(lblQuestion, richTextBox1)),
                (62, Line((-1, Field(lblChoiceA, txtChoiceA)), (-1, Field(lblChoiceB, textBox1)))),
                (62, Line((-1, Field(lblChoiceC, textBox2)), (-1, Field(label1, textBox3)))),
                (48, Line((-1, null), (120, btnDeleteQuestion), (120, btnSaveQuestion))));
            btnSaveQuestion.Click += SaveQuestion_Click;
            btnDeleteQuestion.Click += DeleteQuestion_Click;
            numPoints.Minimum = 1;
            numPoints.Value = 1;
            cmbDifficulty.Items.AddRange(new object[] { "Easy", "Average", "Difficult" });
            cmbCognitive.Items.AddRange(new object[] { "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create" });
            cmbDifficulty.SelectedItem = "Average";
            cmbCognitive.SelectedItem = "Understand";
            try
            {
                var subjects = string.IsNullOrWhiteSpace(teacherUsername)
                    ? AppData.GetSubjects() : AppData.GetTeacherSubjects(teacherUsername);
                cmbSubject.Items.Clear();
                foreach (System.Data.DataRow row in subjects.Rows)
                    if (Convert.ToString(row["status"]) == "Active") cmbSubject.Items.Add(Convert.ToString(row["name"]));
                if (cmbSubject.Items.Count > 0) cmbSubject.SelectedIndex = 0;
                else
                {
                    btnSaveQuestion.Enabled = false;
                    lblQuestionBankHeader.Text = "No active subject assignment found";
                }
            }
            catch (Exception)
            {
                btnSaveQuestion.Enabled = false;
                lblQuestionBankHeader.Text = "Could not load subjects. Check the database connection.";
                lblQuestionBankHeader.ForeColor = UiTheme.Danger;
            }
            if (cmbCorrect.Items.Count > 0) cmbCorrect.SelectedIndex = 0;
        }

        private void SaveQuestion_Click(object sender, EventArgs e)
        {
            string[] choices = { txtChoiceA.Text, textBox1.Text, textBox2.Text, textBox3.Text };
            if (cmbSubject.SelectedIndex < 0 || string.IsNullOrWhiteSpace(txtTopic.Text) ||
                string.IsNullOrWhiteSpace(richTextBox1.Text) || choices.Any(string.IsNullOrWhiteSpace) ||
                cmbCorrect.SelectedIndex < 0 || cmbDifficulty.SelectedIndex < 0 || cmbCognitive.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Select a subject and correct answer, and complete the topic, question, and all four choices.",
                    "Incomplete question", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AssessmentWorkspace.AddQuestion(teacherUsername, cmbSubject.Text.Trim(), txtTopic.Text.Trim(), decimal.ToInt32(numPoints.Value),
                    richTextBox1.Text.Trim(), choices.Select(choice => choice.Trim()).ToArray(), cmbCorrect.SelectedIndex,
                    cmbDifficulty.Text, cmbCognitive.Text);
            }
            catch (Exception ex)
            {
                lblQuestionBankHeader.Text = "Question could not be saved: " + ex.Message;
                lblQuestionBankHeader.ForeColor = UiTheme.Danger;
                return;
            }

            MessageBox.Show(this, "Question added to the question bank.", "Question saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearQuestionForm();
            DialogResult = DialogResult.OK;
        }

        private void DeleteQuestion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Clear the question currently entered in this form?", "Clear question",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            ClearQuestionForm();
        }

        private void ClearQuestionForm()
        {
            txtTopic.Clear();
            richTextBox1.Clear();
            txtChoiceA.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            numPoints.Value = 1;
            if (cmbSubject.Items.Count > 0) cmbSubject.SelectedIndex = 0;
            if (cmbCorrect.Items.Count > 0) cmbCorrect.SelectedIndex = 0;
            txtTopic.Focus();
        }

    }
}
