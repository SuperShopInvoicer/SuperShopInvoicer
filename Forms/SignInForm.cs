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
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
            string user = txtUserName.Text.Trim();
            string pass = txtPassword.Text;

            // TEMPORARY DUMMY LOGIN for testing. Replacing with real DB + hashing later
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
        }
    }
}
