using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class InvoiceForm : Form
    {
        public InvoiceForm()
        {
            InitializeComponent();
            LoadDummyInvoice();
        }

        // TODO (EF Core): WorkOrderService.GenerateInvoice

        // Kofi: return the Invoice with InvoiceLineItems loaded. Also needed for the future: GetInvoice(invoiceId) for
        // "Open Invoice" from customer/vehicle history (use case)

        // Me: fill header from snapshots + add a Work Order # label grid from InvoiceLineItems
        
        public InvoiceForm(string invoiceNumber, string customer, string vehicle)
        {
            InitializeComponent();
            LoadDummyInvoice();
            lblInvoiceNumber.Text = "Invoice #: " + invoiceNumber;
            lblCustomer.Text = "Customer: " + customer;
            lblVehicle.Text = "Vehicle: " + vehicle;
        }

        private void LoadDummyInvoice()
        {
            dgvLineItems.Rows.Add("Part", "Brake Pads (Front)", "1", "$89.99", "$89.99");
            dgvLineItems.Rows.Add("Part", "Oil Filter", "1", "$12.50", "$12.50");
            dgvLineItems.Rows.Add("Part", "Synthetic Oil 5W-30", "5", "$9.99", "$49.95");
            dgvLineItems.Rows.Add("Labor", "Brake Replacement", "1.5", "$110.00", "$165.00");
            dgvLineItems.Rows.Add("Labor", "Oil Change", "0.5", "$110.00", "$55.00");
            dgvLineItems.Rows.Add("Waste", "Used Oil Disposal", "5", "$2.00", "$10.00");

            lblSubtotal.Text = "Subtotal:  $382.44";
            lblCardFees.Text = "Card Fees:  $13.39";
            lblTotalDue.Text = "Total Due:  $395.83";
            lblAmountPaid.Text = "Amount Paid:  $395.83";
            lblRemaining.Text = "Remaining:  $0.00";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // TODO (Me): print with a PrintDocument (header, line items, totals).
        }

        // Ctrl+P anywhere on the invoice runs the same code as the Print button.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.P))
            {
                btnPrint_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
