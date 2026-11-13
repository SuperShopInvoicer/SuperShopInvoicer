using System;
#nullable enable
using System.Drawing;
using System.Windows.Forms;
//using static System.Net.Mime.MediaTypeNames;

namespace SuperShopInvoicer.Forms
{
    partial class AddPartsForm
    {
        #region Windows Form Designer generated code

        private System.ComponentModel.IContainer? components = null;
        private TextBox txtPartTitle;
        private TextBox txtDistributor;
        private TextBox txtPartNumber;
        private NumericUpDown numQuantity;
        private NumericUpDown numUnitCost;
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
            lbl0.Text = "Part title";
            lbl0.Location = new Point(22, 25);
            lbl0.Size = new Size(410, 20);
            txtPartTitle = new TextBox();
            txtPartTitle.Name = "txtPartTitle";
            txtPartTitle.Location = new Point(22, 47);
            txtPartTitle.Size = new Size(410, 27);
            Controls.Add(lbl0);
            Controls.Add(txtPartTitle);
            var lbl1 = new Label();
            lbl1.Text = "Distributor";
            lbl1.Location = new Point(22, 88);
            lbl1.Size = new Size(410, 20);
            txtDistributor = new TextBox();
            txtDistributor.Name = "txtDistributor";
            txtDistributor.Location = new Point(22, 110);
            txtDistributor.Size = new Size(410, 27);
            Controls.Add(lbl1);
            Controls.Add(txtDistributor);
            var lbl2 = new Label();
            lbl2.Text = "Part number (optional)";
            lbl2.Location = new Point(22, 151);
            lbl2.Size = new Size(410, 20);
            txtPartNumber = new TextBox();
            txtPartNumber.Name = "txtPartNumber";
            txtPartNumber.Location = new Point(22, 173);
            txtPartNumber.Size = new Size(410, 27);
            Controls.Add(lbl2);
            Controls.Add(txtPartNumber);
            var lbl3 = new Label();
            lbl3.Text = "Quantity";
            lbl3.Location = new Point(22, 214);
            lbl3.Size = new Size(410, 20);
            numQuantity = new NumericUpDown();
            numQuantity.Name = "numQuantity";
            numQuantity.Location = new Point(22, 236);
            numQuantity.Size = new Size(410, 27);
            numQuantity.DecimalPlaces = 2;
            numQuantity.Maximum = 1000000M;
            numQuantity.Minimum = 0M;
            numQuantity.ThousandsSeparator = true;
            numQuantity.Value = 1M;
            Controls.Add(lbl3);
            Controls.Add(numQuantity);
            var lbl4 = new Label();
            lbl4.Text = "Unit cost ($)";
            lbl4.Location = new Point(22, 277);
            lbl4.Size = new Size(410, 20);
            numUnitCost = new NumericUpDown();
            numUnitCost.Name = "numUnitCost";
            numUnitCost.Location = new Point(22, 299);
            numUnitCost.Size = new Size(410, 27);
            numUnitCost.DecimalPlaces = 2;
            numUnitCost.Maximum = 1000000M;
            numUnitCost.Minimum = 0M;
            numUnitCost.ThousandsSeparator = true;
            Controls.Add(lbl4);
            Controls.Add(numUnitCost);
            btnAdd = new Button();
            btnAdd.Text = "Add to Work Order";
            btnAdd.Location = new Point(215, 355);
            btnAdd.Size = new Size(135, 34);
            btnAdd.Name = "btnAdd";
            btnAdd.DialogResult = DialogResult.None;
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(358, 355);
            btnCancel.Size = new Size(95, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            AcceptButton = btnAdd;
            CancelButton = btnCancel;
            Text = "Add Parts";
            Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            ClientSize = new Size(475, 413);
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
