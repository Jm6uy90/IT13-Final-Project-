namespace StudentAssessmentSystem
{
    partial class TestAdminView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lbl1 = new System.Windows.Forms.Label();
            this.cboTest = new System.Windows.Forms.ComboBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.clbSections = new System.Windows.Forms.CheckedListBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.dtpSchedule = new System.Windows.Forms.DateTimePicker();
            this.lbl4 = new System.Windows.Forms.Label();
            this.chk1 = new System.Windows.Forms.CheckBox();
            this.chk2 = new System.Windows.Forms.CheckBox();
            this.chk3 = new System.Windows.Forms.CheckBox();
            this.chk4 = new System.Windows.Forms.CheckBox();
            this.chk5 = new System.Windows.Forms.CheckBox();
            this.btnAssign = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Test Administration";
            this.lblTitle.Name = "lblTitle";
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.Location = new System.Drawing.Point(20, 60);
            this.pnlCard.Size = new System.Drawing.Size(920, 500);
            this.pnlCard.Name = "pnlCard";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(20, 20);
            this.lbl1.Text = "Select Test";
            this.lbl1.Name = "lbl1";
            //
            // cboTest
            //
            this.cboTest.Items.AddRange(new object[] { "Midterm Exam - Data Structures", "Quiz 3 - Programming 2" });
            this.cboTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTest.Location = new System.Drawing.Point(20, 42);
            this.cboTest.Size = new System.Drawing.Size(350, 25);
            this.cboTest.SelectedIndex = 0;
            this.cboTest.Name = "cboTest";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(20, 90);
            this.lbl2.Text = "Assign to Section(s)";
            this.lbl2.Name = "lbl2";
            //
            // clbSections
            //
            this.clbSections.Items.AddRange(new object[] { "BSCpE 2A", "BSCpE 2B", "BSIT 2A", "BSIT 2B" });
            this.clbSections.CheckOnClick = true;
            this.clbSections.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbSections.Location = new System.Drawing.Point(20, 112);
            this.clbSections.Size = new System.Drawing.Size(350, 130);
            this.clbSections.Name = "clbSections";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(20, 260);
            this.lbl3.Text = "Schedule";
            this.lbl3.Name = "lbl3";
            //
            // dtpSchedule
            //
            this.dtpSchedule.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpSchedule.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpSchedule.Location = new System.Drawing.Point(20, 282);
            this.dtpSchedule.Size = new System.Drawing.Size(350, 25);
            this.dtpSchedule.Name = "dtpSchedule";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(430, 20);
            this.lbl4.Text = "Test Settings";
            this.lbl4.Name = "lbl4";
            //
            // chk1
            //
            this.chk1.AutoSize = true;
            this.chk1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk1.Location = new System.Drawing.Point(430, 50);
            this.chk1.Text = "Randomize questions";
            this.chk1.UseVisualStyleBackColor = true;
            this.chk1.Name = "chk1";
            //
            // chk2
            //
            this.chk2.AutoSize = true;
            this.chk2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk2.Location = new System.Drawing.Point(430, 84);
            this.chk2.Text = "Randomize choices";
            this.chk2.UseVisualStyleBackColor = true;
            this.chk2.Name = "chk2";
            //
            // chk3
            //
            this.chk3.AutoSize = true;
            this.chk3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk3.Location = new System.Drawing.Point(430, 118);
            this.chk3.Text = "Show correct answers after submission";
            this.chk3.UseVisualStyleBackColor = true;
            this.chk3.Name = "chk3";
            //
            // chk4
            //
            this.chk4.AutoSize = true;
            this.chk4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk4.Location = new System.Drawing.Point(430, 152);
            this.chk4.Text = "Allow review of answers";
            this.chk4.UseVisualStyleBackColor = true;
            this.chk4.Name = "chk4";
            //
            // chk5
            //
            this.chk5.AutoSize = true;
            this.chk5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk5.Location = new System.Drawing.Point(430, 186);
            this.chk5.Text = "Auto-submit when time expires";
            this.chk5.UseVisualStyleBackColor = true;
            this.chk5.Name = "chk5";
            //
            // btnAssign
            //
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssign.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAssign.Location = new System.Drawing.Point(20, 350);
            this.btnAssign.Size = new System.Drawing.Size(170, 34);
            this.btnAssign.Text = "Assign & Publish";
            this.btnAssign.UseVisualStyleBackColor = false;
            this.btnAssign.FlatAppearance.BorderSize = 0;
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
            this.btnAssign.Name = "btnAssign";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlCard);
            this.pnlCard.Controls.Add(this.lbl1);
            this.pnlCard.Controls.Add(this.cboTest);
            this.pnlCard.Controls.Add(this.lbl2);
            this.pnlCard.Controls.Add(this.clbSections);
            this.pnlCard.Controls.Add(this.lbl3);
            this.pnlCard.Controls.Add(this.dtpSchedule);
            this.pnlCard.Controls.Add(this.lbl4);
            this.pnlCard.Controls.Add(this.chk1);
            this.pnlCard.Controls.Add(this.chk2);
            this.pnlCard.Controls.Add(this.chk3);
            this.pnlCard.Controls.Add(this.chk4);
            this.pnlCard.Controls.Add(this.chk5);
            this.pnlCard.Controls.Add(this.btnAssign);
            //
            // TestAdminView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "TestAdminView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.ComboBox cboTest;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.CheckedListBox clbSections;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.DateTimePicker dtpSchedule;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.CheckBox chk1;
        private System.Windows.Forms.CheckBox chk2;
        private System.Windows.Forms.CheckBox chk3;
        private System.Windows.Forms.CheckBox chk4;
        private System.Windows.Forms.CheckBox chk5;
        private System.Windows.Forms.Button btnAssign;
    }
}
