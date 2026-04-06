using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.DTOs.Response;
using WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;


namespace WebApi.Services;

public class BarberService
{
    private readonly MongoContext _context;
    private readonly BarbershopService _barbershopService;

    public BarberService(MongoContext context, BarbershopService barbershopService)
    {
        _context = context;
        _barbershopService = barbershopService;
    }

    public async Task<List<Barber>> GetBarbers()
    {
        var barbers = await _context.Barbers.Find(_ => true).ToListAsync();
        return barbers;
    }

    public async Task<List<BarberResponseDto>> GetBarbersForOwner(string userId)
    {
        var barbershopId = await _barbershopService.GetBarbershopId(userId);

        var barbers = await _context.Barbers
            .Find(b => b.BarbershopId == barbershopId)
            .ToListAsync();
        return barbers.Select(b => new BarberResponseDto
        {
            Id = b.Id,
            Name = b.Name,
            Email = b.Email,
            Phone = b.Phone
        }).ToList();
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

    public async Task<Barber> RegisterNewBarber(CreateNewBarberDto dto, string userId, string barbershopId,
        IClientSessionHandle session)
    {
        await ApplyValidationsCreatingBarber(dto);
        var barber = new Barber
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            UserId = userId,
            BarbershopId = barbershopId
        };
        await _context.Barbers.InsertOneAsync(session, barber);
        return barber;
    }

    public async Task<bool> ApplyValidationsCreatingBarber(CreateNewBarberDto dto)
    {
        var existingBarber = await _context.Barbers.Find(b => b.Email.ToLower() == dto.Email.ToLower()).AnyAsync();
        var existingPhoneBarber = await _context.Barbers.Find(b => b.Phone == dto.Phone).AnyAsync();

        if (existingBarber)
        {
            throw new Exception("There is already a barber with that Email.");
        }

        if (existingPhoneBarber)
        {
            throw new Exception("There is already a barber with that Email.");
        }

        return true;
    }
}