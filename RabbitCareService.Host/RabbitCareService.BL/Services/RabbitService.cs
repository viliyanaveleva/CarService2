using Microsoft.Extensions.Logging;
using RabbitCareService.BL.Interfaces;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Requests;
using RabbitCareService.Models.Responses;

namespace RabbitCareService.BL.Services;

public class RabbitService : IRabbitService
{
    private readonly IRabbitRepository _rabbitRepository;
    private readonly ILogger<RabbitService> _logger;

    public RabbitService(IRabbitRepository rabbitRepository, ILogger<RabbitService> logger)
    {
        _rabbitRepository = rabbitRepository;
        _logger = logger;
    }

    public AddRabbitResponse AddRabbit(AddRabbitRequest request)
    {
        if (request == null)
        {
            return new AddRabbitResponse { Success = false, Message = "Request is null." };
        }

        var rabbit = new Rabbit
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name,
            Age = request.Age,
            Breed = request.Breed
        };

        _rabbitRepository.Add(rabbit);

        _logger.LogInformation("Rabbit added with Id {RabbitId}", rabbit.Id);

        return new AddRabbitResponse
        {
            Success = true,
            Message = "Rabbit added successfully.",
            Rabbit = rabbit
        };
    }
}
