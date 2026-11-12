using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            AcceptButton = btnSearch; // pressing Enter causes Search
            lblUserName.Text = AppSession.User.Name;
            cmbSearchBy.Items.AddRange(new object[] { "Customer Name", "Phone", "Work Order #", "VIN" });
            cmbSearchBy.SelectedIndex = 0;

            // Search again when the employee types or changes the search category.
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbSearchBy.SelectedIndexChanged += cmbSearchBy_SelectedIndexChanged;

            // Show all saved work orders when the search box is empty.
            LoadSearchResults();
        }

        private void LoadSearchResults()
        {
            try
            {
                using var db = DatabaseService.CreateContext();

                // Start with all work orders, including completed ones.
                var orders = db.WorkOrders
                    .Include(w => w.Customer)
                    .Include(w => w.Vehicle)
                    .AsNoTracking();

                string searchText = txtSearch.Text.Trim().ToLower();
                string searchBy = cmbSearchBy.Text;

                if (searchText != "")
                {
                    if (searchBy == "Customer Name")
                    {
                        // Contains allows a first name, last name, or part of either name.
                        orders = orders.Where(w =>
                            (w.Customer.FirstName + " " + w.Customer.LastName)
                            .ToLower().Contains(searchText));
                    }
                    else if (searchBy == "Phone")
                    {
                        // Remove common phone formatting so 678000 also matches 678-000-1005.
                        string numbers = new string(searchText.Where(char.IsDigit).ToArray());
                        if (numbers == "")
                        {
                            dgvResults.Rows.Clear();
                            return;
                        }

                        orders = orders.Where(w => w.Customer.Phone != null &&
                            w.Customer.Phone.Replace("-", "").Replace("(", "")
                                .Replace(")", "").Replace(" ", "")
                                .Replace(".", "").Contains(numbers));
                    }
                    else if (searchBy == "Work Order #")
                    {
                        // Users can enter 20 or WO-20. Partial numbers also work.
                        string number = searchText.Replace("wo-", "").Replace("wo", "").Trim();
                        if (number == "")
                        {
                            dgvResults.Rows.Clear();
                            return;
                        }
                        // Convert to text after loading, since SQL Server EF Core
                        // may not translate every integer-to-string conversion.
                        var matchingOrders = orders.OrderByDescending(w => w.StartedAt).ToList()
                            .Where(w => w.WorkOrderId.ToString().Contains(number)).ToList();
                        ShowOrders(matchingOrders);
                        return;
                    }
                    else if (searchBy == "VIN")
                    {
                        orders = orders.Where(w => w.Vehicle.Vin != null &&
                            w.Vehicle.Vin.ToLower().Contains(searchText));
                    }
                }

                ShowOrders(orders.OrderByDescending(w => w.StartedAt).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to search work orders: " + ex.Message);
            }
        }

        private void ShowOrders(System.Collections.Generic.List<Indy3ShopInvoicing.Models.WorkOrder> orders)
        {
            // Clear the grid before adding the new search results.
            dgvResults.Rows.Clear();

            foreach (var order in orders)
            {
                int rowNumber = dgvResults.Rows.Add();
                DataGridViewRow row = dgvResults.Rows[rowNumber];

                // The hidden ID lets us open the correct work order.
                row.Cells["colWorkOrderId"].Value = order.WorkOrderId;
                row.Cells["colStatus"].Value = order.Status;
                row.Cells["colWorkNumber"].Value = order.WorkOrderId.ToString();
                row.Cells["colDate"].Value = order.StartedAt.ToString("yyyy-MM-dd");
                row.Cells["colCustomerName"].Value =
                    order.Customer.FirstName + " " + order.Customer.LastName;
                row.Cells["colVehicleModel"].Value =
                    order.Vehicle.ModelYear + " " + order.Vehicle.Make + " " + order.Vehicle.Model;

                // Use the same simple status colors as the original form.
                if (order.Status == "Completed")
                    row.Cells["colStatus"].Style.BackColor = Color.LightGreen;
                else if (order.Status == "Open")
                    row.Cells["colStatus"].Style.BackColor = Color.Gold;
                else
                    row.Cells["colStatus"].Style.BackColor = Color.LightSkyBlue;
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            // Filter results every time the search text changes.
            LoadSearchResults();
        }

        private void cmbSearchBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Search using the newly selected category.
            LoadSearchResults();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Me: block empty search text
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Enter something to search for.");
                txtSearch.Focus();
                return;
            }

            LoadSearchResults();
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
            int workOrderId = Convert.ToInt32(row.Cells["colWorkOrderId"].Value);

            // Open the current work order form instead of WorkOrderFormOld.
            using (var form = new WorkOrderForm(workOrderId))
            {
                form.ShowDialog(this);
            }

            // Refresh results in case the employee changed the work order.
            LoadSearchResults();
        }
    }
}
