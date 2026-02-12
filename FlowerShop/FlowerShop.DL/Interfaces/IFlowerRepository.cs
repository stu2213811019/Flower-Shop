using FlowerShop.Models.Dto;

namespace FlowerShop.DL.Interfaces
{
    public interface IFlowerRepository
    {
        void AddFlower(Flower flower);

        bool DeleteFlower(Guid id);

        List<Flower> GetAllFlowers();

        Flower? GetById(Guid id);

        Flower? UpdateFlower(Flower flower);
    }
}
