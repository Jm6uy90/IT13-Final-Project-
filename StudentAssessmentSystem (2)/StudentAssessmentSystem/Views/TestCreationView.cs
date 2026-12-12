using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class TestCreationView : UserControl
    {
        public TestCreationView()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Please enter a test title.");
                return;
            }
            Ui.UiOnly("Test saved: " + txtTitle.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtDesc.Clear();
            txtInstructions.Clear();
        }
    }
}
