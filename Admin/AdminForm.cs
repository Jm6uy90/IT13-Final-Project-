using System;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void SidebarButton_Click(object sender, EventArgs e)
        {
            // btnDashboard opens tabDashboard, and so on
            tbcAdmin.SelectedTab = tbcAdmin.TabPages["tab" + ((Button)sender).Name.Substring(3)];
        }
    }
}
