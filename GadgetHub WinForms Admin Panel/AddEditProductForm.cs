using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace GadgetHub_WinForms_Admin_Panel
{
    public partial class AddEditProductForm : Form
    {
        private Product editingProduct;
        private string selectedImagePath = string.Empty;

        public AddEditProductForm(Product product = null)
        {
            InitializeComponent();
            if (product != null)
            {
                editingProduct = product;
                lblTitle.Text = "Edit Product";
                txtName.Text = product.Name;
                txtBrand.Text = product.Brand;
                txtColor.Text = product.Color;
                txtSize.Text = product.Size;
                txtPrice.Text = product.Price.ToString();
                txtDetails.Text = product.Details;
            }
            else
            {
                lblTitle.Text = "Add Product";
            }
        }

        private void BtnUploadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                MessageBox.Show("Image Selected: " + Path.GetFileName(selectedImagePath));
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            var productData = new
            {
                name = txtName.Text.Trim(),
                brand = txtBrand.Text.Trim(),
                color = txtColor.Text.Trim(),
                size = txtSize.Text.Trim(),
                price = price,
                details = txtDetails.Text.Trim()
            };

            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSession.JwtToken);

            try
            {
                HttpResponseMessage response;
                if (editingProduct != null)
                {
                    // Edit (PUT)
                    string apiUrl = $"https://localhost:7017/api/Products/{editingProduct.ProductID}";
                    var content = new StringContent(JsonConvert.SerializeObject(productData), Encoding.UTF8, "application/json");
                    response = await client.PutAsync(apiUrl, content);
                }
                else
                {
                    // Add (POST)
                    string apiUrl = "https://localhost:7017/api/Products";
                    var content = new StringContent(JsonConvert.SerializeObject(productData), Encoding.UTF8, "application/json");
                    response = await client.PostAsync(apiUrl, content);
                }

                response.EnsureSuccessStatusCode();

                int productId = 0;

                // Try get productId from Location header
                if (response.Headers.Location != null)
                {
                    string locationUrl = response.Headers.Location.ToString();
                    // Assuming the last segment of URL is the product ID
                    if (int.TryParse(locationUrl.Split('/').Last(), out int id))
                    {
                        productId = id;
                    }
                }

                // If no Location header or productId = 0, try to find product another way
                if (productId == 0)
                {
                    // Example: fetch product by unique name (you can adjust this logic)
                    string getProductUrl = $"https://localhost:7017/api/Products?name={Uri.EscapeDataString(txtName.Text)}";
                    HttpResponseMessage getResponse = await client.GetAsync(getProductUrl);
                    if (getResponse.IsSuccessStatusCode)
                    {
                        var productsJson = await getResponse.Content.ReadAsStringAsync();
                        var products = JsonConvert.DeserializeObject<List<Product>>(productsJson);
                        var matchedProduct = products?.FirstOrDefault(p => p.Name == txtName.Text);
                        if (matchedProduct != null)
                        {
                            productId = matchedProduct.ProductID;
                        }
                    }
                }

                // Now save image if you have selected one and productId is known
                if (productId != 0 && !string.IsNullOrEmpty(selectedImagePath))
                {
                    string targetImagePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        @"..\..\..\GadgetHub Api Host\wwwroot\images\products\", $"{productId}.jpg"));
                    Directory.CreateDirectory(Path.GetDirectoryName(targetImagePath));
                    File.Copy(selectedImagePath, targetImagePath, true);
                }

                MessageBox.Show("Product saved successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving product: " + ex.Message);
            }
        }
    }
}
