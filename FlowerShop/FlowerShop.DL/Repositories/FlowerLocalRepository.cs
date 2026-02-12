using FlowerShop.DL.Interfaces;
using FlowerShop.DL.LocalDb;
using FlowerShop.Models.Dto;

namespace FlowerShop.DL.Repositories
{
    [Obsolete($"Please use: {nameof(FlowerMongoRepository)}")]
    internal class FlowerLocalRepository : IFlowerRepository
    {
        public void AddFlower(Flower flower)
        {
            StaticDb.Flowers.Add(flower);
        }

        public bool DeleteFlower(Guid id)
        {
            var removed = StaticDb.Flowers.RemoveAll(f => f.Id == id);
            return removed > 0;
        }

        public List<Flower> GetAllFlowers()
        {
            return StaticDb.Flowers;
        }

        public Flower? GetById(Guid id)
        {
            return StaticDb.Flowers.FirstOrDefault(f => f.Id == id);
        }

        public Flower? UpdateFlower(Flower flower)
        {
            var existing = GetById(flower.Id);
            if (existing == null) return default;

            existing.Name = flower.Name;
            existing.Color = flower.Color;
            existing.BasePrice = flower.BasePrice;
            existing.QuantityInStock = flower.QuantityInStock;

            return existing;
        }
    }
}
