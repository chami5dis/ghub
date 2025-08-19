using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class DistributorOrdersForm : Form
    {
        public DistributorOrdersForm()
        {
            InitializeComponent();
        }

        private async void DistributorOrdersForm_Load(object sender, EventArgs e)
        {
            await LoadDistributorOrdersAsync();
        }

        private async Task LoadDistributorOrdersAsync()
        {
            try
            {
                HttpClient client = new HttpClient();

                // Attach JWT token from AppSession
                string jwtToken = AppSession.JwtToken;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                // Replace with your actual API endpoint
                string apiUrl = "https://localhost:7017/api/distributororders";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var orders = JsonConvert.DeserializeObject<List<DistributorOrder>>(json);

                dgvDistributorOrders.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading distributor orders: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class DistributorOrder
    {
        [JsonProperty("distributorOrderID")]
        public int DistributorOrderID { get; set; }

        [JsonProperty("quotationID")]
        public int QuotationID { get; set; }

        [JsonProperty("distributorID")]
        public int DistributorID { get; set; }

        [JsonProperty("productID")]
        public int ProductID { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("customerOrderID")]
        public int CustomerOrderID { get; set; }

        [JsonProperty("orderDate")]
        public DateTime OrderDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("distributorOrderRef")]
        public string DistributorOrderRef { get; set; }
    }
}
