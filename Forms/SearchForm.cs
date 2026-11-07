using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            AcceptButton = btnSearch; // pressing Enter causes Search
            lblUserName.Text = AppSession.Username;
            cmbSearchBy.Items.AddRange(new object[] { "Customer Name", "Phone", "Work Order #", "VIN" });
            cmbSearchBy.SelectedIndex = 0;
            // TODO (EF Core): WorkOrderService.Search(field, term)

            // Kofi: return work orders of both statuses matching the field (Customer Name, Phone, Work Order #,  or VIN).
            
            LoadDummyResults();
        }

        private void LoadDummyResults()
        {
            // Search spans every work order: the 4 in-progress and the 5 completed.
            dgvResults.Rows.Add("Open", "1001", "2026-10-24", "Josue Palacios", "2010 Honda Civic SI");
            dgvResults.Rows.Add("In Progress", "1002", "2026-10-24", "Christian Mendoza", "2021 Harley-Davidson");
            dgvResults.Rows.Add("In Progress", "1004", "2026-10-22", "Kofi Mensah", "2024 Tesla Model 3");
            dgvResults.Rows.Add("Open", "1005", "2026-10-23", "Cristiano Ronaldo", "2022 Bugatti Chiron");
            dgvResults.Rows.Add("Completed", "WO-1001", "2026-04-12", "Cristiano Ronaldo", "Bugatti Chiron");
            dgvResults.Rows.Add("Completed", "WO-1002", "2026-05-03", "Cristiano Ronaldo", "Ferrari 488");
            dgvResults.Rows.Add("Completed", "WO-1003", "2026-05-20", "Do Nguyen", "Honda Civic");
            dgvResults.Rows.Add("Completed", "WO-1004", "2026-06-15", "Viet Nguyen", "Toyota Camry");
            dgvResults.Rows.Add("Completed", "WO-1005", "2026-07-02", "Artemio Prieto", "Ford F-150");

            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                string status = row.Cells["colStatus"].Value?.ToString();
                if (status == "Open")
                    row.Cells["colStatus"].Style.BackColor = Color.Gold;
                else if (status == "In Progress")
                    row.Cells["colStatus"].Style.BackColor = Color.LightSkyBlue;
                else if (status == "Completed")
                    row.Cells["colStatus"].Style.BackColor = Color.LightGreen;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): WorkOrderService.Search(cmbSearchBy.Text, txtSearch.Text)

            // Kofi: 

            // Me: block empty search text
        }

        private void dgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO (EF Core): WorkOrderService.GetWorkOrder(workOrderId) is called inside the work order form

            // Kofi: This one should return one WorkOrder with everything the work order screen
            // shows: Customer, Vehicle, WorkOrderParts (with Distributor), WorkOrderLabors (with technician), WorkOrderTechnicians, WorkOrderWastes,
            // Payments, WorkOrderNotes, and Invoice **if one exists

            // Me: pass hidden WorkOrderId, repoint to Christian's form when/if we swap, and re-run the search after it closes
            // Christian's WorkOrderForm needs a WorkOrderForm(int workOrderId) constructor that calls GetWorkOrder.
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvResults.Rows[e.RowIndex];
            string workNumber = row.Cells["colWorkNumber"].Value?.ToString();
            string customer = row.Cells["colCustomerName"].Value?.ToString();
            string vehicle = row.Cells["colVehicleModel"].Value?.ToString();
            string status = row.Cells["colStatus"].Value?.ToString();
            string date = row.Cells["colDate"].Value?.ToString();
            new WorkOrderFormOld(workNumber, customer, vehicle, status, date).ShowDialog();
        }
    }
}
