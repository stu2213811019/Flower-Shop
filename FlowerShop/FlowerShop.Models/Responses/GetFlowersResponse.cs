using FlowerShop.Models.Dto;

namespace FlowerShop.Models.Responses
{
    public class GetFlowersResponse
    {
        public List<Flower> Flowers { get; set; } = new();
    }
}
