using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SuperShopInvoicer.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }
        public DashboardForm(string username, bool isAdmin)
        {
            InitializeComponent();
            lblUserName.Text = username;

            if (!isAdmin)
            {
                btnPowerBi.Visible = false;
                btnEditUsers.Visible = false;
            }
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
