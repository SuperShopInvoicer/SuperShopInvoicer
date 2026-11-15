using System;
using System.Drawing;
using System.Security.Authentication;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class UserSettingsForm : Form
    {
        public UserSettingsForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            lblUsernameValue.Text = "Username: " + AppSession.User.Name;
            lblRoleValue.Text = "Role: " + (AppSession.User.IsAdmin ? "Admin" : "Employee");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrent.Text) ||
                string.IsNullOrWhiteSpace(txtNew.Text) ||
                string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                lblError.ForeColor = Color.Firebrick;
                lblError.Text = "Please fill in all fields.";
                lblError.Visible = true;
                return;
            }

            if (txtNew.Text != txtConfirm.Text)
            {
                lblError.ForeColor = Color.Firebrick;
                lblError.Text = "New passwords do not match.";
                lblError.Visible = true;
                return;
            }

            try
            {
                AccountService.ChangePassword(AppSession.User, txtCurrent.Text, txtNew.Text);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is AuthenticationException)
            {
                MessageBox.Show($"Failed to change password: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}");
            }

            txtCurrent.Clear();
            txtNew.Clear();
            txtConfirm.Clear();
            lblError.ForeColor = Color.ForestGreen;
            lblError.Text = "Password updated.";
            lblError.Visible = true;
        }
    }
}
