namespace FlowerShop.Models.Dto
{
    public class Flower
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }

        public int QuantityInStock { get; set; }
    }
}
