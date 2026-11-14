namespace SuperShopInvoicer.Forms
{
    partial class AnalyticsForm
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
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            lblUserName = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUserName);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1400, 50);
            pnlHeader.TabIndex = 0;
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
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.Font = new Font("Segoe UI", 14F);
            lblTitle.Location = new Point(550, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Analytics";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUserName
            //
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserName.Location = new Point(1190, 16);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(198, 20);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "(UserName)";
            lblUserName.TextAlign = ContentAlignment.MiddleRight;
            //
            // AnalyticsForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 860);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1000, 650);
            Name = "AnalyticsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Indy-3 Analytics";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnBack;
        private Label lblTitle;
        private Label lblUserName;
    }
}
