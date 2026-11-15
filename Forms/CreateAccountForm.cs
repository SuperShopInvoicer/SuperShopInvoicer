using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Authentication;
using System.Text;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            AcceptButton = btnSave; // pressing Enter triggers Save
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Me: validate the code is 10 digits before calling
            // Kofi: ^ unsure if this is necessary, if the access code isn't long enough it won't be found anyway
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

            // TODO: Add UI Form to generate access codes
            try
            {
                var userId = AccountService.CreateAccount(txtAccessCode.Text, txtUserName.Text, txtPassword.Text);

                lblError.Visible = false;
                MessageBox.Show(
                    $"Account created (UserID: {userId}).",
                    "Create Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show(
                    $"Failed to create user: {ex.Message}",
                    "Create Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unexpected error: {ex.Message}).",
                    "Create Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }
        }
    }
}
