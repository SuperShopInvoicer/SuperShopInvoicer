using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddWasteForm : Form
    {
        public AddWasteForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            btnAdd.Click += btnAdd_Click;
        }

        public string WasteTitle => txtWasteTitle.Text.Trim();
        public decimal WasteCost => numWasteCost.Value;

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtWasteTitle.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }

            try
            {
                // TODO: Need to get the workOrderId for the waste we are adding
                // TODO: Need to get the quantity of the waste
                // WorkOrderService.AddWaste(workOrderId, WasteTitle, WasteQuantity, WasteCost);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                MessageBox.Show(
                    $"Failed to add waste: {ex.Message}",
                    "Add Labor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unexpected error: {ex.Message}",
                    "Add Labor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
