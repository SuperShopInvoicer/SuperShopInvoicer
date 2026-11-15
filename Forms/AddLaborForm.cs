using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddLaborForm : Form
    {
        public AddLaborForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            btnAdd.Click += btnAdd_Click;
        }

        public string LaborTitle => txtLaborTitle.Text.Trim();
        public double LaborHours => Convert.ToDouble(numLaborHours.Value);
        public decimal HourlyRate => numHourlyRate.Value;

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtLaborTitle.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please complete the required fields.");
                return;
            }

            try
            {
                // TODO: Need to get the workOrderId for the labor we are adding
                // WorkOrderService.AddLabor(workOrderId, LaborTitle, LaborHours, HourlyRate);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentOutOfRangeException || ex is ArgumentException)
            {
                MessageBox.Show(
                    $"Failed to add labor: {ex.Message}",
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
