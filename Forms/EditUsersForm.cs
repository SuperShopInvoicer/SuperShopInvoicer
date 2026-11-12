using System;
using System.Windows.Forms;

namespace SuperShopInvoicer.Forms
{
    public partial class EditUsersForm : Form
    {
        public EditUsersForm()
        {
            InitializeComponent();
            lblUserName.Text = AppSession.User.Name;
            // TODO (EF Core): AuthenticationService.GetAllUsers()

            // Kofi: return all AppUsers with their Role included, sorted by username

            // Me: rename LoadDummyUsers to LoadUsers, add hidden colUserId column, fill the grid from Username
          
            LoadDummyUsers();
        }

        private void LoadDummyUsers()
        {
            dgvUsers.Rows.Add("jpalacios", "Admin", "Yes", "2026-09-01", "2026-11-02");
            dgvUsers.Rows.Add("cmckenzie", "Admin", "Yes", "2026-09-01", "2026-11-01");
            dgvUsers.Rows.Add("khannam", "Admin", "Yes", "2026-09-05", "2026-10-30");
            dgvUsers.Rows.Add("sbaker", "Employee", "Yes", "2026-10-01", "2026-11-02");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): AuthenticationService.UpdateUser(userId, newUsername, newPassword). Use case: change any user's name/password.

            // Kofi: load the AppUser, reject a username that's already taken

            // Me: popup with username + new password + verify + read userId from
            // hidden colUserId. Grid should reload
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            // TODO (EF Core): AuthenticationService.DeactivateUser(userId). Soft delete so work orders,
            // invoices, and payments that point to this user keep their history. Admin only

            // Kofi: refuse if the target is an Admin

            // Also for Login: reject inactive users and set LastLoginAt on each successful sign in.

            // Me: test run when implemented
        }
    }
}
