using RabbitCareService.Models.Requests;
using RabbitCareService.Models.Responses;

namespace RabbitCareService.BL.Interfaces;

public interface IRabbitService
{
    AddRabbitResponse AddRabbit(AddRabbitRequest request);
}
