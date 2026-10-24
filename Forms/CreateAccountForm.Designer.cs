namespace SuperShopInvoicer.Forms
{
    partial class CreateAccountForm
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
            lblAccessCode = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            lblVerifyPassword = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            lblError = new Label();
            txtAccessCode = new TextBox();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            txtVerifyPassword = new TextBox();
            SuspendLayout();
            // 
            // lblAccessCode
            // 
            lblAccessCode.AutoSize = true;
            lblAccessCode.Font = new Font("Segoe UI", 11F);
            lblAccessCode.Location = new Point(254, 105);
            lblAccessCode.Name = "lblAccessCode";
            lblAccessCode.Size = new Size(95, 20);
            lblAccessCode.TabIndex = 0;
            lblAccessCode.Text = "Access Code: ";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 11F);
            lblUsername.Location = new Point(254, 151);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(82, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username: ";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 11F);
            lblPassword.Location = new Point(254, 197);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 20);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password: ";
            // 
            // lblVerifyPassword
            // 
            lblVerifyPassword.AutoSize = true;
            lblVerifyPassword.Font = new Font("Segoe UI", 11F);
            lblVerifyPassword.Location = new Point(254, 243);
            lblVerifyPassword.Name = "lblVerifyPassword";
            lblVerifyPassword.Size = new Size(120, 20);
            lblVerifyPassword.TabIndex = 3;
            lblVerifyPassword.Text = "Verify Password: ";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(26, 26);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(84, 32);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.Location = new Point(138, 26);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(82, 32);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(451, 35);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 6;
            lblError.Visible = false;
            // 
            // txtAccessCode
            // 
            txtAccessCode.Location = new Point(398, 105);
            txtAccessCode.Name = "txtAccessCode";
            txtAccessCode.Size = new Size(120, 23);
            txtAccessCode.TabIndex = 7;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(398, 151);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(120, 23);
            txtUserName.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(398, 197);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(120, 23);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtVerifyPassword
            // 
            txtVerifyPassword.Location = new Point(398, 243);
            txtVerifyPassword.Name = "txtVerifyPassword";
            txtVerifyPassword.Size = new Size(120, 23);
            txtVerifyPassword.TabIndex = 10;
            txtVerifyPassword.UseSystemPasswordChar = true;
            // 
            // CreateAccountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtVerifyPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtAccessCode);
            Controls.Add(txtUserName);
            Controls.Add(lblError);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblVerifyPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblAccessCode);
            Name = "CreateAccountForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Create Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAccessCode;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblVerifyPassword;
        private Button btnCancel;
        private Button btnSave;
        private Label lblError;
        private TextBox txtAccessCode;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private TextBox txtVerifyPassword;
    }
}