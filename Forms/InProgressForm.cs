
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Indy3ShopInvoicing.Services;

namespace SuperShopInvoicer.Forms
{
    public partial class InProgressForm : Form
    {
        public InProgressForm()
        {
            InitializeComponent();

            // Display the username of the person who is signed in.
            lblUserName.Text = AppSession.Username;

            /*
            if (!AppSession.IsAdmin) btnPowerBi.Visible = false;
            // TODO (EF Core): WorkOrderService.GetInProgress()

            // Kofi: return work orders with Status = In Progress

            // Me: rename LoadDummyWorkOrders to LoadInProgressOrders and add hidden colWorkOrderId.
            // Must slit vehicle into Year/Make/Model columns (Christian).
            LoadDummyWorkOrders(); //TEMPORARY
            */

            // Only admins can see the Power BI button.
            if (!AppSession.IsAdmin)
            {
                btnPowerBi.Visible = false;
            }

            // Load the work orders from the database.
            LoadInProgressOrders();
        }

        /*
        -----------------------------------------------------------------------------
        private void LoadDummyWorkOrders() // To be edited
        {
            dgvWorkOrders.Rows.Add("Open", "1001", "2026-10-24", "Josue Palacios", "2010 Honda Civic SI");
            dgvWorkOrders.Rows.Add("In Progress", "1002", "2026-10-24", "Christian Mendoza", "2021 Harley-Davidson");
            dgvWorkOrders.Rows.Add("In Progress", "1004", "2026-10-22", "Kofi Mensah", "2024 Tesla Model 3");
            dgvWorkOrders.Rows.Add("Open", "1005", "2026-10-23", "Cristiano Ronaldo", "2022 Bugatti Chiron");

            foreach (DataGridViewRow row in dgvWorkOrders.Rows)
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
        -----------------------------------------------------------------------------
        */

        private void LoadInProgressOrders()
        {
            try
            {
                // Connect to the database.
                using var db = DatabaseService.CreateContext();

                // Get work orders that are not completed or cancelled.
                // Also load the customer and vehicle information.
                var orders = db.WorkOrders
                    .Include(w => w.Customer)
                    .Include(w => w.Vehicle)
                    .Where(w => w.Status != "Completed"
                             && w.Status != "Cancelled")
                    .OrderByDescending(w => w.StartedAt)
                    .ToList();

                // Clear old rows so the list does not have duplicates.
                dgvWorkOrders.Rows.Clear();

                foreach (var order in orders)
                {
                    // Get the status pin saved with this work order.
                    // Blue is the default.
                    string pin = order.StatusPin ?? "In Progress";
                    string status = "🔵 " + order.Status;

                    // Pick the correct emoji for the status pin.
                    if (pin == "Waiting on Part" || pin == "Yellow")
                    {
                        status = "🟡 " + order.Status;
                    }
                    else if (pin == "Quote" || pin == "Purple")
                    {
                        status = "🟣 " + order.Status;
                    }
                    else if (pin == "Waiting for Pickup" || pin == "Green")
                    {
                        status = "🟢 " + order.Status;
                    }
                    else if (pin == "Pinned" || pin == "Red")
                    {
                        status = "🔴 " + order.Status;
                    }

                    // Add a new row to the work order list.
                    int rowIndex = dgvWorkOrders.Rows.Add();

                    DataGridViewRow row = dgvWorkOrders.Rows[rowIndex];

                    // Store the database ID in a hidden column.
                    // This ID is used when opening or removing an order.
                    row.Cells["colWorkOrderId"].Value = order.WorkOrderId;

                    // Display the work order information.
                    row.Cells["colStatus"].Value = status;
                    row.Cells["colWorkNumber"].Value = order.WorkOrderId.ToString();

                    row.Cells["colDateStart"].Value =
                        order.StartedAt.ToString("yyyy-MM-dd");

                    row.Cells["colCustomerName"].Value =
                        order.Customer.FirstName + " " + order.Customer.LastName;

                    row.Cells["colCustomerPhone"].Value =
                        order.Customer.Phone;

                    // The Designer uses colModelYear, not colVehicleYear.
                    row.Cells["colModelYear"].Value =
                        order.Vehicle.ModelYear;

                    // Display only the model in the Vehicle Model column.
                    row.Cells["colVehicleModel"].Value =
                        order.Vehicle.Model;

                    // Change the background color of the status cell.
                    if (pin == "Waiting on Part" || pin == "Yellow")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.Gold;
                    }
                    else if (pin == "Quote" || pin == "Purple")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.Plum;
                    }
                    else if (pin == "Waiting for Pickup" || pin == "Green")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightGreen;
                    }
                    else if (pin == "Pinned" || pin == "Red")
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        row.Cells["colStatus"].Style.BackColor = Color.LightSkyBlue;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load work orders: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close this form and return to the previous window.
            this.Close();
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            // Open the completed work orders form.
            new CompletedForm().ShowDialog();

            // Refresh the list when the completed form closes.
            LoadInProgressOrders();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Open the search form.
            new SearchForm().ShowDialog();
        }

        private void btnPowerBi_Click(object sender, EventArgs e)
        {
            ReportLauncher.OpenDashboard();
        }

        private void dgvWorkOrders_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Do nothing if the column header was double-clicked.
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvWorkOrders.Rows[e.RowIndex];

            // Get the selected work order's database ID.
            int workOrderId = Convert.ToInt32(
                row.Cells["colWorkOrderId"].Value);

            OpenWorkOrder(workOrderId);
        }

        private void OpenWorkOrder(int workOrderId)
        {
            // Open the work order form with the selected order's ID.
            // WorkOrderForm uses this ID to load the saved information.
            using (var form = new WorkOrderForm(workOrderId))
            {
                form.ShowDialog();
            }

            // Refresh the list after closing the work order.
            LoadInProgressOrders();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            // Make sure a work order is selected.
            if (dgvWorkOrders.CurrentRow == null)
            {
                MessageBox.Show("Please select a work order.");
                return;
            }

            // Get the ID of the selected work order.
            int workOrderId = Convert.ToInt32(
                dgvWorkOrders.CurrentRow.Cells["colWorkOrderId"].Value);

            OpenWorkOrder(workOrderId);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Open a blank work order form to create a new order.
            using (var form = new WorkOrderForm())
            {
                form.ShowDialog();
            }

            // Reload the list to show any newly saved work orders.
            LoadInProgressOrders();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Make sure a work order is selected.
            if (dgvWorkOrders.CurrentRow == null)
            {
                MessageBox.Show("Please select a work order.");
                return;
            }

            int workOrderId = Convert.ToInt32(
                dgvWorkOrders.CurrentRow.Cells["colWorkOrderId"].Value);

            // Ask the user to confirm before removing anything.
            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this work order?",
                "Remove Work Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Connect to the database.
                using var db = DatabaseService.CreateContext();

                // Find the work order using its ID.
                var order = db.WorkOrders
                    .FirstOrDefault(w => w.WorkOrderId == workOrderId);

                if (order == null)
                {
                    MessageBox.Show("Work order not found.");
                    return;
                }

                // TODO (EF Core): Remove related work order records
                // before deleting the work order itself.

                // The work order may have parts, labor, payments,
                // notes, and other records connected to it.
                // These must be handled before deleting the order.

                MessageBox.Show(
                    "Removal is not finished yet. Related records " +
                    "must be handled before deleting this work order.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to remove work order: " + ex.Message);
            }
        }
    }
}
