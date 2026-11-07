using System;
#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    partial class AddLaborForm
    {
        #region Windows Form Designer generated code

        private System.ComponentModel.IContainer? components = null;
        private TextBox txtLaborTitle;
        private NumericUpDown numLaborHours;
        private NumericUpDown numHourlyRate;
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
            lbl0.Text = "Labor title";
            lbl0.Location = new Point(22, 25);
            lbl0.Size = new Size(410, 20);
            txtLaborTitle = new TextBox();
            txtLaborTitle.Name = "txtLaborTitle";
            txtLaborTitle.Location = new Point(22, 47);
            txtLaborTitle.Size = new Size(410, 27);
            Controls.Add(lbl0);
            Controls.Add(txtLaborTitle);
            var lbl1 = new Label();
            lbl1.Text = "Labor hours";
            lbl1.Location = new Point(22, 88);
            lbl1.Size = new Size(410, 20);
            numLaborHours = new NumericUpDown();
            numLaborHours.Name = "numLaborHours";
            numLaborHours.Location = new Point(22, 110);
            numLaborHours.Size = new Size(410, 27);
            numLaborHours.DecimalPlaces = 2;
            numLaborHours.Maximum = 1000000M;
            numLaborHours.Minimum = 0M;
            numLaborHours.ThousandsSeparator = true;
            Controls.Add(lbl1);
            Controls.Add(numLaborHours);
            var lbl2 = new Label();
            lbl2.Text = "Hourly cost ($)";
            lbl2.Location = new Point(22, 151);
            lbl2.Size = new Size(410, 20);
            numHourlyRate = new NumericUpDown();
            numHourlyRate.Name = "numHourlyRate";
            numHourlyRate.Location = new Point(22, 173);
            numHourlyRate.Size = new Size(410, 27);
            numHourlyRate.DecimalPlaces = 2;
            numHourlyRate.Maximum = 1000000M;
            numHourlyRate.Minimum = 0M;
            numHourlyRate.ThousandsSeparator = true;
            Controls.Add(lbl2);
            Controls.Add(numHourlyRate);
            btnAdd = new Button();
            btnAdd.Text = "Add to Work Order";
            btnAdd.Location = new Point(215, 229);
            btnAdd.Size = new Size(135, 34);
            btnAdd.Name = "btnAdd";
            btnAdd.DialogResult = DialogResult.None;
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(358, 229);
            btnCancel.Size = new Size(95, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            Controls.Add(btnAdd);
            Controls.Add(btnCancel);
            AcceptButton = btnAdd;
            CancelButton = btnCancel;
            Text = "Add Labor";
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ClientSize = new Size(475, 287);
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
