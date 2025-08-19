using System;
using System.Windows.Forms;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
        }

        // Method to load a form into panelContent
        private void LoadFormInPanel(Form frm)
        {
            panelContent.BackgroundImage = null;
            panelContent.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(frm);
            frm.Show();
        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            // Example: Load Product Management Form
            ProductManagementForm productForm = new ProductManagementForm();
            LoadFormInPanel(productForm);
        }

        private void btnCustomerOrders_Click(object sender, EventArgs e)
        {
            CustomerOrdersForm ordersForm = new CustomerOrdersForm();
            LoadFormInPanel(ordersForm);
        }

        private void btnDistributorQuotations_Click(object sender, EventArgs e)
        {
            DistributorQuotationsForm quotationsForm = new DistributorQuotationsForm();
            LoadFormInPanel(quotationsForm);
        }

        private void btnDistributorOrders_Click(object sender, EventArgs e)
        {
            DistributorOrdersForm distributorOrdersForm = new DistributorOrdersForm();
            LoadFormInPanel(distributorOrdersForm);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomersForm customersForm = new CustomersForm();
            LoadFormInPanel(customersForm);
        }

        private void btnDistributors_Click(object sender, EventArgs e)
        {
            DistributorsForm distributorsForm = new DistributorsForm();
            LoadFormInPanel(distributorsForm);
        }

        private void btnAdministrators_Click(object sender, EventArgs e)
        {
            AdministratorsForm adminsForm = new AdministratorsForm();
            LoadFormInPanel(adminsForm);
        }
    }
}