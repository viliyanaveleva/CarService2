using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.Models.Entities;
using RabbitCareService.Models.Options;

namespace RabbitCareService.DL.Repositories;

public class RabbitMongoRepository : IRabbitRepository
{
    private readonly IMongoCollection<Rabbit> _rabbits;

    public RabbitMongoRepository(IOptionsMonitor<MongoDbOptions> optionsMonitor)
    {
        var options = optionsMonitor.CurrentValue;

        var client = new MongoClient(options.ConnectionString);
        var database = client.GetDatabase(options.DatabaseName);

        _rabbits = database.GetCollection<Rabbit>("Rabbits");
    }

    public Rabbit Add(Rabbit rabbit)
    {
        _rabbits.InsertOne(rabbit);
        return rabbit;
    }

    public Rabbit? GetById(string id)
    {
        return _rabbits.Find(r => r.Id == id).FirstOrDefault();
    }

    public List<Rabbit> GetAll()
    {
        return _rabbits.Find(_ => true).ToList();
    }
}
