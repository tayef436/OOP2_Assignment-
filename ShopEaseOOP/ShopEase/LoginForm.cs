using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ShopEase
{
    /// <summary>The first screen. The controls are in LoginForm.Designer.cs (open the form in Design view).</summary>
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // 1) Validate the input BEFORE touching the database
            if (Validator.IsEmpty(txtUsername.Text) || Validator.IsEmpty(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                // 2) Ask the database (parameterized query inside UserRepository)
                string error;
                User user = userRepository.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (attempt " + failedAttempts + " of 3)";
                    txtPassword.Clear();
                    txtPassword.Focus();

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. Please restart the application.";
                    }
                    return;
                }

                // 3) Success: remember the user and open HIS dashboard
                failedAttempts = 0;
                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard();                        // polymorphism decides which form
                dashboard.FormClosed += Dashboard_FormClosed;                   // come back here after logout
                dashboard.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Runs when the dashboard is closed (Logout button or the X button)
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            this.Show();
            txtUsername.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm register = new RegisterForm())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    // Put the new username in the box so the user can log in at once.
                    txtUsername.Text = register.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void lnkTest_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string message;
            bool ok = DbHelper.TestConnection(out message);
            MessageBox.Show(message, "Test connection", MessageBoxButtons.OK,
                            ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
    }
}
