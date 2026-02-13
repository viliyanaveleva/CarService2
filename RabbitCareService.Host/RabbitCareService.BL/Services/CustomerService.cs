using AutoMapper;
using RabbitCareService.BL.Interfaces;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Entities.Requests;
using RabbitCareService.Models.Entities.Responces;
using RabbitCareService.Models.Requests;
using RabbitCareService.Models.Responses;

namespace RabbitCareService.BL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerStaticRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerStaticRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public List<GetCustomerByIdResponse> GetAllCustomers()
        {
            var customers = _customerRepository.GetAllCustomers();
            return _mapper.Map<List<GetCustomerByIdResponse>>(customers);
        }

        public GetCustomerByIdResponse? GetCustomerById(int id)
        {
            var customer = _customerRepository.GetCustomerbyID(id);
            if (customer == null) return null;

            return _mapper.Map<GetCustomerByIdResponse>(customer);
        }

        public void AddCustomer(AddCustomerRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.Email)) throw new ArgumentException("Email is required");

            var customer = _mapper.Map<Customer>(request);
            _customerRepository.AddCustomer(customer);
        }

        public void DeleteCustomer(int id)
        {
            _customerRepository.DeleteCustomer(id);
        }
        public UpdateCustomerResponse UpdateCustomer(int id, UpdateCustomerRequest request)
        {
            var existingCustomer = _customerRepository.GetCustomerbyID(id);

            if (existingCustomer == null)
            {
                return new UpdateCustomerResponse
                {
                    Success = false,
                    Message = $"Customer with id {id} not found.",
                    Customer = null
                };
            }

            existingCustomer.Name = request.Name;
            existingCustomer.Email = request.Email;

            var updated = _customerRepository.UpdateCustomer(existingCustomer);

            if (updated == null)
            {
                return new UpdateCustomerResponse
                {
                    Success = false,
                    Message = $"Customer with id {id} not found.",
                    Customer = null
                };
            }

            return new UpdateCustomerResponse
            {
                Success = true,
                Message = "Customer updated successfully.",
                Customer = updated
            };
        }


    }
}
