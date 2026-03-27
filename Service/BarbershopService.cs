

using MongoDB.Driver;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Services;

public class BarbershopService
{
    private readonly MongoContext _context;

    public BarbershopService(MongoContext context)
    {
        _context = context;
    }

    public async Task<List<Barbershop>> GetBarbershops()
    {
        var barbershops = await _context.Barbershops.Find(_ => true).ToListAsync();
        return barbershops;
    }

    public async Task<Barbershop> CreateBarbershop(Barbershop barbershop)
    {
        await _context.Barbershops.InsertOneAsync(barbershop);
        return barbershop;
    }
}