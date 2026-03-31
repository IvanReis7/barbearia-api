using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;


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

    public async Task<Barber> CreateBarberForOwner(CreateBarberDto dto, string userId)
    {
        var barbershop = await _context.Barbershops.Find(b => b.OwnerUserId == userId).FirstOrDefaultAsync();
        await this.ApplyValidationsCreateBarberForOwner(barbershop, dto, userId);
        var barber = new Barber
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            UserId = userId,
            BarbershopId = barbershop.Id
        };
        await _context.Barbers.InsertOneAsync(barber);
        return barber;
    }

    public async Task ApplyValidationsCreateBarberForOwner(Barbershop barbershop, CreateBarberDto dto, string userId)
    {
        if (barbershop == null)
            throw new Exception("No barbershop found for this user");

        var alreadyExistsInBarbershop = await _context.Barbers.Find(b => b.UserId == userId).AnyAsync();
        if (alreadyExistsInBarbershop)
        {
            throw new Exception("The logged-in user is already linked to a barbershop.");
        }
        
        var user = await _context.Users.Find(b => b.Id == userId).FirstOrDefaultAsync();
        if (user == null || user.Role != "Owner")
        {
            throw new Exception("Sorry, the action could not be completed; the user is not the owner.");
        }

        var exists = await _context.Barbers.Find(b => b.Email.ToLower() == dto.Email.ToLower()).AnyAsync();
        if (exists)
            throw new Exception("Email already registered to another member of the barbershop.");
    }

    public async Task<Barber> CreateNewBarberForBarbershop(CreateNewBarberDto dto, string userId)
    {
        var barbershop = await _context.Barbershops.Find(b => b.OwnerUserId == userId).FirstOrDefaultAsync();

        if (barbershop == null)
        {
            throw new Exception("No barbershop found for this user");
        }
        var userCreated = await this.RegisterNewUser(dto, userId, barbershop.Id);
        var barberCreated = await this.RegisterNewBarber(dto, userCreated.Id, barbershop.Id);

        return barberCreated;
    }

    public async Task<User> RegisterNewUser(CreateNewBarberDto dto, string userId, string barbershopId)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var exists = await _context.Users.Find(u => u.Email.ToLower() == dto.Email.ToLower()).AnyAsync();
        if (exists)
        {
            throw new Exception("Email already in use");
        }
        var user = new User
        {
            Email = dto.Email,
            PasswordHash = hash,
            Role = "Barber",
            Name = dto.Name
        };
        await _context.Users.InsertOneAsync(user);
        return user;
    }

    public async Task<Barber> RegisterNewBarber(CreateNewBarberDto dto, string userId, string barbershopId)
    {
        var barber = new Barber
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            UserId = userId,
            BarbershopId = barbershopId
        };
        await _context.Barbers.InsertOneAsync(barber);
        return barber;
    }
}