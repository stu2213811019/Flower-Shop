using FlowerShop.Models.Dto;

namespace FlowerShop.Models.Responses
{
    public class SellFlowerResult
    {
        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public Flower Flower { get; set; } = new();

        public Customer Customer { get; set; } = new();
    }
}
