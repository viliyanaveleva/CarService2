using RabbitCareService.Models.Entities;

namespace RabbitCareService.Models.Responses;

public class AddRabbitResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Rabbit? Rabbit { get; set; }
}
