using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Assessment_System_with_Item_Analysis
{
    public partial class FrmAdmindashboard : Form
    {

        public FrmAdmindashboard()
        {
            InitializeComponent();

             LoadUserControl(new UserManagement());

        }


        private void LoadUserControl(UserControl uc)
        {
           
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UserManagement());
        }

        private void FrmAdmindashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
