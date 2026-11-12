using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Security.Authentication;
using Microsoft.EntityFrameworkCore;

using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            InitializeComponent();
            AcceptButton = btnEnter; // pressing Enter triggers Sign In
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                lblError.Text = "Missing username or password.";
                lblError.Visible = true;
                return;
            }

            try
            {
                var userSession = AccountService.SignIn(username, password);
                AppSession.User = userSession;

                this.Hide();
                new DashboardForm(AppSession.User.Name, AppSession.User.IsAdmin).ShowDialog();
                this.Close();
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show($"Failed to Sign In: {ex.Message}");
                lblError.Text = "Sign In Failed!"; // TODO: We may want a better message here?
                lblError.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected Error: {ex.Message}");
                lblError.Text = "Sign In Failed!"; // TODO: We may want a better message here?
                lblError.Visible = true;
            }
        }
    }
}
