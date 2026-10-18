using System;
using System.Linq;
using System.Windows.Forms;
using Indy3ShopInvoicing.Services;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Test the database connection when the form opens.
            TestDatabaseConnection();
        }
        //public Form1()
        //{
        //    InitializeComponent();

        //    MessageBox.Show(
        //        "Form1 is running!",
        //        "Test",
        //        MessageBoxButtons.OK,
        //        MessageBoxIcon.Information);
        //}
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
    }
}
