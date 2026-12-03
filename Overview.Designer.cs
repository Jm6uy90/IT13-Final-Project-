namespace Student_Assessment_System_with_Item_Analysis
{
    partial class Overview
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblTItleStudents = new System.Windows.Forms.Label();
            this.lblTitleTeachers = new System.Windows.Forms.Label();
            this.lblTitleSubjects = new System.Windows.Forms.Label();
            this.lblTitleAssesment = new System.Windows.Forms.Label();
            this.lblTotalSubjects = new System.Windows.Forms.Label();
            this.LblTotalStudents = new System.Windows.Forms.Label();
            this.lblTotalTeachers = new System.Windows.Forms.Label();
            this.lblTotalAssesment = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colAccountName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 81);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(837, 355);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.LblTotalStudents);
            this.panel1.Controls.Add(this.lblTItleStudents);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(409, 171);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Controls.Add(this.lblTotalTeachers);
            this.panel2.Controls.Add(this.lblTitleTeachers);
            this.panel2.Location = new System.Drawing.Point(421, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(408, 171);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel3.Controls.Add(this.lblTotalSubjects);
            this.panel3.Controls.Add(this.lblTitleSubjects);
            this.panel3.Location = new System.Drawing.Point(3, 180);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(404, 172);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel4.Controls.Add(this.lblTotalAssesment);
            this.panel4.Controls.Add(this.lblTitleAssesment);
            this.panel4.Location = new System.Drawing.Point(421, 180);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(405, 172);
            this.panel4.TabIndex = 3;
            // 
            // lblTItleStudents
            // 
            this.lblTItleStudents.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTItleStudents.BackColor = System.Drawing.Color.White;
            this.lblTItleStudents.Font = new System.Drawing.Font("Microsoft Tai Le", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTItleStudents.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblTItleStudents.Location = new System.Drawing.Point(49, 0);
            this.lblTItleStudents.Name = "lblTItleStudents";
            this.lblTItleStudents.Size = new System.Drawing.Size(311, 38);
            this.lblTItleStudents.TabIndex = 0;
            this.lblTItleStudents.Text = "Total Students";
            this.lblTItleStudents.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleTeachers
            // 
            this.lblTitleTeachers.BackColor = System.Drawing.Color.White;
            this.lblTitleTeachers.Font = new System.Drawing.Font("Microsoft Tai Le", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleTeachers.Location = new System.Drawing.Point(39, 0);
            this.lblTitleTeachers.Name = "lblTitleTeachers";
            this.lblTitleTeachers.Size = new System.Drawing.Size(321, 38);
            this.lblTitleTeachers.TabIndex = 0;
            this.lblTitleTeachers.Text = "Total Teachers";
            this.lblTitleTeachers.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleSubjects
            // 
            this.lblTitleSubjects.BackColor = System.Drawing.Color.White;
            this.lblTitleSubjects.Font = new System.Drawing.Font("Microsoft Tai Le", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSubjects.Location = new System.Drawing.Point(53, 0);
            this.lblTitleSubjects.Name = "lblTitleSubjects";
            this.lblTitleSubjects.Size = new System.Drawing.Size(305, 41);
            this.lblTitleSubjects.TabIndex = 0;
            this.lblTitleSubjects.Text = "Total Subjects";
            this.lblTitleSubjects.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitleAssesment
            // 
            this.lblTitleAssesment.BackColor = System.Drawing.Color.White;
            this.lblTitleAssesment.Font = new System.Drawing.Font("Microsoft Tai Le", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleAssesment.Location = new System.Drawing.Point(40, 0);
            this.lblTitleAssesment.Name = "lblTitleAssesment";
            this.lblTitleAssesment.Size = new System.Drawing.Size(320, 41);
            this.lblTitleAssesment.TabIndex = 0;
            this.lblTitleAssesment.Text = "Total Assesment";
            this.lblTitleAssesment.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTotalSubjects
            // 
            this.lblTotalSubjects.BackColor = System.Drawing.Color.White;
            this.lblTotalSubjects.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSubjects.Location = new System.Drawing.Point(3, 41);
            this.lblTotalSubjects.Name = "lblTotalSubjects";
            this.lblTotalSubjects.Size = new System.Drawing.Size(398, 131);
            this.lblTotalSubjects.TabIndex = 1;
            this.lblTotalSubjects.Text = "0";
            this.lblTotalSubjects.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LblTotalStudents
            // 
            this.LblTotalStudents.BackColor = System.Drawing.Color.White;
            this.LblTotalStudents.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTotalStudents.Location = new System.Drawing.Point(3, 34);
            this.LblTotalStudents.Name = "LblTotalStudents";
            this.LblTotalStudents.Size = new System.Drawing.Size(398, 137);
            this.LblTotalStudents.TabIndex = 1;
            this.LblTotalStudents.Text = "0";
            this.LblTotalStudents.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTotalTeachers
            // 
            this.lblTotalTeachers.BackColor = System.Drawing.Color.White;
            this.lblTotalTeachers.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTeachers.Location = new System.Drawing.Point(3, 34);
            this.lblTotalTeachers.Name = "lblTotalTeachers";
            this.lblTotalTeachers.Size = new System.Drawing.Size(402, 137);
            this.lblTotalTeachers.TabIndex = 1;
            this.lblTotalTeachers.Text = "0";
            this.lblTotalTeachers.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTotalAssesment
            // 
            this.lblTotalAssesment.BackColor = System.Drawing.Color.White;
            this.lblTotalAssesment.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAssesment.Location = new System.Drawing.Point(0, 41);
            this.lblTotalAssesment.Name = "lblTotalAssesment";
            this.lblTotalAssesment.Size = new System.Drawing.Size(408, 131);
            this.lblTotalAssesment.TabIndex = 1;
            this.lblTotalAssesment.Text = "0";
            this.lblTotalAssesment.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAccountName,
            this.colRole,
            this.colActivity,
            this.Column1,
            this.colTime});
            this.dataGridView1.Location = new System.Drawing.Point(0, 523);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(853, 213);
            this.dataGridView1.TabIndex = 1;
            // 
            // colAccountName
            // 
            this.colAccountName.HeaderText = "Account Name";
            this.colAccountName.MinimumWidth = 8;
            this.colAccountName.Name = "colAccountName";
            this.colAccountName.ReadOnly = true;
            // 
            // colRole
            // 
            this.colRole.HeaderText = "Role";
            this.colRole.MinimumWidth = 8;
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            // 
            // colActivity
            // 
            this.colActivity.HeaderText = "Activity";
            this.colActivity.MinimumWidth = 8;
            this.colActivity.Name = "colActivity";
            this.colActivity.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Date";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 8;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // Overview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Overview";
            this.Size = new System.Drawing.Size(852, 772);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblTItleStudents;
        private System.Windows.Forms.Label lblTitleTeachers;
        private System.Windows.Forms.Label lblTitleSubjects;
        private System.Windows.Forms.Label lblTitleAssesment;
        private System.Windows.Forms.Label lblTotalSubjects;
        private System.Windows.Forms.Label LblTotalStudents;
        private System.Windows.Forms.Label lblTotalTeachers;
        private System.Windows.Forms.Label lblTotalAssesment;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccountName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
    }
}
