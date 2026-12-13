using System;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnReports opens tabReports, and so on
            tbcTeacher.SelectedTab = tbcTeacher.TabPages["tab" + ((Button)sender).Name.Substring(3)];
        }
    }
}
