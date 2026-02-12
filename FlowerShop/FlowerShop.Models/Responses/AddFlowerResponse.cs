using FlowerShop.Models.Dto;

namespace FlowerShop.Models.Responses
{
    public class AddFlowerResponse
    {
        public Flower Flower { get; set; } = new();
    }
}
