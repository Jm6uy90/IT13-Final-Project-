namespace StudentAssessmentSystem
{
    partial class TakeTestView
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
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.barProgress = new System.Windows.Forms.ProgressBar();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.rbChoice0 = new System.Windows.Forms.RadioButton();
            this.rbChoice1 = new System.Windows.Forms.RadioButton();
            this.rbChoice2 = new System.Windows.Forms.RadioButton();
            this.rbChoice3 = new System.Windows.Forms.RadioButton();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Take Test - Midterm Exam";
            this.lblTitle.Name = "lblTitle";
            //
            // lblTimer
            //
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblTimer.Location = new System.Drawing.Point(740, 18);
            this.lblTimer.Text = "Time Left: 30:00";
            this.lblTimer.Name = "lblTimer";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCount.Location = new System.Drawing.Point(20, 65);
            this.lblCount.Text = "Question 1 of 5";
            this.lblCount.Name = "lblCount";
            //
            // barProgress
            //
            this.barProgress.Location = new System.Drawing.Point(20, 90);
            this.barProgress.Size = new System.Drawing.Size(900, 18);
            this.barProgress.Value = 20;
            this.barProgress.Name = "barProgress";
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.Location = new System.Drawing.Point(20, 125);
            this.pnlCard.Size = new System.Drawing.Size(900, 380);
            this.pnlCard.Name = "pnlCard";
            //
            // lblQuestion
            //
            this.lblQuestion.AutoSize = false;
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.Location = new System.Drawing.Point(25, 20);
            this.lblQuestion.Size = new System.Drawing.Size(850, 50);
            this.lblQuestion.Text = "Question";
            this.lblQuestion.Name = "lblQuestion";
            //
            // rbChoice0
            //
            this.rbChoice0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbChoice0.Location = new System.Drawing.Point(40, 90);
            this.rbChoice0.Size = new System.Drawing.Size(820, 40);
            this.rbChoice0.Text = "Choice";
            this.rbChoice0.UseVisualStyleBackColor = true;
            this.rbChoice0.Name = "rbChoice0";
            //
            // rbChoice1
            //
            this.rbChoice1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbChoice1.Location = new System.Drawing.Point(40, 145);
            this.rbChoice1.Size = new System.Drawing.Size(820, 40);
            this.rbChoice1.Text = "Choice";
            this.rbChoice1.UseVisualStyleBackColor = true;
            this.rbChoice1.Name = "rbChoice1";
            //
            // rbChoice2
            //
            this.rbChoice2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbChoice2.Location = new System.Drawing.Point(40, 200);
            this.rbChoice2.Size = new System.Drawing.Size(820, 40);
            this.rbChoice2.Text = "Choice";
            this.rbChoice2.UseVisualStyleBackColor = true;
            this.rbChoice2.Name = "rbChoice2";
            //
            // rbChoice3
            //
            this.rbChoice3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbChoice3.Location = new System.Drawing.Point(40, 255);
            this.rbChoice3.Size = new System.Drawing.Size(820, 40);
            this.rbChoice3.Text = "Choice";
            this.rbChoice3.UseVisualStyleBackColor = true;
            this.rbChoice3.Name = "rbChoice3";
            //
            // btnPrev
            //
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrev.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPrev.Location = new System.Drawing.Point(20, 525);
            this.btnPrev.Size = new System.Drawing.Size(130, 34);
            this.btnPrev.Text = "< Previous";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            this.btnPrev.Name = "btnPrev";
            //
            // btnNext
            //
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNext.Location = new System.Drawing.Point(160, 525);
            this.btnNext.Size = new System.Drawing.Size(130, 34);
            this.btnNext.Text = "Next >";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnNext.Name = "btnNext";
            //
            // btnSubmit
            //
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSubmit.Location = new System.Drawing.Point(790, 525);
            this.btnSubmit.Size = new System.Drawing.Size(130, 34);
            this.btnSubmit.Text = "Submit Test";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            this.btnSubmit.Name = "btnSubmit";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.barProgress);
            this.Controls.Add(this.pnlCard);
            this.pnlCard.Controls.Add(this.lblQuestion);
            this.pnlCard.Controls.Add(this.rbChoice0);
            this.pnlCard.Controls.Add(this.rbChoice1);
            this.pnlCard.Controls.Add(this.rbChoice2);
            this.pnlCard.Controls.Add(this.rbChoice3);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnSubmit);
            //
            // TakeTestView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "TakeTestView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.ProgressBar barProgress;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton rbChoice0;
        private System.Windows.Forms.RadioButton rbChoice1;
        private System.Windows.Forms.RadioButton rbChoice2;
        private System.Windows.Forms.RadioButton rbChoice3;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnSubmit;
    }
}
