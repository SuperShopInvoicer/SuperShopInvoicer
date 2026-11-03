namespace SuperShopInvoicer.Forms
{
    partial class UserSettingsForm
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
            lblUsernameValue = new Label();
            lblRoleValue = new Label();
            lblChangePw = new Label();
            lblCurrent = new Label();
            txtCurrent = new TextBox();
            lblNew = new Label();
            txtNew = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            lblError = new Label();
            btnSave = new Button();
            SuspendLayout();
            //
            // btnBack
            //
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(80, 27);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(185, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(110, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "User Settings";
            //
            // lblUsernameValue
            //
            lblUsernameValue.AutoSize = true;
            lblUsernameValue.Location = new Point(20, 60);
            lblUsernameValue.Name = "lblUsernameValue";
            lblUsernameValue.Size = new Size(130, 15);
            lblUsernameValue.TabIndex = 2;
            lblUsernameValue.Text = "Username: jpalacios";
            //
            // lblRoleValue
            //
            lblRoleValue.AutoSize = true;
            lblRoleValue.Location = new Point(20, 85);
            lblRoleValue.Name = "lblRoleValue";
            lblRoleValue.Size = new Size(70, 15);
            lblRoleValue.TabIndex = 3;
            lblRoleValue.Text = "Role: Admin";
            //
            // lblChangePw
            //
            lblChangePw.AutoSize = true;
            lblChangePw.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangePw.Location = new Point(20, 125);
            lblChangePw.Name = "lblChangePw";
            lblChangePw.Size = new Size(130, 19);
            lblChangePw.TabIndex = 4;
            lblChangePw.Text = "Change Password";
            //
            // lblCurrent
            //
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(20, 160);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(110, 15);
            lblCurrent.TabIndex = 5;
            lblCurrent.Text = "Current Password:";
            //
            // txtCurrent
            //
            txtCurrent.Location = new Point(170, 157);
            txtCurrent.Name = "txtCurrent";
            txtCurrent.Size = new Size(300, 23);
            txtCurrent.TabIndex = 6;
            txtCurrent.UseSystemPasswordChar = true;
            //
            // lblNew
            //
            lblNew.AutoSize = true;
            lblNew.Location = new Point(20, 195);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(90, 15);
            lblNew.TabIndex = 7;
            lblNew.Text = "New Password:";
            //
            // txtNew
            //
            txtNew.Location = new Point(170, 192);
            txtNew.Name = "txtNew";
            txtNew.Size = new Size(300, 23);
            txtNew.TabIndex = 8;
            txtNew.UseSystemPasswordChar = true;
            //
            // lblConfirm
            //
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(20, 230);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(110, 15);
            lblConfirm.TabIndex = 9;
            lblConfirm.Text = "Confirm Password:";
            //
            // txtConfirm
            //
            txtConfirm.Location = new Point(170, 227);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new Size(300, 23);
            txtConfirm.TabIndex = 10;
            txtConfirm.UseSystemPasswordChar = true;
            //
            // lblError
            //
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(170, 258);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 11;
            lblError.Visible = false;
            //
            // btnSave
            //
            btnSave.Location = new Point(170, 290);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 32);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // UserSettingsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 350);
            Controls.Add(btnSave);
            Controls.Add(lblError);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtNew);
            Controls.Add(lblNew);
            Controls.Add(txtCurrent);
            Controls.Add(lblCurrent);
            Controls.Add(lblChangePw);
            Controls.Add(lblRoleValue);
            Controls.Add(lblUsernameValue);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Name = "UserSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Settings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label lblTitle;
        private Label lblUsernameValue;
        private Label lblRoleValue;
        private Label lblChangePw;
        private Label lblCurrent;
        private TextBox txtCurrent;
        private Label lblNew;
        private TextBox txtNew;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Label lblError;
        private Button btnSave;
    }
}
