using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class CustomerOrdersForm : Form
    {
        private readonly string apiBaseUrl = "https://localhost:7017/api/";
        private readonly string jwtToken;

        public CustomerOrdersForm()
        {
            InitializeComponent();
            jwtToken = AppSession.JwtToken;
        }

        private async void CustomerOrdersForm_Load(object sender, EventArgs e)
        {
            await LoadCustomerOrders();
        }

        private async Task LoadCustomerOrders()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiBaseUrl);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                    HttpResponseMessage response = await client.GetAsync("customerorders");
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();
                    var orders = JsonConvert.DeserializeObject<List<CustomerOrder>>(json);

                    dgvCustomerOrders.DataSource = orders;
                    FormatGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching orders: {ex.Message}");
            }
        }

        private void FormatGrid()
        {
            dgvCustomerOrders.Columns["OrderId"].HeaderText = "Order ID";
            dgvCustomerOrders.Columns["customerId"].HeaderText = "Customer ID";
            dgvCustomerOrders.Columns["Status"].HeaderText = "Status";
            dgvCustomerOrders.Columns["TotalAmount"].HeaderText = "Total Amount";
            dgvCustomerOrders.Columns["EstimatedDeliveryDate"].HeaderText = "Estimated Delivery";

            dgvCustomerOrders.Columns["OrderId"].Width = 80;
            dgvCustomerOrders.Columns["customerId"].Width = 200;
            dgvCustomerOrders.Columns["Status"].Width = 120;
            dgvCustomerOrders.Columns["TotalAmount"].Width = 100;
            dgvCustomerOrders.Columns["EstimatedDeliveryDate"].Width = 150;

            dgvCustomerOrders.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvCustomerOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvCustomerOrders.Columns["Status"].DefaultCellStyle.ForeColor = Color.Black;
            foreach (DataGridViewRow row in dgvCustomerOrders.Rows)
            {
                if (row.Cells["Status"].Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();
                    switch (status)
                    {
                        case "Pending":
                            row.Cells["Status"].Style.BackColor = Color.Goldenrod;
                            break;
                        case "Processing":
                            row.Cells["Status"].Style.BackColor = Color.DodgerBlue;
                            break;
                        case "Completed":
                            row.Cells["Status"].Style.BackColor = Color.ForestGreen;
                            break;
                        case "Cancelled":
                            row.Cells["Status"].Style.BackColor = Color.Firebrick;
                            break;
                        case "Confirmed":
                            row.Cells["Status"].Style.BackColor = Color.LightGreen;
                            break;
                    }
                }
            }
        }
    }

    public class CustomerOrder
    {
        public int OrderId { get; set; }
        public string CustomerId { get; set; }
        public string Status { get; set; }
        public string TotalAmount { get; set; }
        public string EstimatedDeliveryDate { get; set; }
    }
}
