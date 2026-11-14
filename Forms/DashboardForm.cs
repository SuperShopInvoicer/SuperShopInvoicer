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
        // TODO (Me): AppSession already holds username/isAdmin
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
            // TODO (Me): reset AppSession before closing so the next sign in starts clean ***
            this.Close();
        }

        private void btnInProgress_Click(object sender, EventArgs e)
        {
            new InProgressForm().ShowDialog();
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            new CompletedForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchForm().ShowDialog();
        }

        private void btnPowerBi_Click(object sender, EventArgs e)
        {
            ReportLauncher.OpenDashboard();
        }

        private void btnUserSettings_Click(object sender, EventArgs e)
        {
            new UserSettingsForm().ShowDialog();
        }

        private void btnEditUsers_Click(object sender, EventArgs e)
        {
            new EditUsersForm().ShowDialog();
        }
    }
}
