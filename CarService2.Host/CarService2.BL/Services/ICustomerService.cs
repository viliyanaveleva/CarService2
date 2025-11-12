using System.Runtime.CompilerServices;
using CarService2.BL.Interfaces;
using CarService2.Models.Requests;
using CarService2.Models.Responses;

namespace CarService2.BL.Services
{
    internal class CustomerService : ICustomerStaticRepository
    {
        public CustomerService() 
        {
           private readonly ICustomerStaticRepository _customerService;
        }    
        public void AddCustomer(AddCustomerRequest request)
        {
            throw new NotImplementedException();
        }

        public void DeleteCustomer(int id)
        {
            throw new NotImplementedException();
        }

        public List<GetCustomerByIdResponse> GetAllCustomers()
        {
            throw new NotImplementedException();
        }

        public GetCustomerByIdResponse? GetCustomerById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
