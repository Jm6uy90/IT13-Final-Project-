using System;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnDashboard opens tabDashboard, and so on
            tbcStudent.SelectedTab = tbcStudent.TabPages["tab" + ((Button)sender).Name.Substring(3)];
        }
    }
}
