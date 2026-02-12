using FlowerShop.BL.Interfaces;
using FlowerShop.DL.Interfaces;
using FlowerShop.Models.Requests;
using FlowerShop.Models.Responses;

namespace FlowerShop.BL.Services
{
    internal class SellFlower : ISellFlower
    {
        private readonly IFlowerCrudService _flowerCrudService;
        private readonly ICustomerRepository _customerRepository;

        // Business service with 2 injected interfaces
        public SellFlower(IFlowerCrudService flowerCrudService, ICustomerRepository customerRepository)
        {
            _flowerCrudService = flowerCrudService;
            _customerRepository = customerRepository;
        }

        public SellFlowerResult Sell(SellFlowerRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Quantity <= 0) throw new ArgumentException("Quantity must be > 0.", nameof(request.Quantity));

            var flower = _flowerCrudService.GetById(request.FlowerId);
            var customer = _customerRepository.GetById(request.CustomerId);

            if (flower == null || customer == null)
            {
                throw new ArgumentException($"Flower with ID {request.FlowerId} or Customer with ID {request.CustomerId} not found.");
            }

            // Very simple pricing logic:
            // - base price * quantity
            // - minus customer's discount per flower (cannot go below 0)
            var gross = flower.BasePrice * request.Quantity;
            var discount = Math.Min(gross, customer.Discount * request.Quantity);
            var finalPrice = gross - discount;

            return new SellFlowerResult
            {
                Price = finalPrice,
                Quantity = request.Quantity,
                Flower = flower,
                Customer = customer
            };
        }
    }
}
