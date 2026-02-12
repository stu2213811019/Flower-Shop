using FlowerShop.Models.Requests;
using FlowerShop.Models.Responses;

namespace FlowerShop.BL.Interfaces
{
    public interface ISellFlower
    {
        SellFlowerResult Sell(SellFlowerRequest request);
    }
}
