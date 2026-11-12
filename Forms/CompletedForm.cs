using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class CompletedForm : Form
    {
        public CompletedForm()
        {
            InitializeComponent();
            lblUserName.Text = AppSession.User.Name;
            if (!AppSession.User.IsAdmin) btnPowerBi.Visible = false;
            colStatus.DefaultCellStyle.BackColor = Color.LightGreen;
            // TODO (EF Core): replace with WorkOrderService.GetCompleted() which will fetch all work orders with completed status, organized by date completed
            LoadCompletedOrders();
            Activated += (s, e) => LoadCompletedOrders();
        }

        // TODO (Me, EF Core branch): need to add a hidden colWorkOrderId column in the Designer
        // so buttons and double-click read the int from colWorkOrderId. Services take the int ID, not "WO-xxxx"
       
        /* --------------------------------------------------------------------------------------------------------
        //private void LoadDummyCompletedOrders() // To be changed
        //{
        //    dgvWorkOrders.Rows.Add("Completed", "WO-1001", "2026-04-12", "Cristiano Ronaldo", "Bugatti Chiron");
        //    dgvWorkOrders.Rows.Add("Completed", "WO-1002", "2026-05-03", "Cristiano Ronaldo", "Ferrari 488");
        //    dgvWorkOrders.Rows.Add("Completed", "WO-1003", "2026-05-20", "Do Nguyen", "Honda Civic");
        //    dgvWorkOrders.Rows.Add("Completed", "WO-1004", "2026-06-15", "Viet Nguyen", "Toyota Camry");
        //    dgvWorkOrders.Rows.Add("Completed", "WO-1005", "2026-07-02", "Artemio Prieto", "Ford F-150");
        //}
        ------------------------------------------------------------------------------------------------------------------> */

        // LoadCompletedOrders() should only read the DB not update it to get real data rather than the hardcoded stuff. 
        private void LoadCompletedOrders()
        {
            try
            {
                using var db = DatabaseService.CreateContext();
                var orders = db.WorkOrders.Include(w => w.Customer).Include(w => w.Vehicle)
                    .Where(w => w.Status == "Completed").OrderByDescending(w => w.CompletedAt).ToList();
                dgvWorkOrders.Rows.Clear();
                foreach (var order in orders)
                    dgvWorkOrders.Rows.Add("Completed", order.WorkOrderId.ToString(),
                        order.CompletedAt?.ToString("yyyy-MM-dd") ?? "",
                        order.Customer.FirstName + " " + order.Customer.LastName,
                        order.Vehicle.Model ?? "");
            }
            catch (Exception ex) { MessageBox.Show("Unable to load completed orders: " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInProgress_Click(object sender, EventArgs e)
        {
            new InProgressForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchForm().ShowDialog();
        }

        private void btnPowerBi_Click(object sender, EventArgs e)
        {
            // TODO (Power BI): launch the Power BI report whenever completed
        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.GenerateInvoice(workOrderId, AppSession.User.Id)

            // Kofi: function will need to build an Invoice for that work order. Snapshot customer name, phone, vehicle
            // description, VIN, plus Subtotal, CardFees, TotalDue, AmountPaid, RemainingBalance.
            // When generated an InvoiceNumber and InvoiceDate and possibly time should be created/recorded. One invoice per work order so if it already
            // exists, return the existing one.

            // Me: read workOrderId from the hidden colWorkOrderId column (not "WO-1001"!!!). Add UserId to
            // AppSession and set it at sign in. Pass the returned Invoice to InvoiceForm
            if (dgvWorkOrders.CurrentRow == null) return;
            DataGridViewRow row = dgvWorkOrders.CurrentRow;
            string wo = row.Cells["colWorkNumber"].Value?.ToString();
            string customer = row.Cells["colCustomerName"].Value?.ToString();
            string vehicle = row.Cells["colVehicleModel"].Value?.ToString();
            new InvoiceForm("INV-" + wo, customer, vehicle).ShowDialog();
        }

        private void dgvWorkOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO (EF Core): WorkOrderService.GetWorkOrder(workOrderId) 

            // Kofi: This one should return one WorkOrder with everything the work order screen
            // shows: Customer, Vehicle, WorkOrderParts (with Distributor), WorkOrderLabors (with technician), WorkOrderTechnicians, WorkOrderWastes,
            // Payments, WorkOrderNotes, and Invoice **if one exists.

            // Me: pass hidden WorkOrderId. The work order form
            // loads its own data via WorkOrderService.GetWorkOrder(workOrderId).
            // Repoint to Christian's form when/if we swap.




            if (e.RowIndex < 0) return; // ignore header clicks
            DataGridViewRow row = dgvWorkOrders.Rows[e.RowIndex];
            string workNumber = row.Cells["colWorkNumber"].Value?.ToString();
            string customer = row.Cells["colCustomerName"].Value?.ToString();
            string vehicle = row.Cells["colVehicleModel"].Value?.ToString();
            string status = row.Cells["colStatus"].Value?.ToString();
            string date = row.Cells["colDateCompleted"].Value?.ToString();
            if (int.TryParse(workNumber, out int workOrderId))
            {
                using var form = new WorkOrderForm(workOrderId);
                form.ShowDialog(this);
                LoadCompletedOrders();
            }
        }
    }
}
