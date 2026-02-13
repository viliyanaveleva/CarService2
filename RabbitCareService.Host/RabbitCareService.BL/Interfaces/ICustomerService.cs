using RabbitCareService.Models.Entities.Requests;
using RabbitCareService.Models.Entities.Responces;
using RabbitCareService.Models.Requests;
using RabbitCareService.Models.Responses;

namespace RabbitCareService.BL.Interfaces
{
    public interface ICustomerService
    {
        List<GetCustomerByIdResponse> GetAllCustomers();

        GetCustomerByIdResponse? GetCustomerById(int id);

        void AddCustomer(AddCustomerRequest request);

        void DeleteCustomer(int id);
        UpdateCustomerResponse UpdateCustomer(int id, UpdateCustomerRequest request);

    }
}
