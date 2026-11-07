using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text;

            // TODO (EF Core): AuthenticationService.Login(username, password)

            // Kofi: find the AppUser by username, verify the password hash, reject inactive users (IsActive = false).
            // set LastLoginAt = now. Return the AppUser with Role included

            // Me: remove the dummy admin/employee logins; set AppSession.UserId, Username, and
            // IsAdmin (Role.RoleName == "Admin") from the returned user
            if (user == "admin" && pass == "admin")
            {
                AppSession.Username = user;
                AppSession.IsAdmin = true;
                this.Hide(); // don't leave Sign In open behind the Dashboard
                new DashboardForm(user, true).ShowDialog();
                this.Close();
            }
            else if (user == "employee" && pass == "employee")
            {
                AppSession.Username = user;
                AppSession.IsAdmin = false;
                this.Hide(); // don't leave Sign In open behind the Dashboard
                new DashboardForm(user, false).ShowDialog();
                this.Close();
            }
            else
            {
                lblError.Text = "Invalid credentials!";
                lblError.Visible = true;
            }
        }
    }
}
