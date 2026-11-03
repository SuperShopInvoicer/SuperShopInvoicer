using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using System.Linq;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();

            // Check the database connection when the app starts.
            TestDatabaseConnection();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using var db = DatabaseService.CreateContext();
                var customerCount = db.Customers.Count();

                MessageBox.Show(
                    $"Database connection successful!\nCustomers found: {customerCount}",
                    "Database Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            var signIn = new SignInForm();
            this.Hide(); // don't leave Welcome open behind Sign In / Dashboard
            signIn.ShowDialog();
            this.Show(); // back to Welcome after Cancel or Sign Out
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            var createAccount = new CreateAccountForm();
            createAccount.ShowDialog();
        }
    }
}