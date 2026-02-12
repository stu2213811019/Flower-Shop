namespace FlowerShop.Models.Requests
{
    public class AddFlowerRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public int QuantityInStock { get; set; }
    }
}
