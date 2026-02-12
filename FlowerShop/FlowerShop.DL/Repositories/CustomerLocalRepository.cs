using FlowerShop.DL.Interfaces;
using FlowerShop.DL.LocalDb;
using FlowerShop.Models.Dto;

namespace FlowerShop.DL.Repositories
{
    internal class CustomerLocalRepository : ICustomerRepository
    {
        public void AddCustomer(Customer flower)
        {
            StaticDb.Customers.Add(flower);
        }

        public void DeleteCustomer(Guid id)
        {
            StaticDb.Customers.RemoveAll(c => c.Id == id);
        }

        public List<Customer> GetAllCustomers()
        {
            return StaticDb.Customers;
        }

        public Customer? GetById(Guid id)
        {
            return StaticDb.Customers
                .FirstOrDefault(c =>
                    c.Id == id);
        }
    }
}
