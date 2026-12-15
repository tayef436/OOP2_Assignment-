using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ShopEase
{
    /// <summary>Super Admin dashboard: list users, search, filter, approve / suspend.
    /// The controls are in SuperAdminForm.Designer.cs (open the form in Design view).</summary>
    public partial class SuperAdminForm : Form
    {
        private readonly SuperAdmin admin;
        private readonly UserRepository userRepository = new UserRepository();
        private bool ready = false;

        public SuperAdminForm(SuperAdmin admin)
        {
            this.admin = admin;
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + admin.FullName;
            ready = true;
            LoadUsers();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!ready) return;          // ignore events fired while the form is still being created
            LoadUsers();
        }

        // Fills the grid from the database using the search box and the two filters.
        private void LoadUsers()
        {
            try
            {
                dgvUsers.DataSource = userRepository.GetUsers(txtSearch.Text.Trim(), cmbRole.Text, cmbStatus.Text);

                dgvUsers.Columns["UserId"].HeaderText = "ID";
                dgvUsers.Columns["UserId"].FillWeight = 25;
                dgvUsers.Columns["FullName"].HeaderText = "Full name";
                dgvUsers.Columns["Joined"].DefaultCellStyle.Format = "dd-MMM-yyyy";

                lblStats.Text = "Users: " + userRepository.CountUsers() +
                                "     Pending approvals: " + userRepository.CountByStatus("Pending") +
                                "     Platform sales: Tk " + userRepository.PlatformSales().ToString("N2");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pending users are highlighted in yellow.
        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                bool pending = Convert.ToString(row.Cells["Status"].Value) == "Pending";
                row.DefaultCellStyle.BackColor = pending ? Color.FromArgb(255, 250, 205) : Color.White;
            }
        }

        private int SelectedUserId()
        {
            if (dgvUsers.CurrentRow == null)
                return -1;
            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeStatus("Suspended");
        }

        private void ChangeStatus(string newStatus)
        {
            int id = SelectedUserId();
            if (id < 0)
            {
                MessageBox.Show("Select a user first.", "No selection", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            string name = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
            DialogResult answer = MessageBox.Show("Set " + name + " to '" + newStatus + "'?", "Confirm",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (userRepository.ChangeStatus(id, newStatus))
                    LoadUsers();
                else
                    MessageBox.Show("The Super Admin account cannot be changed.", "Not allowed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Logout: close this form. LoginForm's FormClosed handler clears the Session and shows the login again.
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
