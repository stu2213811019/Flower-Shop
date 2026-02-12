using FlowerShop.Models.Dto;

namespace FlowerShop.DL.LocalDb
{
    internal static class StaticDb
    {
        // NOTE: Flowers are stored in MongoDB (IFlowerRepository). This is here only as a quick seed/sample.
        public static List<Flower> Flowers = new()
        {
            new Flower { Id = Guid.NewGuid(), Name = "Rose", Color = "Red", BasePrice = 5.50m, QuantityInStock = 100 },
            new Flower { Id = Guid.NewGuid(), Name = "Tulip", Color = "Yellow", BasePrice = 3.20m, QuantityInStock = 150 },
            new Flower { Id = Guid.NewGuid(), Name = "Lily", Color = "White", BasePrice = 6.00m, QuantityInStock = 80 }
        };

        public static List<Customer> Customers = new()
        {
            new Customer
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
                Email = "jd@xxx.com",
                Discount = 2 // flat discount per flower (BGN)
            },
            new Customer
            {
                Id = Guid.NewGuid(),
                Name = "Stamat Genov",
                Email = "sg@xxx.com",
                Discount = 1
            }
        };
    }
}
