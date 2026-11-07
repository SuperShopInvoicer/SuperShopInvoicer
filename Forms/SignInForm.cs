using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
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
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text;

            // TODO (EF Core): AuthenticationService.Login(username, password)
            // Kofi: find the AppUser by username, verify the password hash, reject inactive users (IsActive = false).
            // set LastLoginAt = now. Return the AppUser with Role included
            // Me: remove the dummy admin/employee logins; set AppSession.UserId, Username, and
            // IsAdmin (Role.RoleName == "Admin") from the returned user

            // TEMPORARY DUMMY LOGIN for testing. Replacing with real DB + hashing later
            // -----------------------------------------------------------------------------------------------------
            if (user == "admin" && pass == "admin")
            {
                new DashboardForm(user, true).ShowDialog();
                this.Close();
            }
            else if (user == "employee" && pass == "employee")
            {
                new DashboardForm(user, false).ShowDialog();
                this.Close();
            }
            else
            {
                lblError.Text = "Invalid credentials!";
                lblError.Visible = true;
            }
            // -------------------------------------------------------------------------------

            try
            {
                using var db = DatabaseService.CreateContext();
                var account = db.AppUsers.Include(a => a.Role).FirstOrDefault(a => a.Username == user);
                if (account == null)
                {
                    lblError.Text = "Invalid credentials!";
                    lblError.Visible = true;
                    return;
                }
                if (!account.IsActive)
                {
                    MessageBox.Show("This account is inactive. Please contact an administrator.",
                        "Inactive account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
               
                //Kofi // Replace passwords with a password hash.
                if (account.PasswordHash != pass)
                {
                    lblError.Text = "Invalid credentials!";
                    lblError.Visible = true;
                    return;
                }
                account.LastLoginAt = DateTime.Now;
                db.SaveChanges();
                AppSession.UserId = account.UserId;
                AppSession.Username = account.Username;
                AppSession.IsAdmin = account.Role.RoleName == "Admin";
                Hide();
                new DashboardForm(account.Username, AppSession.IsAdmin).ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to sign in: " + ex.Message);
            }
        }
    }
}
