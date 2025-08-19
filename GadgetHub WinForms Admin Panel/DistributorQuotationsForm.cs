using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class DistributorQuotationsForm : Form
    {
        public DistributorQuotationsForm()
        {
            InitializeComponent();
        }

        private async void DistributorQuotationsForm_Load(object sender, EventArgs e)
        {
            await LoadDistributorQuotationsAsync();
        }

        private async Task LoadDistributorQuotationsAsync()
        {
            try
            {
                HttpClient client = new HttpClient();

                string jwtToken = AppSession.JwtToken;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                string apiUrl = "https://localhost:7017/api/quotations";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                // Deserialize using Newtonsoft.Json
                var quotations = JsonConvert.DeserializeObject<List<DistributorQuotation>>(json);

                dgvQuotations.DataSource = quotations;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading distributor quotations: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }

    public class DistributorQuotation
    {
        [JsonProperty("quotationID")]
        public int QuotationID { get; set; }

        [JsonProperty("requestID")]
        public int RequestID { get; set; }

        [JsonProperty("distributorID")]
        public int DistributorID { get; set; }

        [JsonProperty("quotationDate")]
        public DateTime QuotationDate { get; set; }

        [JsonProperty("pricePerUnit")]
        public decimal PricePerUnit { get; set; }

        [JsonProperty("quantityAvailable")]
        public int QuantityAvailable { get; set; }

        [JsonProperty("estimatedDeliveryDays")]
        public int EstimatedDeliveryDays { get; set; }
    }
}
