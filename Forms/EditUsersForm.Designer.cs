namespace SuperShopInvoicer.Forms
{
    partial class EditUsersForm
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
            btnBack = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            btnEditUser = new Button();
            btnDeactivate = new Button();
            dgvUsers = new DataGridView();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            colCreated = new DataGridViewTextBoxColumn();
            colLastLogin = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            //
            // btnBack
            //
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(590, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(82, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Edit Users";
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(1040, 18);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(70, 15);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "(UserName)";
            //
            // btnEditUser
            //
            btnEditUser.Location = new Point(12, 50);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(94, 29);
            btnEditUser.TabIndex = 4;
            btnEditUser.Text = "Edit";
            btnEditUser.UseVisualStyleBackColor = true;
            btnEditUser.Click += btnEditUser_Click;
            //
            // btnDeactivate
            //
            btnDeactivate.Location = new Point(112, 50);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(150, 29);
            btnDeactivate.TabIndex = 5;
            btnDeactivate.Text = "Deactivate";
            btnDeactivate.UseVisualStyleBackColor = true;
            btnDeactivate.Click += btnDeactivate_Click;
            //
            // dgvUsers
            //
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUsername, colRole, colActive, colCreated, colLastLogin });
            dgvUsers.Location = new Point(12, 90);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1160, 440);
            dgvUsers.TabIndex = 6;
            //
            // colUsername
            //
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;
            //
            // colRole
            //
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            //
            // colActive
            //
            colActive.HeaderText = "Active";
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            //
            // colCreated
            //
            colCreated.HeaderText = "Created";
            colCreated.Name = "colCreated";
            colCreated.ReadOnly = true;
            //
            // colLastLogin
            //
            colLastLogin.HeaderText = "Last Login";
            colLastLogin.Name = "colLastLogin";
            colLastLogin.ReadOnly = true;
            //
            // EditUsersForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);
            Controls.Add(dgvUsers);
            Controls.Add(btnDeactivate);
            Controls.Add(btnEditUser);
            Controls.Add(lblUserName);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Name = "EditUsersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Users";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnEditUser;
        private Button btnDeactivate;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colActive;
        private DataGridViewTextBoxColumn colCreated;
        private DataGridViewTextBoxColumn colLastLogin;
    }
}
