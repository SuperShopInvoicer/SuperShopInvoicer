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

            lblUserName.Text = AppSession.User.Name;
            if (!AppSession.User.IsAdmin)
            {
                btnPowerBi.Visible = false;
                btnEditUsers.Visible = false;
            }
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            AppSession.Reset();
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
