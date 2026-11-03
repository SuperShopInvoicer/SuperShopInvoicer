using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
        {
            InitializeComponent();
            AcceptButton = btnSave; // pressing Enter triggers Save
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): call AuthenticationService.CreateAccount(accessCode, username, password).

            // Kofi: check the access code, reject a username that's already taken, hash password and insert the AppUser

            // Me: validate the code is 10 digits before calling
            if (string.IsNullOrWhiteSpace(txtAccessCode.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtVerifyPassword.Text))
            {
                lblError.Text = "Please fill in all fields.";
                lblError.Visible = true;
                return;
            }

            if (txtPassword.Text != txtVerifyPassword.Text)
            {
                lblError.Text = "Passwords do not match. Try again.";
                lblError.Visible = true;
                return;
            }

            lblError.Visible = false;
            MessageBox.Show("Account created (xxxxxxx).", "Create Account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
