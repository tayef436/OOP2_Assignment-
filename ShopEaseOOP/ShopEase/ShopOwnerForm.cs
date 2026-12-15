using System;
using System.Windows.Forms;

namespace ShopEase
{
    /// <summary>Shop Owner dashboard. In Lab 10 this form gets the product CRUD screen.
    /// The controls are in ShopOwnerForm.Designer.cs (open the form in Design view).</summary>
    public partial class ShopOwnerForm : Form
    {
        private readonly ShopOwner owner;

        public ShopOwnerForm(ShopOwner owner)
        {
            this.owner = owner;
            InitializeComponent();

            lblWelcome.Text = "Welcome, " + owner.FullName;
            lblInfo.Text = "Shop Owner Dashboard  -  " + owner.ShopName;
            lblBody.Text = "Logged in as: " + owner.Username + "  (" + owner.Role + ")\n" +
                           "Shop: " + owner.ShopName + "   (ShopId = " + owner.ShopId + ")\n" +
                           "Email: " + owner.Email + "\n\n" +
                           "Product management (add / update / delete) comes in Lab 10.";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
