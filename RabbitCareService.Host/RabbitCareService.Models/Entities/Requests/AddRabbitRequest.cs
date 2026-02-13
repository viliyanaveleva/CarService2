namespace RabbitCareService.Models.Requests;

public class AddRabbitRequest
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Breed { get; set; } = string.Empty;
}
