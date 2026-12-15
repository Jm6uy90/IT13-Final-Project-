using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    // Mga colors ug message na gigamit sa tanang forms
    public static class Ui
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Dark = Color.FromArgb(30, 41, 59);
        public static readonly Color Good = Color.FromArgb(22, 163, 74);

        public static void UiOnly(string action)
        {
            MessageBox.Show(action + " - Done!", "Student Assessment System",
     MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
