namespace StudentAssessmentSystem
{
    partial class QuestionBankView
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
            this.gridQuestions = new System.Windows.Forms.DataGridView();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtTopic = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cboDifficulty = new System.Windows.Forms.ComboBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.cboCognitive = new System.Windows.Forms.ComboBox();
            this.lbl6 = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.txtChoiceA = new System.Windows.Forms.TextBox();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.txtChoiceB = new System.Windows.Forms.TextBox();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.txtChoiceC = new System.Windows.Forms.TextBox();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.txtChoiceD = new System.Windows.Forms.TextBox();
            this.chkRandomize = new System.Windows.Forms.CheckBox();
            this.btnImage = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Question Bank";
            this.lblTitle.Name = "lblTitle";
            //
            // gridQuestions
            //
            this.gridQuestions_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridQuestions_c0.HeaderText = "Question";
            this.gridQuestions_c0.Name = "gridQuestions_c0";
            this.gridQuestions_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridQuestions_c1.HeaderText = "Topic";
            this.gridQuestions_c1.Name = "gridQuestions_c1";
            this.gridQuestions_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridQuestions_c2.HeaderText = "Difficulty";
            this.gridQuestions_c2.Name = "gridQuestions_c2";
            this.gridQuestions_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridQuestions_c3.HeaderText = "Points";
            this.gridQuestions_c3.Name = "gridQuestions_c3";
            this.gridQuestions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridQuestions_c0, this.gridQuestions_c1, this.gridQuestions_c2, this.gridQuestions_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridQuestions = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridQuestions.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridQuestions.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridQuestions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridQuestions.ColumnHeadersDefaultCellStyle = hs_gridQuestions;
            this.gridQuestions.AllowUserToAddRows = false;
            this.gridQuestions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridQuestions.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridQuestions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridQuestions.EnableHeadersVisualStyles = false;
            this.gridQuestions.Location = new System.Drawing.Point(20, 60);
            this.gridQuestions.ReadOnly = true;
            this.gridQuestions.RowHeadersVisible = false;
            this.gridQuestions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridQuestions.Size = new System.Drawing.Size(440, 520);
            this.gridQuestions.Name = "gridQuestions";
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.Location = new System.Drawing.Point(480, 60);
            this.pnlCard.Size = new System.Drawing.Size(460, 520);
            this.pnlCard.Name = "pnlCard";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(15, 12);
            this.lbl1.Text = "Question Text (Multiple Choice)";
            this.lbl1.Name = "lbl1";
            //
            // txtQuestion
            //
            this.txtQuestion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestion.Location = new System.Drawing.Point(15, 34);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQuestion.Size = new System.Drawing.Size(425, 70);
            this.txtQuestion.Name = "txtQuestion";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(15, 115);
            this.lbl2.Text = "Topic";
            this.lbl2.Name = "lbl2";
            //
            // txtTopic
            //
            this.txtTopic.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTopic.Location = new System.Drawing.Point(15, 137);
            this.txtTopic.Size = new System.Drawing.Size(205, 25);
            this.txtTopic.Name = "txtTopic";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(235, 115);
            this.lbl3.Text = "Points";
            this.lbl3.Name = "lbl3";
            //
            // numPoints
            //
            this.numPoints.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPoints.Location = new System.Drawing.Point(235, 137);
            this.numPoints.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numPoints.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPoints.Size = new System.Drawing.Size(205, 25);
            this.numPoints.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPoints.Name = "numPoints";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(15, 175);
            this.lbl4.Text = "Difficulty";
            this.lbl4.Name = "lbl4";
            //
            // cboDifficulty
            //
            this.cboDifficulty.Items.AddRange(new object[] { "Easy", "Average", "Difficult" });
            this.cboDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDifficulty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDifficulty.Location = new System.Drawing.Point(15, 197);
            this.cboDifficulty.Size = new System.Drawing.Size(205, 25);
            this.cboDifficulty.SelectedIndex = 0;
            this.cboDifficulty.Name = "cboDifficulty";
            //
            // lbl5
            //
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl5.Location = new System.Drawing.Point(235, 175);
            this.lbl5.Text = "Cognitive Level";
            this.lbl5.Name = "lbl5";
            //
            // cboCognitive
            //
            this.cboCognitive.Items.AddRange(new object[] { "Remember", "Understand", "Apply", "Analyze", "Evaluate", "Create" });
            this.cboCognitive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCognitive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCognitive.Location = new System.Drawing.Point(235, 197);
            this.cboCognitive.Size = new System.Drawing.Size(205, 25);
            this.cboCognitive.SelectedIndex = 0;
            this.cboCognitive.Name = "cboCognitive";
            //
            // lbl6
            //
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl6.Location = new System.Drawing.Point(15, 240);
            this.lbl6.Text = "Choices (select the correct answer)";
            this.lbl6.Name = "lbl6";
            //
            // rbA
            //
            this.rbA.AutoSize = true;
            this.rbA.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbA.Location = new System.Drawing.Point(15, 270);
            this.rbA.Text = "A";
            this.rbA.UseVisualStyleBackColor = true;
            this.rbA.Checked = true;
            this.rbA.Name = "rbA";
            //
            // txtChoiceA
            //
            this.txtChoiceA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChoiceA.Location = new System.Drawing.Point(65, 266);
            this.txtChoiceA.Size = new System.Drawing.Size(375, 25);
            this.txtChoiceA.Name = "txtChoiceA";
            //
            // rbB
            //
            this.rbB.AutoSize = true;
            this.rbB.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbB.Location = new System.Drawing.Point(15, 306);
            this.rbB.Text = "B";
            this.rbB.UseVisualStyleBackColor = true;
            this.rbB.Name = "rbB";
            //
            // txtChoiceB
            //
            this.txtChoiceB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChoiceB.Location = new System.Drawing.Point(65, 302);
            this.txtChoiceB.Size = new System.Drawing.Size(375, 25);
            this.txtChoiceB.Name = "txtChoiceB";
            //
            // rbC
            //
            this.rbC.AutoSize = true;
            this.rbC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbC.Location = new System.Drawing.Point(15, 342);
            this.rbC.Text = "C";
            this.rbC.UseVisualStyleBackColor = true;
            this.rbC.Name = "rbC";
            //
            // txtChoiceC
            //
            this.txtChoiceC.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChoiceC.Location = new System.Drawing.Point(65, 338);
            this.txtChoiceC.Size = new System.Drawing.Size(375, 25);
            this.txtChoiceC.Name = "txtChoiceC";
            //
            // rbD
            //
            this.rbD.AutoSize = true;
            this.rbD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbD.Location = new System.Drawing.Point(15, 378);
            this.rbD.Text = "D";
            this.rbD.UseVisualStyleBackColor = true;
            this.rbD.Name = "rbD";
            //
            // txtChoiceD
            //
            this.txtChoiceD.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChoiceD.Location = new System.Drawing.Point(65, 374);
            this.txtChoiceD.Size = new System.Drawing.Size(375, 25);
            this.txtChoiceD.Name = "txtChoiceD";
            //
            // chkRandomize
            //
            this.chkRandomize.AutoSize = true;
            this.chkRandomize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRandomize.Location = new System.Drawing.Point(15, 423);
            this.chkRandomize.Text = "Randomize choices";
            this.chkRandomize.UseVisualStyleBackColor = true;
            this.chkRandomize.Name = "chkRandomize";
            //
            // btnImage
            //
            this.btnImage.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImage.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnImage.Location = new System.Drawing.Point(230, 416);
            this.btnImage.Size = new System.Drawing.Size(180, 34);
            this.btnImage.Text = "Add Image (optional)";
            this.btnImage.UseVisualStyleBackColor = false;
            this.btnImage.FlatAppearance.BorderSize = 0;
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            this.btnImage.Name = "btnImage";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.Location = new System.Drawing.Point(15, 465);
            this.btnSave.Size = new System.Drawing.Size(150, 34);
            this.btnSave.Text = "Save Question";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Name = "btnSave";
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDelete.Location = new System.Drawing.Point(175, 465);
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Name = "btnDelete";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gridQuestions);
            this.Controls.Add(this.pnlCard);
            this.pnlCard.Controls.Add(this.lbl1);
            this.pnlCard.Controls.Add(this.txtQuestion);
            this.pnlCard.Controls.Add(this.lbl2);
            this.pnlCard.Controls.Add(this.txtTopic);
            this.pnlCard.Controls.Add(this.lbl3);
            this.pnlCard.Controls.Add(this.numPoints);
            this.pnlCard.Controls.Add(this.lbl4);
            this.pnlCard.Controls.Add(this.cboDifficulty);
            this.pnlCard.Controls.Add(this.lbl5);
            this.pnlCard.Controls.Add(this.cboCognitive);
            this.pnlCard.Controls.Add(this.lbl6);
            this.pnlCard.Controls.Add(this.rbA);
            this.pnlCard.Controls.Add(this.txtChoiceA);
            this.pnlCard.Controls.Add(this.rbB);
            this.pnlCard.Controls.Add(this.txtChoiceB);
            this.pnlCard.Controls.Add(this.rbC);
            this.pnlCard.Controls.Add(this.txtChoiceC);
            this.pnlCard.Controls.Add(this.rbD);
            this.pnlCard.Controls.Add(this.txtChoiceD);
            this.pnlCard.Controls.Add(this.chkRandomize);
            this.pnlCard.Controls.Add(this.btnImage);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.btnDelete);
            //
            // QuestionBankView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "QuestionBankView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView gridQuestions;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridQuestions_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridQuestions_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridQuestions_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridQuestions_c3;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtTopic;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.ComboBox cboDifficulty;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.ComboBox cboCognitive;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.TextBox txtChoiceA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.TextBox txtChoiceB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.TextBox txtChoiceC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.TextBox txtChoiceD;
        private System.Windows.Forms.CheckBox chkRandomize;
        private System.Windows.Forms.Button btnImage;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
    }
}
