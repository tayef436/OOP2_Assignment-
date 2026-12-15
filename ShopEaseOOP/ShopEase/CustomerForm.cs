using System;
using System.Windows.Forms;

namespace ShopEase
{
    /// <summary>Customer dashboard. In Labs 11-12 this form gets search, cart and checkout.
    /// The controls are in CustomerForm.Designer.cs (open the form in Design view).</summary>
    public partial class CustomerForm : Form
    {
        private readonly Customer customer;

        public CustomerForm(Customer customer)
        {
            this.customer = customer;
            InitializeComponent();

            lblWelcome.Text = "Welcome, " + customer.FullName;
            lblBody.Text = "Logged in as: " + customer.Username + "  (" + customer.Role + ")\n" +
                           "Email: " + customer.Email + "\n\n" +
                           "Browse, search, cart and checkout come in Labs 11-12.";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
