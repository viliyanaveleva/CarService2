using Microsoft.AspNetCore.Mvc;
using RabbitCareService.BL.Interfaces;
using RabbitCareService.Models.Requests;

namespace RabbitCareService.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RabbitController : ControllerBase
    {
        private readonly IRabbitService _rabbitService;

        public RabbitController(IRabbitService rabbitService)
        {
            _rabbitService = rabbitService;
        }

        [HttpPost(nameof(AddRabbit))]
        public IActionResult AddRabbit([FromBody] AddRabbitRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Name is required.");

            var result = _rabbitService.AddRabbit(request);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result);
        }
    }
}
