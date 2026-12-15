namespace StudentAssessmentSystem
{
    partial class UsersView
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
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Text = "User Management";
            this.lblTitle.Name = "lblTitle";
            //
            // gridUsers
            //
            this.gridUsers_c0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridUsers_c0.HeaderText = "Full Name";
            this.gridUsers_c0.Name = "gridUsers_c0";
            this.gridUsers_c1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridUsers_c1.HeaderText = "Username";
            this.gridUsers_c1.Name = "gridUsers_c1";
            this.gridUsers_c2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridUsers_c2.HeaderText = "Role";
            this.gridUsers_c2.Name = "gridUsers_c2";
            this.gridUsers_c3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridUsers_c3.HeaderText = "Status";
            this.gridUsers_c3.Name = "gridUsers_c3";
            this.gridUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridUsers_c0, this.gridUsers_c1, this.gridUsers_c2, this.gridUsers_c3 });
            System.Windows.Forms.DataGridViewCellStyle hs_gridUsers = new System.Windows.Forms.DataGridViewCellStyle();
            hs_gridUsers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            hs_gridUsers.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            hs_gridUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridUsers.ColumnHeadersDefaultCellStyle = hs_gridUsers;
            this.gridUsers.AllowUserToAddRows = false;
            this.gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsers.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridUsers.EnableHeadersVisualStyles = false;
            this.gridUsers.Location = new System.Drawing.Point(20, 60);
            this.gridUsers.ReadOnly = true;
            this.gridUsers.RowHeadersVisible = false;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.Size = new System.Drawing.Size(560, 480);
            this.gridUsers.Name = "gridUsers";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl1.Location = new System.Drawing.Point(600, 60);
            this.lbl1.Text = "Full Name";
            this.lbl1.Name = "lbl1";
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(600, 82);
            this.txtName.Size = new System.Drawing.Size(300, 25);
            this.txtName.Name = "txtName";
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl2.Location = new System.Drawing.Point(600, 120);
            this.lbl2.Text = "Username";
            this.lbl2.Name = "lbl2";
            //
            // txtUser
            //
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUser.Location = new System.Drawing.Point(600, 142);
            this.txtUser.Size = new System.Drawing.Size(300, 25);
            this.txtUser.Name = "txtUser";
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl3.Location = new System.Drawing.Point(600, 180);
            this.lbl3.Text = "Password";
            this.lbl3.Name = "lbl3";
            //
            // txtPass
            //
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.Location = new System.Drawing.Point(600, 202);
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Size = new System.Drawing.Size(300, 25);
            this.txtPass.Name = "txtPass";
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl4.Location = new System.Drawing.Point(600, 240);
            this.lbl4.Text = "Role";
            this.lbl4.Name = "lbl4";
            //
            // cboRole
            //
            this.cboRole.Items.AddRange(new object[] { "Admin", "Teacher", "Student" });
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRole.Location = new System.Drawing.Point(600, 262);
            this.cboRole.Size = new System.Drawing.Size(300, 25);
            this.cboRole.SelectedIndex = 0;
            this.cboRole.Name = "cboRole";
            //
            // btnAdd
            //
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAdd.Location = new System.Drawing.Point(600, 320);
            this.btnAdd.Size = new System.Drawing.Size(95, 34);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Name = "btnAdd";
            //
            // btnUpdate
            //
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnUpdate.Location = new System.Drawing.Point(705, 320);
            this.btnUpdate.Size = new System.Drawing.Size(95, 34);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnUpdate.Name = "btnUpdate";
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDelete.Location = new System.Drawing.Point(810, 320);
            this.btnDelete.Size = new System.Drawing.Size(95, 34);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.Name = "btnDelete";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gridUsers);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.lbl4);
            this.Controls.Add(this.cboRole);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            //
            // UsersView
            //
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Size = new System.Drawing.Size(960, 650);
            this.Name = "UsersView";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridUsers_c0;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridUsers_c1;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridUsers_c2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gridUsers_c3;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
    }
}
