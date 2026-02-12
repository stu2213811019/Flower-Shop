using FlowerShop.Models.Dto;

namespace FlowerShop.DL.Interfaces
{
    public interface ICustomerRepository
    {
        void AddCustomer(Customer customer);

        void DeleteCustomer(Guid id);

        List<Customer> GetAllCustomers();

        Customer? GetById(Guid id);
    }
}
