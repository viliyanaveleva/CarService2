using Microsoft.AspNetCore.Mvc;
using RabbitCareService.BL.Interfaces;
using RabbitCareService.Models.Entities.Requests;
using RabbitCareService.Models.Requests;
using RabbitCareService.Models.Responses;



namespace RabbitCareService.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet(nameof(GetAllCustomers))]
        public IActionResult GetAllCustomers()
        {
            var customers = _customerService.GetAllCustomers();

            if (customers == null || customers.Count == 0)
                return NoContent();

            return Ok(customers);
        }

        [HttpGet(nameof(GetById))]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than zero.");

            }
            var customer =
                _customerService.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
        [HttpPost(nameof(AddCustomer))]
        public IActionResult AddCustomer([FromBody] AddCustomerRequest request)
        {
            if (string.IsNullOrEmpty(request.Name) ||
                string.IsNullOrEmpty(request.Email))
            {
                return BadRequest("Name and Email are required.");
            }
            _customerService.AddCustomer(request);
            return Ok();
        }

        [HttpDelete(nameof(DeleteCustomer))]
        public IActionResult DeleteCustomer(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than zero.");
            }
            _customerService.DeleteCustomer(id);
            return Ok();
        }
        [HttpPut(nameof(UpdateCustomer))]
        public IActionResult UpdateCustomer(int id, [FromBody] UpdateCustomerRequest request)
        {
            if (id <= 0)
            {
                return BadRequest("Id must be greater than zero.");
            }

            var result = _customerService.UpdateCustomer(id, request);

            if (!result.Success)
            {
                return NotFound(result.Message);
            }

            return Ok(result);
        }

    }

}
         

    