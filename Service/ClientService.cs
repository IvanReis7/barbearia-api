using WebApi.Data;
using WebApi.Models;
using MongoDB.Driver;

namespace WebApi.Services;

public class ClientService
{
    private readonly MongoContext _context;

    public ClientService(MongoContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> GetAll()
    {
        return await _context.Clients.Find(_ => true).ToListAsync();
    }

    public async Task<Client> CreateClient(Client client)
    {
        await _context.Clients.InsertOneAsync(client);
        return client;
    }
}