using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    partial class AddPaymentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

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
            lblBalance = new Label();
            lblMethod = new Label();
            lblAmount = new Label();
            lblRemarks = new Label();
            lblFee = new Label();
            lblTotal = new Label();
            cmbPaymentType = new ComboBox();
            nudAmount = new NumericUpDown();
            chkCardFee = new CheckBox();
            txtRemarks = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            SuspendLayout();
            // 
            // lblBalance
            // 
            lblBalance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBalance.Location = new Point(24, 20);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(390, 25);
            lblBalance.TabIndex = 0;
            // 
            // lblMethod
            // 
            lblMethod.AutoSize = true;
            lblMethod.Location = new Point(24, 65);
            lblMethod.Name = "lblMethod";
            lblMethod.Size = new Size(103, 15);
            lblMethod.TabIndex = 1;
            lblMethod.Text = "Payment method:";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(24, 105);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(103, 15);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "Payment amount:";
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Location = new Point(24, 180);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(53, 15);
            lblRemarks.TabIndex = 6;
            lblRemarks.Text = "Remarks:";
            // 
            // lblFee
            // 
            lblFee.Location = new Point(24, 260);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(386, 25);
            lblFee.TabIndex = 8;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(24, 292);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(386, 28);
            lblTotal.TabIndex = 9;
            // 
            // cmbPaymentType
            // 
            cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentType.FormattingEnabled = true;
            cmbPaymentType.Location = new Point(165, 60);
            cmbPaymentType.Name = "cmbPaymentType";
            cmbPaymentType.Size = new Size(245, 23);
            cmbPaymentType.TabIndex = 2;
            // 
            // nudAmount
            // 
            nudAmount.DecimalPlaces = 2;
            nudAmount.Location = new Point(165, 100);
            nudAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(245, 23);
            nudAmount.TabIndex = 4;
            nudAmount.ThousandsSeparator = true;
            // 
            // chkCardFee
            // 
            chkCardFee.AutoSize = true;
            chkCardFee.Location = new Point(165, 140);
            chkCardFee.Name = "chkCardFee";
            chkCardFee.Size = new Size(104, 19);
            chkCardFee.TabIndex = 5;
            chkCardFee.Text = "Apply card fee";
            chkCardFee.UseVisualStyleBackColor = true;
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(165, 175);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(245, 65);
            txtRemarks.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(165, 340);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 35);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Payment";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(295, 340);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 35);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddPaymentForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 400);
            Controls.Add(lblBalance);
            Controls.Add(lblMethod);
            Controls.Add(lblAmount);
            Controls.Add(lblRemarks);
            Controls.Add(lblFee);
            Controls.Add(lblTotal);
            Controls.Add(cmbPaymentType);
            Controls.Add(nudAmount);
            Controls.Add(chkCardFee);
            Controls.Add(txtRemarks);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddPaymentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Payment";
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBalance;
        private Label lblMethod;
        private Label lblAmount;
        private Label lblRemarks;
        private Label lblFee;
        private Label lblTotal;
        private ComboBox cmbPaymentType;
        private NumericUpDown nudAmount;
        private CheckBox chkCardFee;
        private TextBox txtRemarks;
        private Button btnSave;
        private Button btnCancel;
    }
}