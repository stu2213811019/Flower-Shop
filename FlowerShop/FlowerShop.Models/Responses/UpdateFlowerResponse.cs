using FlowerShop.Models.Dto;

namespace FlowerShop.Models.Responses
{
    public class UpdateFlowerResponse
    {
        public Flower Flower { get; set; } = new();
    }
}
