using System;
#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    partial class AddWasteForm
    {
        #region Windows Form Designer generated code

        private System.ComponentModel.IContainer? components = null;
        private TextBox txtWasteTitle;
        private NumericUpDown numWasteCost;
        private Button btnAdd;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();
            var lbl0 = new Label();
            lbl0.Text = "Waste title";
            lbl0.Location = new Point(22, 25);
            lbl0.Size = new Size(410, 20);
            txtWasteTitle = new TextBox();
            txtWasteTitle.Name = "txtWasteTitle";
            txtWasteTitle.Location = new Point(22, 47);
            txtWasteTitle.Size = new Size(410, 27);
            Controls.Add(lbl0);
            Controls.Add(txtWasteTitle);
            var lbl1 = new Label();
            lbl1.Text = "Waste cost ($)";
            lbl1.Location = new Point(22, 88);
            lbl1.Size = new Size(410, 20);
            numWasteCost = new NumericUpDown();
            numWasteCost.Name = "numWasteCost";
            numWasteCost.Location = new Point(22, 110);
            numWasteCost.Size = new Size(410, 27);
            numWasteCost.DecimalPlaces = 2;
            numWasteCost.Maximum = 1000000M;
            numWasteCost.Minimum = 0M;
            numWasteCost.ThousandsSeparator = true;
            Controls.Add(lbl1);
            Controls.Add(numWasteCost);
            btnAdd = new Button();
            btnAdd.Text = "Add to Work Order";
            btnAdd.Location = new Point(215, 166);
            btnAdd.Size = new Size(135, 34);
            btnAdd.Name = "btnAdd";
            btnAdd.DialogResult = DialogResult.None;
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(358, 166);
            btnCancel.Size = new Size(95, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            AcceptButton = btnAdd;
            CancelButton = btnCancel;
            Text = "Add Waste";
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ClientSize = new Size(475, 224);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
