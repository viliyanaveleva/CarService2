using RabbitCareService.Models.Entities;

namespace RabbitCareService.DL.Interfaces
{
    public interface ICustomerStaticRepository
    {
        List<Customer> GetAllCustomers();

        Customer? GetCustomerbyID(int id);

        void AddCustomer(Customer customer);

        void DeleteCustomer(int id);
        Customer? UpdateCustomer(Customer customer);

    }
}
