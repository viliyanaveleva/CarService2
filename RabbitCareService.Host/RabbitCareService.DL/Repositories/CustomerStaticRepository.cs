using RabbitCareService.DL.Interfaces;
using RabbitCareService.DL.MyStaticDb;
using RabbitCareService.Models.Entities;

namespace RabbitCareService.DL.Repositories
{
    internal class CustomerStaticRepository : ICustomerStaticRepository
    {
        public void AddCustomer(Customer customer)
        {
            MyStaticDb.StaticDb.Customers.Add(customer);
        }

        public void DeleteCustomer(int id)
        {
            var customer = GetCustomerbyID(id);

            if (customer!=null)
            { MyStaticDb.StaticDb.Customers.Remove(customer);
            }

        }
        

        public List<Customer> GetAllCustomers()
        {
            return MyStaticDb.StaticDb.Customers;
        }
            

        public Customer? GetCustomerbyID(int id)
        {
            return MyStaticDb.StaticDb.Customers

                .FirstOrDefault(c => c.Id == id);

        }
        public Customer? UpdateCustomer(Customer customer)
        {
            var existingCustomer = GetCustomerbyID(customer.Id);

            if (existingCustomer == null)
            {
                return null;
            }

            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;

            return existingCustomer;
        }

    }
}

