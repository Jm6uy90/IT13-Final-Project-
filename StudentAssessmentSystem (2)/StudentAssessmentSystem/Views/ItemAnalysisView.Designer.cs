namespace StudentAssessmentSystem
{
    partial class ItemAnalysisView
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
            this.lbl1 = new System.Windows.Forms.Label();
            this.cboTest = new System.Windows.Forms.ComboBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lbl2 = new System.Windows.Forms.Label();
            this.gridItems = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Item Analysis";
            this.lblTitle.Name = "lblTitle";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(20, 62);
            this.lbl1.Text = "Select Test";
            this.lbl1.Name = "lbl1";
            //
            // cboTest
            //
            this.cboTest.Items.AddRange(new object[] { "Prelim Exam - Data Structures", "Quiz 2 - Programming 2" });
            this.cboTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTest.Location = new System.Drawing.Point(20, 84);
            this.cboTest.Size = new System.Drawing.Size(300, 25);
            this.cboTest.SelectedIndex = 0;
            this.cboTest.Name = "cboTest";
            //
            // btnAnalyze
            //
            this.btnAnalyze.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAnalyze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalyze.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAnalyze.Location = new System.Drawing.Point(335, 80);
            this.btnAnalyze.Size = new System.Drawing.Size(110, 34);
            this.btnAnalyze.Text = "Analyze";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.FlatAppearance.BorderSize = 0;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            this.btnAnalyze.Name = "btnAnalyze";
            //
            // btnExport
            //
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnExport.Location = new System.Drawing.Point(455, 80);
            this.btnExport.Size = new System.Drawing.Size(110, 34);
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Name = "btnExport";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(20, 128);
            this.lbl2.Text = "P = correct responses / total responses.    P > 0.75 Easy   |   0.25 - 0.75 Average   |   P < 0.25 Difficult";
            this.lbl2.Name = "lbl2";
            //
            // gridItems
            //
            this.gridItems_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c0.HeaderText = "Item #";
            this.gridItems_c0.Name = "gridItems_c0";
            this.gridItems_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c1.HeaderText = "Question";
            this.gridItems_c1.Name = "gridItems_c1";
            this.gridItems_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c2.HeaderText = "Correct";
            this.gridItems_c2.Name = "gridItems_c2";
            this.gridItems_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c3.HeaderText = "Total";
            this.gridItems_c3.Name = "gridItems_c3";
            this.gridItems_c4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c4.HeaderText = "P-value";
            this.gridItems_c4.Name = "gridItems_c4";
            this.gridItems_c5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridItems_c5.HeaderText = "Interpretation";
            this.gridItems_c5.Name = "gridItems_c5";
            this.gridItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridItems_c0, this.gridItems_c1, this.gridItems_c2, this.gridItems_c3, this.gridItems_c4, this.gridItems_c5 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridItems = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridItems.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridItems.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridItems.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridItems.ColumnHeadersDefaultCellStyle = hs_gridItems;
            this.gridItems.AllowUserToAddRows = false;
            this.gridItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridItems.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridItems.EnableHeadersVisualStyles = false;
            this.gridItems.Location = new System.Drawing.Point(20, 155);
            this.gridItems.ReadOnly = true;
            this.gridItems.RowHeadersVisible = false;
            this.gridItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridItems.Size = new System.Drawing.Size(900, 340);
            this.gridItems.Name = "gridItems";
            //
            // lblSummary
            //
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSummary.Location = new System.Drawing.Point(20, 510);
            this.lblSummary.Text = "Summary";
            this.lblSummary.Name = "lblSummary";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.cboTest);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.gridItems);
            this.Controls.Add(this.lblSummary);
            //
            // ItemAnalysisView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "ItemAnalysisView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.ComboBox cboTest;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.DataGridView gridItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c3;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c4;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridItems_c5;
        private System.Windows.Forms.Label lblSummary;
    }
}
