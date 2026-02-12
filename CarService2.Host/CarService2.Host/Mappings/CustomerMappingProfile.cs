using AutoMapper;
using CarService2.Models.Entities;
using CarService2.Models.Entities.Requests;
using CarService2.Models.Entities.Responces;

namespace CarService2.Host
{
    public class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            CreateMap<AddCustomerRequest, Customer>();
            CreateMap<Customer, GetCustomerByIdResponse>();

        }
    }
}
