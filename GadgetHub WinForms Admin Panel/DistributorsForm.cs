using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class DistributorsForm : Form
    {
        public DistributorsForm()
        {
            InitializeComponent();
        }

        private async void DistributorsForm_Load(object sender, EventArgs e)
        {
            await LoadDistributorsAsync();
        }

        private async Task LoadDistributorsAsync()
        {
            try
            {
                HttpClient client = new HttpClient();

                // Add JWT token to headers
                string jwtToken = AppSession.JwtToken;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                // Replace with your real API URL
                string apiUrl = "https://localhost:7017/api/distributors";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var distributors = JsonConvert.DeserializeObject<List<Distributor>>(json);

                dgvDistributors.DataSource = distributors;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading distributors: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class Distributor
    {
        [JsonProperty("distributorID")]
        public int DistributorID { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("contactNumber")]
        public string ContactNumber { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }
}
