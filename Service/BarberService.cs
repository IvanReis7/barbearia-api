using MongoDB.Driver;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Services;

public class BarberService
{
    private readonly MongoContext _context;

    public BarberService(MongoContext context)
    {
        _context = context;
    }
    
    public async Task<List<Barber>> GetBarbers()
    {
        var barbers = await _context.Barbers.Find(_ => true).ToListAsync();
        return barbers;
    } 

    public async Task <Barber> CreateBarber(Barber barber){
        await _context.Barbers.InsertOneAsync(barber);
        return barber;
    }
}