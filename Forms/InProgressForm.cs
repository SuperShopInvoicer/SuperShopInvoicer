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
        public InProgressForm()
        {
            InitializeComponent();
            LoadDummyWorkOrders(); //TEMPORARY
        }

        private void LoadDummyWorkOrders()
        {
            dgvWorkOrders.Rows.Add("Open", "1001", "2026-10-24", "Josue Palacios", "2010 Honda Civic SI");
            dgvWorkOrders.Rows.Add("In Progress", "1002", "2026-10-24", "Christian Mendoza", "2021 Harley-Davidson");
            dgvWorkOrders.Rows.Add("In Progress", "1004", "2026-10-22", "Kofi Mensah", "2024 Tesla Model 3");
            dgvWorkOrders.Rows.Add("Open", "1005", "2026-10-23", "Cristiano Ronaldo", "2022 Bugatti Chiron");
            dgvWorkOrders.Rows.Add("Completed", "1003", "2026-10-24", "Malachi Johnson", "2018 Lexus IS350");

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //new SearchForm().ShowDialog();
        }
    }
}
