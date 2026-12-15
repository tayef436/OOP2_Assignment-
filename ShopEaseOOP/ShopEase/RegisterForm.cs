using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ShopEase
{
    /// <summary>Registration dialog: ErrorProvider validation + duplicate checks + insert.
    /// The controls are in RegisterForm.Designer.cs (open the form in Design view).</summary>
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        // The login form reads this after the dialog closes with OK.
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOwner = cmbRole.Text == "ShopOwner";
            grpShop.Enabled = isOwner;
            if (!isOwner)
            {
                txtShopName.Clear();
                cmbLocation.SelectedIndex = -1;
                errorProvider.SetError(txtShopName, "");
                errorProvider.SetError(cmbLocation, "");
            }
        }

        // Shows a red icon next to the control and remembers that something is wrong.
        private bool Fail(Control control, string message)
        {
            errorProvider.SetError(control, message);
            return false;
        }

        private bool ValidateInputs()
        {
            // clear old errors first
            foreach (Control c in new Control[] { txtFullName, txtUsername, txtEmail, txtPhone,
                                                  txtPassword, txtConfirm, txtShopName, cmbLocation })
                errorProvider.SetError(c, "");

            bool ok = true;

            if (Validator.IsEmpty(txtFullName.Text))
                ok = Fail(txtFullName, "Full name is required.");

            if (!Validator.IsValidUsername(txtUsername.Text))
                ok = Fail(txtUsername, "3-30 characters: letters, digits or underscore.");

            if (!Validator.IsValidEmail(txtEmail.Text))
                ok = Fail(txtEmail, "Enter a valid email, e.g. name@gmail.com");

            if (!Validator.IsValidPhone(txtPhone.Text))
                ok = Fail(txtPhone, "Enter an 11-digit number starting with 01.");

            if (!Validator.HasMinLength(txtPassword.Text, 6))
                ok = Fail(txtPassword, "Password must have at least 6 characters.");

            if (txtConfirm.Text != txtPassword.Text)
                ok = Fail(txtConfirm, "The two passwords do not match.");

            if (cmbRole.Text == "ShopOwner")
            {
                if (Validator.IsEmpty(txtShopName.Text))
                    ok = Fail(txtShopName, "Shop name is required for shop owners.");
                if (cmbLocation.SelectedIndex < 0)
                    ok = Fail(cmbLocation, "Choose a location.");
            }

            return ok;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string username = txtUsername.Text.Trim();
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(txtEmail.Text.Trim()))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }

                bool isOwner = cmbRole.Text == "ShopOwner";
                userRepository.Register(txtFullName.Text.Trim(), username, txtPassword.Text,
                                        txtEmail.Text.Trim(), txtPhone.Text.Trim(), cmbRole.Text,
                                        isOwner ? txtShopName.Text.Trim() : null,
                                        isOwner ? cmbLocation.Text : null);

                string message = isOwner
                    ? "Account created. The Super Admin must approve your shop before you can log in."
                    : "Account created. You can log in now.";
                MessageBox.Show(message, "Registration successful",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                this.DialogResult = DialogResult.OK;               // closes the dialog
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
