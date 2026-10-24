namespace SuperShopInvoicer.Forms
{
    partial class WelcomeForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnSignIn = new Button();
            btnCreateAccount = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F);
            lblTitle.Location = new Point(385, 126);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(331, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Indy-3 Shop Invoicing";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnSignIn
            // 
            btnSignIn.Location = new Point(359, 331);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(130, 47);
            btnSignIn.TabIndex = 1;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = true;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Location = new Point(601, 331);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(134, 47);
            btnCreateAccount.TabIndex = 2;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 555);
            Controls.Add(btnCreateAccount);
            Controls.Add(btnSignIn);
            Controls.Add(lblTitle);
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Indy-3 Shop Invoicing";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnSignIn;
        private Button btnCreateAccount;
    }
}