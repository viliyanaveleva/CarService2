using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarService2.Models.Requests;
using CarService2.Models.Responses;

namespace CarService2.BL.Interfaces
{
    public interface ICustomerStaticRepository
    {
        List<GetCustomerByIdResponse> GetAllCustomers();
        GetCustomerByIdResponse? GetCustomerById(int id);
        void AddCustomer(AddCustomerRequest request);
        void DeleteCustomer(int id);
    }
}
