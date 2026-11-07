using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddPartsForm : Form
    {
        public AddPartsForm()
        {
            InitializeComponent();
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
            // Kofi do this, // Connect this entry to the database through the main Work Order save process.
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
