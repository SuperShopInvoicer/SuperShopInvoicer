using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddWasteForm : Form
    {
        public AddWasteForm()
        {
            InitializeComponent();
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
            // Kofi do this, // Connect this entry to the database through the main Work Order save process.
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
