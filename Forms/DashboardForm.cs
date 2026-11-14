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
            ShowInTaskbar = true;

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
            new InProgressForm().ShowDialog(this);
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            new CompletedForm().ShowDialog(this);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchForm().ShowDialog(this);
        }

        private void btnPowerBi_Click(object sender, EventArgs e)
        {
            ReportLauncher.OpenDashboard();
        }

        private void btnUserSettings_Click(object sender, EventArgs e)
        {
            new UserSettingsForm().ShowDialog(this);
        }

        private void btnEditUsers_Click(object sender, EventArgs e)
        {
            new EditUsersForm().ShowDialog(this);
        }
    }
}
