using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class AddLaborForm : Form
    {
        public AddLaborForm()
        {
            InitializeComponent();
            btnAdd.Click += btnAdd_Click;
        }

        public string LaborTitle => txtLaborTitle.Text.Trim();
        public decimal LaborHours => numLaborHours.Value;
        public decimal HourlyRate => numHourlyRate.Value;

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (txtLaborTitle.Text.Trim().Length == 0)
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
