namespace StudentAssessmentSystem
{
    partial class ReportsView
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
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnCsv = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.lbl7 = new System.Windows.Forms.Label();
            this.lbl8 = new System.Windows.Forms.Label();
            this.lbl9 = new System.Windows.Forms.Label();
            this.lbl10 = new System.Windows.Forms.Label();
            this.lbl11 = new System.Windows.Forms.Label();
            this.lbl12 = new System.Windows.Forms.Label();
            this.lbl13 = new System.Windows.Forms.Label();
            this.lbl14 = new System.Windows.Forms.Label();
            this.pnlHist = new System.Windows.Forms.Panel();
            this.lbl15 = new System.Windows.Forms.Label();
            this.gridTopics = new System.Windows.Forms.DataGridView();
            this.lbl16 = new System.Windows.Forms.Label();
            this.gridTop = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "Reports & Performance Analytics";
            this.lblTitle.Name = "lblTitle";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(20, 62);
            this.lbl1.Text = "Report Type";
            this.lbl1.Name = "lbl1";
            //
            // cboReport
            //
            this.cboReport.Items.AddRange(new object[] { "Class Performance Summary", "Item Analysis Report", "Test Quality Report", "Individual Score Report", "Progress Report" });
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboReport.Location = new System.Drawing.Point(20, 84);
            this.cboReport.Size = new System.Drawing.Size(300, 25);
            this.cboReport.SelectedIndex = 0;
            this.cboReport.Name = "cboReport";
            //
            // btnGenerate
            //
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerate.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnGenerate.Location = new System.Drawing.Point(335, 80);
            this.btnGenerate.Size = new System.Drawing.Size(110, 34);
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            this.btnGenerate.Name = "btnGenerate";
            //
            // btnPdf
            //
            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPdf.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPdf.Location = new System.Drawing.Point(455, 80);
            this.btnPdf.Size = new System.Drawing.Size(110, 34);
            this.btnPdf.Text = "Export PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.FlatAppearance.BorderSize = 0;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            this.btnPdf.Name = "btnPdf";
            //
            // btnCsv
            //
            this.btnCsv.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCsv.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnCsv.Location = new System.Drawing.Point(575, 80);
            this.btnCsv.Size = new System.Drawing.Size(110, 34);
            this.btnCsv.Text = "Export CSV";
            this.btnCsv.UseVisualStyleBackColor = false;
            this.btnCsv.FlatAppearance.BorderSize = 0;
            this.btnCsv.Click += new System.EventHandler(this.btnCsv_Click);
            this.btnCsv.Name = "btnCsv";
            //
            // btnPrint
            //
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPrint.Location = new System.Drawing.Point(695, 80);
            this.btnPrint.Size = new System.Drawing.Size(90, 34);
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnPrint.Name = "btnPrint";
            //
            // pnlStats
            //
            this.pnlStats.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlStats.Location = new System.Drawing.Point(20, 135);
            this.pnlStats.Size = new System.Drawing.Size(280, 230);
            this.pnlStats.Name = "pnlStats";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(15, 12);
            this.lbl2.Text = "Class Statistics";
            this.lbl2.Name = "lbl2";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(15, 45);
            this.lbl3.Text = "Mean";
            this.lbl3.Name = "lbl3";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(190, 45);
            this.lbl4.Text = "78.5";
            this.lbl4.Name = "lbl4";
            //
            // lbl5
            //
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl5.Location = new System.Drawing.Point(15, 73);
            this.lbl5.Text = "Median";
            this.lbl5.Name = "lbl5";
            //
            // lbl6
            //
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl6.Location = new System.Drawing.Point(190, 73);
            this.lbl6.Text = "80";
            this.lbl6.Name = "lbl6";
            //
            // lbl7
            //
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl7.Location = new System.Drawing.Point(15, 101);
            this.lbl7.Text = "Mode";
            this.lbl7.Name = "lbl7";
            //
            // lbl8
            //
            this.lbl8.AutoSize = true;
            this.lbl8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl8.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl8.Location = new System.Drawing.Point(190, 101);
            this.lbl8.Text = "82";
            this.lbl8.Name = "lbl8";
            //
            // lbl9
            //
            this.lbl9.AutoSize = true;
            this.lbl9.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl9.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl9.Location = new System.Drawing.Point(15, 129);
            this.lbl9.Text = "Std. Deviation";
            this.lbl9.Name = "lbl9";
            //
            // lbl10
            //
            this.lbl10.AutoSize = true;
            this.lbl10.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl10.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl10.Location = new System.Drawing.Point(190, 129);
            this.lbl10.Text = "8.4";
            this.lbl10.Name = "lbl10";
            //
            // lbl11
            //
            this.lbl11.AutoSize = true;
            this.lbl11.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl11.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl11.Location = new System.Drawing.Point(15, 157);
            this.lbl11.Text = "Highest";
            this.lbl11.Name = "lbl11";
            //
            // lbl12
            //
            this.lbl12.AutoSize = true;
            this.lbl12.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl12.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl12.Location = new System.Drawing.Point(190, 157);
            this.lbl12.Text = "98";
            this.lbl12.Name = "lbl12";
            //
            // lbl13
            //
            this.lbl13.AutoSize = true;
            this.lbl13.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl13.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl13.Location = new System.Drawing.Point(15, 185);
            this.lbl13.Text = "Lowest";
            this.lbl13.Name = "lbl13";
            //
            // lbl14
            //
            this.lbl14.AutoSize = true;
            this.lbl14.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl14.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl14.Location = new System.Drawing.Point(190, 185);
            this.lbl14.Text = "52";
            this.lbl14.Name = "lbl14";
            //
            // pnlHist
            //
            this.pnlHist.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlHist.Location = new System.Drawing.Point(320, 135);
            this.pnlHist.Size = new System.Drawing.Size(600, 230);
            this.pnlHist.Name = "pnlHist";
            //
            // lbl15
            //
            this.lbl15.AutoSize = true;
            this.lbl15.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl15.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl15.Location = new System.Drawing.Point(20, 385);
            this.lbl15.Text = "Student Performance by Topic";
            this.lbl15.Name = "lbl15";
            //
            // gridTopics
            //
            this.gridTopics_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTopics_c0.HeaderText = "Topic";
            this.gridTopics_c0.Name = "gridTopics_c0";
            this.gridTopics_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTopics_c1.HeaderText = "Score";
            this.gridTopics_c1.Name = "gridTopics_c1";
            this.gridTopics_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTopics_c2.HeaderText = "Remarks";
            this.gridTopics_c2.Name = "gridTopics_c2";
            this.gridTopics.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridTopics_c0, this.gridTopics_c1, this.gridTopics_c2 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridTopics = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridTopics.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridTopics.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridTopics.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridTopics.ColumnHeadersDefaultCellStyle = hs_gridTopics;
            this.gridTopics.AllowUserToAddRows = false;
            this.gridTopics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTopics.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridTopics.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTopics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTopics.EnableHeadersVisualStyles = false;
            this.gridTopics.Location = new System.Drawing.Point(20, 410);
            this.gridTopics.ReadOnly = true;
            this.gridTopics.RowHeadersVisible = false;
            this.gridTopics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTopics.Size = new System.Drawing.Size(440, 170);
            this.gridTopics.Name = "gridTopics";
            //
            // lbl16
            //
            this.lbl16.AutoSize = true;
            this.lbl16.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl16.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl16.Location = new System.Drawing.Point(480, 385);
            this.lbl16.Text = "Top Performers / Needs Intervention";
            this.lbl16.Name = "lbl16";
            //
            // gridTop
            //
            this.gridTop_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTop_c0.HeaderText = "Student";
            this.gridTop_c0.Name = "gridTop_c0";
            this.gridTop_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTop_c1.HeaderText = "Score";
            this.gridTop_c1.Name = "gridTop_c1";
            this.gridTop_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridTop_c2.HeaderText = "Status";
            this.gridTop_c2.Name = "gridTop_c2";
            this.gridTop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridTop_c0, this.gridTop_c1, this.gridTop_c2 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridTop = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridTop.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridTop.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridTop.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridTop.ColumnHeadersDefaultCellStyle = hs_gridTop;
            this.gridTop.AllowUserToAddRows = false;
            this.gridTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTop.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridTop.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTop.EnableHeadersVisualStyles = false;
            this.gridTop.Location = new System.Drawing.Point(480, 410);
            this.gridTop.ReadOnly = true;
            this.gridTop.RowHeadersVisible = false;
            this.gridTop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTop.Size = new System.Drawing.Size(440, 170);
            this.gridTop.Name = "gridTop";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.cboReport);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.btnCsv);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.pnlStats);
            this.pnlStats.Controls.Add(this.lbl2);
            this.pnlStats.Controls.Add(this.lbl3);
            this.pnlStats.Controls.Add(this.lbl4);
            this.pnlStats.Controls.Add(this.lbl5);
            this.pnlStats.Controls.Add(this.lbl6);
            this.pnlStats.Controls.Add(this.lbl7);
            this.pnlStats.Controls.Add(this.lbl8);
            this.pnlStats.Controls.Add(this.lbl9);
            this.pnlStats.Controls.Add(this.lbl10);
            this.pnlStats.Controls.Add(this.lbl11);
            this.pnlStats.Controls.Add(this.lbl12);
            this.pnlStats.Controls.Add(this.lbl13);
            this.pnlStats.Controls.Add(this.lbl14);
            this.Controls.Add(this.pnlHist);
            this.Controls.Add(this.lbl15);
            this.Controls.Add(this.gridTopics);
            this.Controls.Add(this.lbl16);
            this.Controls.Add(this.gridTop);
            //
            // ReportsView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "ReportsView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnCsv;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.Label lbl8;
        private System.Windows.Forms.Label lbl9;
        private System.Windows.Forms.Label lbl10;
        private System.Windows.Forms.Label lbl11;
        private System.Windows.Forms.Label lbl12;
        private System.Windows.Forms.Label lbl13;
        private System.Windows.Forms.Label lbl14;
        private System.Windows.Forms.Panel pnlHist;
        private System.Windows.Forms.Label lbl15;
        private System.Windows.Forms.DataGridView gridTopics;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTopics_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTopics_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTopics_c2;
        private System.Windows.Forms.Label lbl16;
        private System.Windows.Forms.DataGridView gridTop;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTop_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTop_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridTop_c2;
    }
}
