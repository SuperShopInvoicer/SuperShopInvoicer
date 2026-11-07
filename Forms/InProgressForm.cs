using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class InProgressForm : Form
    {
        // TODO (Me): Add, Remove, Open, and Power BI have no Click handlers yet
        public InProgressForm()
        {
            InitializeComponent();
            lblUserName.Text = AppSession.Username;
            if (!AppSession.IsAdmin) btnPowerBi.Visible = false;
            // TODO (EF Core): WorkOrderService.GetInProgress()

            // Kofi: return work orders with Status = In Progress
           
            // Me: rename LoadDummyWorkOrders to LoadInProgressOrders and add hidden colWorkOrderId.
            // Must slit vehicle into Year/Make/Model columns (Christian).
            LoadDummyWorkOrders(); //TEMPORARY
        }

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

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            new CompletedForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchForm().ShowDialog();
        }

        private void dgvWorkOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO (EF Core): WorkOrderService.GetWorkOrder(workOrderId)

            // Kofi: same GetWorkOrder as CompletedForm (Customer, Vehicle, lines, Payments, Notes, Invoice).

            // Me: Same Same

           
            if (e.RowIndex < 0) return; // ignore header clicks
            DataGridViewRow row = dgvWorkOrders.Rows[e.RowIndex];
            string workNumber = row.Cells["colWorkNumber"].Value?.ToString();
            string customer = row.Cells["colCustomerName"].Value?.ToString();
            string vehicle = row.Cells["colVehicleModel"].Value?.ToString();
            string status = row.Cells["colStatus"].Value?.ToString();
            string started = row.Cells["colDateStart"].Value?.ToString();
            new WorkOrderFormOld(workNumber, customer, vehicle, status, started).ShowDialog();
        }
    }
}
