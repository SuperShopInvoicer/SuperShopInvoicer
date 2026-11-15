using System;
#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    partial class AddTechnicianForm
    {
        #region Windows Form Designer generated code

        private System.ComponentModel.IContainer? components = null;
        private ComboBox txtEmployeeNumber;
        private TextBox txtFirstName;
        private TextBox txtLastName;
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
            lbl0.Text = "Employee number";
            lbl0.Location = new Point(22, 25);
            lbl0.Size = new Size(410, 20);
            txtEmployeeNumber = new ComboBox();
            txtEmployeeNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.Location = new Point(22, 47);
            txtEmployeeNumber.Size = new Size(410, 27);
            Controls.Add(lbl0);
            Controls.Add(txtEmployeeNumber);
            var lbl1 = new Label();
            lbl1.Text = "First name";
            lbl1.Location = new Point(22, 88);
            lbl1.Size = new Size(410, 20);
            txtFirstName = new TextBox();
            txtFirstName.ReadOnly = true;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Location = new Point(22, 110);
            txtFirstName.Size = new Size(410, 27);
            Controls.Add(lbl1);
            Controls.Add(txtFirstName);
            var lbl2 = new Label();
            lbl2.Text = "Last name";
            lbl2.Location = new Point(22, 151);
            lbl2.Size = new Size(410, 20);
            txtLastName = new TextBox();
            txtLastName.ReadOnly = true;
            txtLastName.Name = "txtLastName";
            txtLastName.Location = new Point(22, 173);
            txtLastName.Size = new Size(410, 27);
            Controls.Add(lbl2);
            Controls.Add(txtLastName);
            btnAdd = new Button();
            btnAdd.Text = "Assign Technician";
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
            Text = "Add Technician";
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
