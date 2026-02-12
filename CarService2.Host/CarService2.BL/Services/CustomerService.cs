using AutoMapper;
using CarService2.BL.Interfaces;
using CarService2.DL.Interfaces;
using CarService2.Models.Entities;
using CarService2.Models.Entities.Requests;
using CarService2.Models.Entities.Responces;

namespace CarService2.BL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerStaticRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(
            ICustomerStaticRepository customerRepository,
            IMapper mapper)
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
    }
}
