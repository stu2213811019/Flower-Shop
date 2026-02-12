using FlowerShop.BL.Interfaces;
using FlowerShop.DL.Interfaces;
using FlowerShop.Models.Dto;
using FlowerShop.Models.Requests;
using Moq;

namespace FlowerShop.Test
{
    public class SellFlowerTests
    {
        private Mock<IFlowerCrudService> _flowerCrudServiceMock = null!;
        private Mock<ICustomerRepository> _customerRepositoryMock = null!;

        [Fact]
        public void Sell_Returns_Ok()
        {
            // arrange
            _flowerCrudServiceMock = new Mock<IFlowerCrudService>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();

            var flowerId = Guid.NewGuid();
            var customerId = Guid.NewGuid();

            _flowerCrudServiceMock
                .Setup(x => x.GetById(flowerId))
                .Returns(new Flower
                {
                    Id = flowerId,
                    Name = "Rose",
                    Color = "Red",
                    BasePrice = 5m
                });

            _customerRepositoryMock
                .Setup(x => x.GetById(customerId))
                .Returns(new Customer
                {
                    Id = customerId,
                    Email = "xxx@xxx.com",
                    Discount = 1,
                    Name = "John Doe"
                });

            var service = new FlowerShop.BL.Services.SellFlower(
                _flowerCrudServiceMock.Object,
                _customerRepositoryMock.Object);

            // act
            var result = service.Sell(new SellFlowerRequest
            {
                FlowerId = flowerId,
                CustomerId = customerId,
                Quantity = 10
            });

            // assert: 5*10 - 1*10 = 40
            Assert.NotNull(result);
            Assert.Equal(40m, result.Price);
            Assert.Equal(10, result.Quantity);
        }

        [Fact]
        public void Sell_When_Customer_Missing_Throws()
        {
            // arrange
            _flowerCrudServiceMock = new Mock<IFlowerCrudService>();
            _customerRepositoryMock = new Mock<ICustomerRepository>();

            var flowerId = Guid.NewGuid();
            var customerId = Guid.NewGuid();

            _flowerCrudServiceMock
                .Setup(x => x.GetById(flowerId))
                .Returns(new Flower
                {
                    Id = flowerId,
                    Name = "Tulip",
                    Color = "Yellow",
                    BasePrice = 3m
                });

            _customerRepositoryMock
                .Setup(x => x.GetById(customerId))
                .Returns((Customer?)null);

            var service = new FlowerShop.BL.Services.SellFlower(
                _flowerCrudServiceMock.Object,
                _customerRepositoryMock.Object);

            // act + assert
            Assert.Throws<ArgumentException>(() => service.Sell(new SellFlowerRequest
            {
                FlowerId = flowerId,
                CustomerId = customerId,
                Quantity = 1
            }));
        }
    }
}
