using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;
using ClosedXML.Excel;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class ProductManagementForm : Form
    {
        private List<Product> products = new List<Product>();

        public ProductManagementForm()
        {
            InitializeComponent();
            this.Load += ProductManagementForm_Load;
        }

        private async void ProductManagementForm_Load(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSession.JwtToken);

                string apiUrl = "https://localhost:7017/api/Products";
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                products = JsonConvert.DeserializeObject<List<Product>>(json);

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products: " + ex.Message);
            }
        }

        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            AddEditProductForm addForm = new AddEditProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                _ = LoadProductsAsync();
            }
        }

        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                Product selected = dgvProducts.CurrentRow.DataBoundItem as Product;
                AddEditProductForm editForm = new AddEditProductForm(selected);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _ = LoadProductsAsync();
                }
            }
        }

        private async void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                Product selected = dgvProducts.CurrentRow.DataBoundItem as Product;
                var confirm = MessageBox.Show($"Are you sure to delete product {selected.Name}?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSession.JwtToken);

                        string apiUrl = $"https://localhost:7017/api/Products/{selected.ProductID}";
                        HttpResponseMessage response = await client.DeleteAsync(apiUrl);
                        response.EnsureSuccessStatusCode();

                        MessageBox.Show("Product Deleted Successfully");
                        await LoadProductsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to delete: " + ex.Message);
                    }
                }
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Products");

                // Header Row
                worksheet.Cell(1, 1).Value = "Product ID";
                worksheet.Cell(1, 2).Value = "Name";
                worksheet.Cell(1, 3).Value = "Brand";
                worksheet.Cell(1, 4).Value = "Color";
                worksheet.Cell(1, 5).Value = "Size";
                worksheet.Cell(1, 6).Value = "Price";
                worksheet.Cell(1, 7).Value = "Details";

                int row = 2;
                foreach (var product in products)
                {
                    worksheet.Cell(row, 1).Value = product.ProductID;
                    worksheet.Cell(row, 2).Value = product.Name;
                    worksheet.Cell(row, 3).Value = product.Brand;
                    worksheet.Cell(row, 4).Value = product.Color;
                    worksheet.Cell(row, 5).Value = product.Size;
                    worksheet.Cell(row, 6).Value = product.Price;
                    worksheet.Cell(row, 7).Value = product.Details;
                    row++;
                }

                workbook.SaveAs(sfd.FileName);
                MessageBox.Show("Products exported successfully.");
            }
        }
    }

    public class Product
    {
        [JsonProperty("productID")]
        public int ProductID { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }

        [JsonProperty("color")]
        public string Color { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("details")]
        public string Details { get; set; }
    }
}
