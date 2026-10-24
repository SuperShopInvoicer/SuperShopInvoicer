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
            if ((user == "Uggers69" && pass == "BowlingBall123") ||
                (user == "employee" && pass == "employee"))
            {
                var dash = new DashboardForm();
                dash.ShowDialog();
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
