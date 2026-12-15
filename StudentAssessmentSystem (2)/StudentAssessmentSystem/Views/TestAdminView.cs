using System;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public partial class TestAdminView : UserControl
    {
        public TestAdminView()
        {
            InitializeComponent();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (clbSections.CheckedItems.Count == 0)
            {
                MessageBox.Show("Select at least one section.");
                return;
            }
            Ui.UiOnly("Test assigned to " + clbSections.CheckedItems.Count + " section(s).");
        }
    }
}
