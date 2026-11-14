using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class WorkOrderFormOld : Form
    {
        // NOTE: renamed to WorkOrderFormOld so Christian's WorkOrderForm can merge in, being replaced by his 
        private string _workNumber = "1001";
        private string _customer = "Josue Palacios";
        private string _vehicle = "2010 Honda Civic SI";

        public WorkOrderFormOld()
        {
            InitializeComponent();
            lblUserName.Text = AppSession.User.Name;
            SetupColumns();
            LoadHeader("1001", "Josue Palacios", "2010 Honda Civic SI", "In Progress", "2026-10-24");
            LoadDummyData();
            ApplyPermissions("In Progress");
        }

        // TODO (EF Core): WorkOrderService.GetWorkOrder(workOrderId)

        // Kofi: This one should return one WorkOrder with everything the work order screen
        // shows: Customer, Vehicle, WorkOrderParts (with Distributor), WorkOrderLabors (with technician), WorkOrderTechnicians, WorkOrderWastes,
        // Payments, WorkOrderNotes, and Invoice **if one exists.

        public WorkOrderFormOld(string workNumber, string customer, string vehicle, string status, string started)
        {
            InitializeComponent();
            lblUserName.Text = AppSession.User.Name;
            SetupColumns();
            LoadHeader(workNumber, customer, vehicle, status, started);
            LoadDummyData();
            ApplyPermissions(status);
        }

        private void LoadHeader(string workNumber, string customer, string vehicle, string status, string started)
        {
            _workNumber = workNumber;
            _customer = customer;
            _vehicle = vehicle;
            lblTitle.Text = "Work Order #" + workNumber;
            lblCustomer.Text = "Customer: " + customer;
            lblVehicle.Text = "Vehicle: " + vehicle;
            lblStatus.Text = "Status: " + status;
            lblStarted.Text = "Started: " + started;
        }

        private void ApplyPermissions(string status)
        {
            bool isCompleted = (status == "Completed");

            btnGenerateInvoice.Visible = isCompleted;
            btnMarkCompleted.Visible = !isCompleted;

            bool canEdit = !isCompleted || AppSession.User.IsAdmin;
            btnAddItem.Visible = canEdit;
            btnEditItem.Visible = canEdit;
            btnRemoveItem.Visible = canEdit;
        }

        private void SetupColumns()
        {
            dgvParts.Columns.Add("colPartName", "Part Name");
            dgvParts.Columns.Add("colPartNumber", "Part #");
            dgvParts.Columns.Add("colPartQty", "Qty");
            dgvParts.Columns.Add("colPartPrice", "Unit Price");
            dgvParts.Columns.Add("colPartTotal", "Line Total");

            dgvLabor.Columns.Add("colLaborTitle", "Labor");
            dgvLabor.Columns.Add("colLaborHours", "Hours");
            dgvLabor.Columns.Add("colLaborRate", "Hourly Rate");
            dgvLabor.Columns.Add("colLaborTotal", "Line Total");

            dgvWaste.Columns.Add("colWasteTitle", "Waste");
            dgvWaste.Columns.Add("colWasteQty", "Qty");
            dgvWaste.Columns.Add("colWastePrice", "Unit Price");
            dgvWaste.Columns.Add("colWasteTotal", "Line Total");

            dgvPayments.Columns.Add("colPayDate", "Date");
            dgvPayments.Columns.Add("colPayType", "Type");
            dgvPayments.Columns.Add("colPayAmount", "Amount");
            dgvPayments.Columns.Add("colPayFee", "Card Fee");
            dgvPayments.Columns.Add("colPayCharged", "Total Charged");
        }

        private void LoadDummyData()
        {
            // TODO (EF Core): load this order's real parts/labor/waste/payments and totals from the services
            dgvParts.Rows.Add("Brake Pads (Front)", "BP-4471", "1", "$89.99", "$89.99");
            dgvParts.Rows.Add("Oil Filter", "OF-220", "1", "$12.50", "$12.50");
            dgvParts.Rows.Add("Synthetic Oil 5W-30", "OIL-530", "5", "$9.99", "$49.95");

            dgvLabor.Rows.Add("Brake Replacement", "1.5", "$110.00", "$165.00");
            dgvLabor.Rows.Add("Oil Change", "0.5", "$110.00", "$55.00");

            dgvWaste.Rows.Add("Used Oil Disposal", "5", "$2.00", "$10.00");

            dgvPayments.Rows.Add("2026-10-24", "Card", "$200.00", "$7.00", "$207.00");

            lblSubtotal.Text = "Subtotal:  $382.44";
            lblCardFees.Text = "Card Fees:  $7.00";
            lblTotalDue.Text = "Total Due:  $389.44";
            lblAmountPaid.Text = "Amount Paid:  $207.00";
            lblRemaining.Text = "Remaining:  $182.44";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.AddPart/AddLabor/AddWaste (Update.../Remove... for Edit/Remove)

            // Kofi: save the line, then recalculate the work order's Subtotal and TotalDue. Return the updated order.

        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.UpdatePart/UpdateLabor/UpdateWaste. See Add Item comment ^^^
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.RemovePart/RemoveLabor/RemoveWaste. See Add Item comment ^^^
        }

        private void btnMarkCompleted_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.MarkCompleted(workOrderId)

            // Kofi: refuse unless remaining balance is $0
            // Me: show the refusal message if balance isn't 0
        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.GenerateInvoice(workOrderId, AppSession.User.Id). Same as CompletedForm.

            // Kofi: function will need to build an Invoice for that work order. Snapshot customer name, phone, vehicle
            // description, VIN, plus Subtotal, CardFees, TotalDue, AmountPaid, RemainingBalance.
            // When generated an InvoiceNumber and InvoiceDate and possibly time should be created/recorded. One invoice per work order so if it already
            // exists, return the existing one.

            // Me: pass the returned Invoice to InvoiceForm.
            new InvoiceForm("INV-" + _workNumber, _customer, _vehicle).ShowDialog();
        }
    }
}
