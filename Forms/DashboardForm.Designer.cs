namespace SuperShopInvoicer.Forms
{
    partial class DashboardForm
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
            lblUserName = new Label();
            btnUserSettings = new Button();
            btnSignOut = new Button();
            btnPowerBi = new Button();
            btnInProgress = new Button();
            btnCompleted = new Button();
            btnSearch = new Button();
            btnEditUsers = new Button();
            SuspendLayout();
            //
            // lblUserName
            //
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(968, 43);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(74, 15);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "(UserNamer)";
            //
            // btnUserSettings
            //
            btnUserSettings.Location = new Point(888, 97);
            btnUserSettings.Name = "btnUserSettings";
            btnUserSettings.Size = new Size(94, 23);
            btnUserSettings.TabIndex = 1;
            btnUserSettings.Text = "User Settings";
            btnUserSettings.UseVisualStyleBackColor = true;
            btnUserSettings.Click += btnUserSettings_Click;
            //
            // btnSignOut
            //
            btnSignOut.Location = new Point(1025, 97);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(75, 23);
            btnSignOut.TabIndex = 2;
            btnSignOut.Text = "Sign Out";
            btnSignOut.UseVisualStyleBackColor = true;
            btnSignOut.Click += btnSignOut_Click;
            //
            // btnPowerBi
            //
            btnPowerBi.Location = new Point(106, 203);
            btnPowerBi.Name = "btnPowerBi";
            btnPowerBi.Size = new Size(150, 150);
            btnPowerBi.TabIndex = 3;
            btnPowerBi.Text = "Analytics";
            btnPowerBi.UseVisualStyleBackColor = true;
            btnPowerBi.Click += btnPowerBi_Click;
            //
            // btnInProgress
            //
            btnInProgress.Location = new Point(320, 203);
            btnInProgress.Name = "btnInProgress";
            btnInProgress.Size = new Size(150, 150);
            btnInProgress.TabIndex = 4;
            btnInProgress.Text = "In-Progress";
            btnInProgress.UseVisualStyleBackColor = true;
            btnInProgress.Click += btnInProgress_Click;
            //
            // btnCompleted
            //
            btnCompleted.Location = new Point(529, 203);
            btnCompleted.Name = "btnCompleted";
            btnCompleted.Size = new Size(150, 150);
            btnCompleted.TabIndex = 5;
            btnCompleted.Text = "Completed";
            btnCompleted.UseVisualStyleBackColor = true;
            btnCompleted.Click += btnCompleted_Click;
            //
            // btnSearch
            //
            btnSearch.Location = new Point(762, 203);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 150);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            //
            // btnEditUsers
            //
            btnEditUsers.Location = new Point(106, 402);
            btnEditUsers.Name = "btnEditUsers";
            btnEditUsers.Size = new Size(150, 62);
            btnEditUsers.TabIndex = 7;
            btnEditUsers.Text = "Edit Users";
            btnEditUsers.UseVisualStyleBackColor = true;
            btnEditUsers.Click += btnEditUsers_Click;
            //
            // DashboardForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 561);
            Controls.Add(btnEditUsers);
            Controls.Add(btnSearch);
            Controls.Add(btnCompleted);
            Controls.Add(btnInProgress);
            Controls.Add(btnPowerBi);
            Controls.Add(btnSignOut);
            Controls.Add(btnUserSettings);
            Controls.Add(lblUserName);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Indy-3 Shop Invoicing";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUserName;
        private Button btnUserSettings;
        private Button btnSignOut;
        private Button btnPowerBi;
        private Button btnInProgress;
        private Button btnCompleted;
        private Button btnSearch;
        private Button btnEditUsers;
    }
}
