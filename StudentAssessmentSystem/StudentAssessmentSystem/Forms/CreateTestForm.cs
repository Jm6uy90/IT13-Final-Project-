using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentAssessmentSystem
{
    public class CreateTestForm : Form
    {
        public TestInfo Result { get; private set; }

        private readonly TextBox txtTitle = new TextBox();
        private readonly ComboBox cboSubject = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
        private readonly ComboBox cboType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DateTimePicker dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly NumericUpDown numDuration = new NumericUpDown { Minimum = 5, Maximum = 300, Value = 30 };
        private readonly NumericUpDown numPassing = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 75 };
        private readonly NumericUpDown numItems = new NumericUpDown { Minimum = 1, Maximum = 200, Value = 20 };
        private readonly TextBox txtInstructions = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };
        private readonly CheckBox chkRandQ = new CheckBox { Text = "Randomize questions", Checked = true };
        private readonly CheckBox chkRandC = new CheckBox { Text = "Randomize choices", Checked = true };
        private readonly CheckBox chkShow = new CheckBox { Text = "Show correct answers after submitting" };
        private readonly CheckBox chkReview = new CheckBox { Text = "Allow students to review", Checked = true };

        public CreateTestForm()
        {
            Text = "Create a new test";
            ClientSize = new Size(560, 640);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            foreach (var t in SampleDataLoader.Tests())
                if (!cboSubject.Items.Contains(t.Subject)) cboSubject.Items.Add(t.Subject);
            cboType.Items.AddRange(new object[] { "Quiz", "Exam", "Diagnostic", "Practice" });
            cboType.SelectedIndex = 0;
            txtInstructions.Text = "Read each question carefully and choose the best answer.";

            var t2 = Theme.FormTable();
            Theme.AddRow(t2, "Test title", txtTitle);
            Theme.AddRow(t2, "Subject", cboSubject);
            Theme.AddRow(t2, "Type", cboType);
            Theme.AddRow(t2, "Date", dtpDate);
            Theme.AddRow(t2, "Time limit (minutes)", numDuration);
            Theme.AddRow(t2, "Passing score (%)", numPassing);
            Theme.AddRow(t2, "Number of items", numItems);
            Theme.AddRow(t2, "Instructions", txtInstructions, 90);
            Theme.AddRow(t2, "Settings", chkRandQ);
            Theme.AddRow(t2, "", chkRandC);
            Theme.AddRow(t2, "", chkShow);
            Theme.AddRow(t2, "", chkReview);

            var save = new Button { Text = "Save test" };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            save.Click += Save_Click;

            Controls.Add(t2);
            Controls.Add(Theme.ButtonBar(save, cancel));
            AcceptButton = save;
            CancelButton = cancel;
            Theme.Apply(this);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Oops, please give your test a title first.", "Almost there", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitle.Focus();
                return;
            }

            Result = new TestInfo
            {
                Title = txtTitle.Text.Trim(),
                Subject = cboSubject.Text.Trim() == "" ? "General" : cboSubject.Text.Trim(),
                Type = cboType.SelectedItem.ToString(),
                Date = dtpDate.Value.ToString("yyyy-MM-dd"),
                Duration = (int)numDuration.Value,
                Items = (int)numItems.Value,
                PassingScore = (int)numPassing.Value
            };
            DialogResult = DialogResult.OK;
        }
    }
}
