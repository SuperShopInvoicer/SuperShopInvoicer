using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInProgress_Click(object sender, EventArgs e)
        {
            new InProgressForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //new SearchForm().ShowDialog();
        }
    }
}
