namespace FlowerShop.Models.Requests
{
    public class UpdateFlowerRequest
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public int QuantityInStock { get; set; }
    }
}
