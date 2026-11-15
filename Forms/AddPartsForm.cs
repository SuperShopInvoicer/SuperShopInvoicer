using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddPartsForm : Form
    {
        public AddPartsForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            btnAdd.Click += btnAdd_Click;
        }

        public string PartTitle => txtPartTitle.Text.Trim();
        public string Distributor => txtDistributor.Text.Trim();
        public string PartNumber => txtPartNumber.Text.Trim();
        public decimal Quantity => numQuantity.Value;
        public decimal UnitCost => numUnitCost.Value;

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtPartTitle.Text.Trim().Length == 0 || numQuantity.Value <= 0)
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }

            try
            {
                // TODO: Need to get the workOrderId for the part we are adding
                // WorkOrderService.AddPart(workOrderId, PartTitle, Distributor, PartNumber, Quantity, UnitCost);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                MessageBox.Show(
                    $"Failed to add part: {ex.Message}",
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
