namespace StudentAssessmentSystem
{
    partial class TestCreationView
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
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lbl6 = new System.Windows.Forms.Label();
            this.numPassing = new System.Windows.Forms.NumericUpDown();
            this.lbl7 = new System.Windows.Forms.Label();
            this.numItems = new System.Windows.Forms.NumericUpDown();
            this.lbl8 = new System.Windows.Forms.Label();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lbl9 = new System.Windows.Forms.Label();
            this.txtInstructions = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Create Test / Assessment";
            this.lblTitle.Name = "lblTitle";
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.Location = new System.Drawing.Point(20, 60);
            this.pnlCard.Size = new System.Drawing.Size(920, 520);
            this.pnlCard.Name = "pnlCard";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(20, 20);
            this.lbl1.Text = "Test Title";
            this.lbl1.Name = "lbl1";
            //
            // txtTitle
            //
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitle.Location = new System.Drawing.Point(20, 42);
            this.txtTitle.Size = new System.Drawing.Size(480, 25);
            this.txtTitle.Name = "txtTitle";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(20, 80);
            this.lbl2.Text = "Description";
            this.lbl2.Name = "lbl2";
            //
            // txtDesc
            //
            this.txtDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesc.Location = new System.Drawing.Point(20, 102);
            this.txtDesc.Multiline = true;
            this.txtDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDesc.Size = new System.Drawing.Size(480, 60);
            this.txtDesc.Name = "txtDesc";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(20, 180);
            this.lbl3.Text = "Subject / Course";
            this.lbl3.Name = "lbl3";
            //
            // cboSubject
            //
            this.cboSubject.Items.AddRange(new object[] { "IC217 - Data Structures", "CCE105 - Data Structures 2" });
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSubject.Location = new System.Drawing.Point(20, 202);
            this.cboSubject.Size = new System.Drawing.Size(230, 25);
            this.cboSubject.SelectedIndex = 0;
            this.cboSubject.Name = "cboSubject";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(270, 180);
            this.lbl4.Text = "Test Type";
            this.lbl4.Name = "lbl4";
            //
            // cboType
            //
            this.cboType.Items.AddRange(new object[] { "Quiz", "Exam", "Diagnostic", "Practice" });
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboType.Location = new System.Drawing.Point(270, 202);
            this.cboType.Size = new System.Drawing.Size(230, 25);
            this.cboType.SelectedIndex = 0;
            this.cboType.Name = "cboType";
            //
            // lbl5
            //
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl5.Location = new System.Drawing.Point(20, 245);
            this.lbl5.Text = "Duration (minutes)";
            this.lbl5.Name = "lbl5";
            //
            // numDuration
            //
            this.numDuration.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numDuration.Location = new System.Drawing.Point(20, 267);
            this.numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numDuration.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numDuration.Size = new System.Drawing.Size(230, 25);
            this.numDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.numDuration.Name = "numDuration";
            //
            // lbl6
            //
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl6.Location = new System.Drawing.Point(270, 245);
            this.lbl6.Text = "Passing Score (%)";
            this.lbl6.Name = "lbl6";
            //
            // numPassing
            //
            this.numPassing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPassing.Location = new System.Drawing.Point(270, 267);
            this.numPassing.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numPassing.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPassing.Size = new System.Drawing.Size(230, 25);
            this.numPassing.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.numPassing.Name = "numPassing";
            //
            // lbl7
            //
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl7.Location = new System.Drawing.Point(20, 310);
            this.lbl7.Text = "Number of Items";
            this.lbl7.Name = "lbl7";
            //
            // numItems
            //
            this.numItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numItems.Location = new System.Drawing.Point(20, 332);
            this.numItems.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numItems.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numItems.Size = new System.Drawing.Size(230, 25);
            this.numItems.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numItems.Name = "numItems";
            //
            // lbl8
            //
            this.lbl8.AutoSize = true;
            this.lbl8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl8.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl8.Location = new System.Drawing.Point(270, 310);
            this.lbl8.Text = "Total Points";
            this.lbl8.Name = "lbl8";
            //
            // numPoints
            //
            this.numPoints.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPoints.Location = new System.Drawing.Point(270, 332);
            this.numPoints.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numPoints.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPoints.Size = new System.Drawing.Size(230, 25);
            this.numPoints.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numPoints.Name = "numPoints";
            //
            // lbl9
            //
            this.lbl9.AutoSize = true;
            this.lbl9.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl9.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl9.Location = new System.Drawing.Point(520, 20);
            this.lbl9.Text = "Instructions";
            this.lbl9.Name = "lbl9";
            //
            // txtInstructions
            //
            this.txtInstructions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInstructions.Location = new System.Drawing.Point(520, 42);
            this.txtInstructions.Multiline = true;
            this.txtInstructions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInstructions.Size = new System.Drawing.Size(380, 160);
            this.txtInstructions.Name = "txtInstructions";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.Location = new System.Drawing.Point(20, 400);
            this.btnSave.Size = new System.Drawing.Size(140, 34);
            this.btnSave.Text = "Save Test";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Name = "btnSave";
            //
            // btnClear
            //
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnClear.Location = new System.Drawing.Point(170, 400);
            this.btnClear.Size = new System.Drawing.Size(100, 34);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.btnClear.Name = "btnClear";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlCard);
            this.pnlCard.Controls.Add(this.lbl1);
            this.pnlCard.Controls.Add(this.txtTitle);
            this.pnlCard.Controls.Add(this.lbl2);
            this.pnlCard.Controls.Add(this.txtDesc);
            this.pnlCard.Controls.Add(this.lbl3);
            this.pnlCard.Controls.Add(this.cboSubject);
            this.pnlCard.Controls.Add(this.lbl4);
            this.pnlCard.Controls.Add(this.cboType);
            this.pnlCard.Controls.Add(this.lbl5);
            this.pnlCard.Controls.Add(this.numDuration);
            this.pnlCard.Controls.Add(this.lbl6);
            this.pnlCard.Controls.Add(this.numPassing);
            this.pnlCard.Controls.Add(this.lbl7);
            this.pnlCard.Controls.Add(this.numItems);
            this.pnlCard.Controls.Add(this.lbl8);
            this.pnlCard.Controls.Add(this.numPoints);
            this.pnlCard.Controls.Add(this.lbl9);
            this.pnlCard.Controls.Add(this.txtInstructions);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.btnClear);
            //
            // TestCreationView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "TestCreationView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.NumericUpDown numPassing;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.NumericUpDown numItems;
        private System.Windows.Forms.Label lbl8;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lbl9;
        private System.Windows.Forms.TextBox txtInstructions;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
    }
}
