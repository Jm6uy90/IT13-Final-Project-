using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class QuestionBankView : UserControl
    {
        public QuestionBankView()
        {
            InitializeComponent();
            gridQuestions.Rows.Add("What is encapsulation?", "OOP", "Easy", "1");
            gridQuestions.Rows.Add("Which sorting is O(n log n)?", "Sorting", "Average", "1");
            gridQuestions.Rows.Add("What is polymorphism?", "OOP", "Difficult", "1");
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
            dlg.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtQuestion.Text == "")
            {
                MessageBox.Show("Please enter the question.");
                return;
            }
            gridQuestions.Rows.Add(txtQuestion.Text, txtTopic.Text, cboDifficulty.Text, numPoints.Value.ToString());
            txtQuestion.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridQuestions.CurrentRow != null) gridQuestions.Rows.Remove(gridQuestions.CurrentRow);
        }
    }
}
