namespace GadgetHub_Api_Host.DTOs
{
    public class UpdateProductDto
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public decimal Price { get; set; }
        public string Details { get; set; }
    }
}
