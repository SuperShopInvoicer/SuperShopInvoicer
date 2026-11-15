using System;
using System.Windows.Forms;
using System.Linq;
using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class AddTechnicianForm : Form
    {
        public AddTechnicianForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            btnAdd.Click += btnAdd_Click;
            // Fill in the employee name when a selection is made.
            txtEmployeeNumber.SelectedIndexChanged += EmployeeSelected;
            try
            {
                using var db = DatabaseService.CreateContext();
                txtEmployeeNumber.DisplayMember = "EmployeeNumber";
                txtEmployeeNumber.DataSource = db.Technicians.Where(t => t.IsActive)
                    .OrderBy(t => t.EmployeeNumber).ToList();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); btnAdd.Enabled = false; }
        }

        private void EmployeeSelected(object? sender, EventArgs e)
        {
            Technician? employee = txtEmployeeNumber.SelectedItem as Technician;
            if (employee == null)
            {
                txtFirstName.Text = "";
                txtLastName.Text = "";
            }
            else
            {
                txtFirstName.Text = employee.FirstName;
                txtLastName.Text = employee.LastName;
            }
        }

        public string EmployeeNumber => txtEmployeeNumber.Text.Trim();
        public string FirstName => txtFirstName.Text.Trim();
        public string LastName => txtLastName.Text.Trim();

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtEmployeeNumber.Text.Trim().Length == 0
                || txtFirstName.Text.Trim().Length == 0
                || txtLastName.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }

            try
            {
                // TODO: Need to get the workOrderId for the part we are adding
                //       We can add the technician themselves to the system, but we cant associate the technician with a
                //       work order without the work order id.
                //       We likely also want a separate form for adding technicians into the system and another one for
                //       assocatin them with a work order
                // Only assign an employee who already exists in the database.
                using var db = DatabaseService.CreateContext();
                if (!db.Technicians.Any(t => t.EmployeeNumber == EmployeeNumber && t.IsActive))
                {
                    MessageBox.Show("Select an active employee.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    $"Failed to add technician: {ex.Message}",
                    "Add Labor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unexpected error: {ex.Message}\n\n{ex}",
                    "Add Labor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
    }
}
