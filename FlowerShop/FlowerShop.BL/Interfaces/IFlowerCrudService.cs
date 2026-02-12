using FlowerShop.Models.Dto;

namespace FlowerShop.BL.Interfaces
{
    public interface IFlowerCrudService
    {
        void AddFlower(Flower flower);

        bool DeleteFlower(Guid id);

        List<Flower> GetAllFlowers();

        Flower? GetById(Guid id);

        Flower? UpdateFlower(Flower flower);
    }
}
