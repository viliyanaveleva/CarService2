using RabbitCareService.Models.Entities;

namespace RabbitCareService.DL.Interfaces;

public interface IRabbitRepository
{
    Rabbit Add(Rabbit rabbit);
    Rabbit? GetById(string id);
    List<Rabbit> GetAll();
}
