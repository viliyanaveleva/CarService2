using AutoMapper;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Entities.Requests;
using RabbitCareService.Models.Entities.Responces;
using RabbitCareService.Models.Requests;

namespace RabbitCareService.Host
{
    public class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            CreateMap<AddCustomerRequest, Customer>();
            CreateMap<Customer, GetCustomerByIdResponse>();
            CreateMap<UpdateCustomerRequest, Customer>();

        }
    }
}
