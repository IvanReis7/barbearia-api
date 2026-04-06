namespace WebApi.Data;

using MongoDB.Driver;
using WebApi.Config;
using WebApi.Models;

public class MongoContext
{
    private readonly IMongoDatabase _database;

    public IMongoClient Client { get; }

    public MongoContext(MongoSettings settings)
    {
        var mongoSettings = MongoClientSettings.FromConnectionString(settings.ConnectionString);
        mongoSettings.RetryWrites = false;

        Client = new MongoClient(mongoSettings);
        _database = Client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<Client> Clients =>
        _database.GetCollection<Client>("Clients");

    public IMongoCollection<Barber> Barbers =>
        _database.GetCollection<Barber>("Barbers");

    public IMongoCollection<Service> Services =>
        _database.GetCollection<Service>("Services");

    public IMongoCollection<Scheduling> Schedulings =>
        _database.GetCollection<Scheduling>("Schedulings");

    public IMongoCollection<Barbershop> Barbershops =>
        _database.GetCollection<Barbershop>("Barbershops");

    public IMongoCollection<User> Users =>
        _database.GetCollection<User>("Users");
}