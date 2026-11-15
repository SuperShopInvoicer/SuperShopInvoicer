using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class EditUsersForm : Form
    {
        public EditUsersForm()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            lblUserName.Text = AppSession.User.Name;

            // Me: rename LoadDummyUsers to LoadUsers, add hidden colUserId column, fill the grid from Username
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                foreach (var appUser in AccountService.GetAllAppUsers())
                {
                    dgvUsers.Rows.Add(
                        appUser.Username,
                        appUser.Role.RoleName,
                        appUser.IsActive ? "Yes" : "No",
                        appUser.CreatedAt.ToString("yyyy-MM-dd"),
                        appUser.LastLoginAt?.ToString("yyyy-MM-dd") ?? ""
                    );
                }
            }
            catch (Exception ex) { MessageBox.Show($"Unexpected error: {ex.Message}"); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): Use case: change any user's name/password.
            // AccountService.UpdateUser(AppSession.User, userId, newUsername, newPassword);

            // Me: popup with username + new password + verify + read userId from
            // hidden colUserId. Grid should reload
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): Soft delete so work orders, invoices, and payments that point to this user keep their
            //                 history. Admin only
            // AccountService.SetUserActiveStatus(userId, false); // Deactivate
            // AccountService.SetUserActiveStatus(userId, true); // Activate

            // Me: test run when implemented
        }
    }
}
