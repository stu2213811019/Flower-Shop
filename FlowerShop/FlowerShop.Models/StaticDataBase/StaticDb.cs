using FlowerShop.Models.Dto;

namespace FlowerShop.Models.StaticDataBase
{
    public static class StaticDb
    {
        public static List<Flower> Flowers { get; set; } = new()
        {
            new() { Id = Guid.NewGuid(), Name = "Rose", Color="Red", BasePrice = 5.50m, QuantityInStock = 100 },
            new() { Id = Guid.NewGuid(), Name = "Tulip", Color="Yellow", BasePrice = 3.20m, QuantityInStock = 150 },
            new() { Id = Guid.NewGuid(), Name = "Lily", Color="White", BasePrice = 6.00m, QuantityInStock = 80 },
        };
    }
}
