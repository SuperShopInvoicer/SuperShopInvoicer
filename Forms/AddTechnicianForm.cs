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
                WorkOrderService.AddTechnician(EmployeeNumber, FirstName, LastName);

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
