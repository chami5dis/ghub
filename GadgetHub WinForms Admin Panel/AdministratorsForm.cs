using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class AdministratorsForm : Form
    {
        public AdministratorsForm()
        {
            InitializeComponent();
        }

        private async void AdministratorsForm_Load(object sender, EventArgs e)
        {
            await LoadAdministratorsAsync();
        }

        private async Task LoadAdministratorsAsync()
        {
            try
            {
                HttpClient client = new HttpClient();

                // JWT Authorization Header
                string jwtToken = AppSession.JwtToken;
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

                // Replace with actual API URL
                string apiUrl = "https://localhost:7017/api/administrators";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var admins = JsonConvert.DeserializeObject<List<Administrator>>(json);

                dgvAdministrators.DataSource = admins;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading administrators: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class Administrator
    {
        [JsonProperty("adminID")]
        public int AdminID { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("contactNumber")]
        public string ContactNumber { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

}
