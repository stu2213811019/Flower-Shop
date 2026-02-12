using FlowerShop.BL.Interfaces;
using FlowerShop.DL.Interfaces;
using FlowerShop.Models.Dto;

namespace FlowerShop.BL.Services
{
    internal class FlowerCrudService : IFlowerCrudService
    {
        private readonly IFlowerRepository _flowerRepository;

        public FlowerCrudService(IFlowerRepository flowerRepository)
        {
            _flowerRepository = flowerRepository;
        }

        public void AddFlower(Flower flower)
        {
            if (flower == null) return;

            if (flower.Id == Guid.Empty)
            {
                flower.Id = Guid.NewGuid();
            }

            _flowerRepository.AddFlower(flower);
        }

        public bool DeleteFlower(Guid id)
        {
            return _flowerRepository.DeleteFlower(id);
        }

        public List<Flower> GetAllFlowers()
        {
            return _flowerRepository.GetAllFlowers();
        }

        public Flower? GetById(Guid id)
        {
            return _flowerRepository.GetById(id);
        }

        public Flower? UpdateFlower(Flower flower)
        {
            if (flower == null) return default;

            if (flower.Id == Guid.Empty) return default;

            return _flowerRepository.UpdateFlower(flower);
        }
    }
}
