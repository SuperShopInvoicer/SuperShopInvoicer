using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddTechnicianForm : Form
    {
        public AddTechnicianForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
        }

        public string EmployeeNumber => txtEmployeeNumber.Text.Trim();
        public string FirstName => txtFirstName.Text.Trim();
        public string LastName => txtLastName.Text.Trim();

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtEmployeeNumber.Text.Trim().Length == 0 || txtFirstName.Text.Trim().Length == 0 || txtLastName.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }
            // Kofi do this, // Connect this entry to the database through the main Work Order save process.
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
