using CarService2.DL.Interfaces;
using CarService2.DL.MyStaticDb;
using CarService2.Models.Entities;

namespace CarService2.DL.Repositories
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
    }
    }

