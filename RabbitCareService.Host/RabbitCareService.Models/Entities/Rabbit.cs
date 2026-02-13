namespace RabbitCareService.Models.Entities;

public class Rabbit
{
    public string Id { get; set; } = string.Empty; // MongoDB ObjectId като string
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Breed { get; set; } = string.Empty;
}
