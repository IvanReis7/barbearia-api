using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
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

    public async Task<Barbershop> CreateBarbershopForOwner(CreateBarbershopDto dto, string userIdLogged)
    {
        await ApplyValidationsCreateBarbershop(dto, userIdLogged);
        var barbershop = new Barbershop
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            OwnerUserId = userIdLogged
        };
        await _context.Barbershops.InsertOneAsync(barbershop);
        return barbershop;
    }

    public async Task ApplyValidationsCreateBarbershop(CreateBarbershopDto dto, string userIdLogged)
    {
        var exists = await _context.Barbershops.Find(b => b.OwnerUserId == userIdLogged).AnyAsync();
        if (exists)
        {
            throw new Exception("You already have an active barbershop on this account.");
        }

        var existingBarbershop = await _context.Barbershops
            .Find(b => b.Email.ToLower() == dto.Email.ToLower()
                       || b.Name.ToLower() == dto.Name.ToLower()
                       || b.Phone == dto.Phone
                       || b.Address == dto.Address)
            .ToListAsync();

        if (existingBarbershop.Any())
        {
            var conflictFields = new List<string>();

            foreach (var b in existingBarbershop)
            {
                if (b.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase))
                    conflictFields.Add("Email");
                if (b.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase))
                    conflictFields.Add("Name");
                if (b.Phone == dto.Phone)
                    conflictFields.Add("Phone");
                if (b.Address.Street.Equals(dto.Address.Street, StringComparison.OrdinalIgnoreCase) &&
                    b.Address.Number == dto.Address.Number &&
                    b.Address.Neighborhood.Equals(dto.Address.Neighborhood, StringComparison.OrdinalIgnoreCase) &&
                    b.Address.City.Equals(dto.Address.City, StringComparison.OrdinalIgnoreCase) &&
                    b.Address.State.Equals(dto.Address.State, StringComparison.OrdinalIgnoreCase) &&
                    b.Address.Cep == dto.Address.Cep)
                {
                    conflictFields.Add("Address");
                }
            }

            throw new Exception($"Conflict on: {string.Join(", ", conflictFields.Distinct())}");
        }
    }

    public async Task<bool> CheckBarbershop(string userIdLogged)
    {
        var exists = await _context.Barbershops.Find(b => b.OwnerUserId == userIdLogged).AnyAsync();
        return exists;
    }

    public async Task<string> GetBarbershopId(string userIdLogged)
    {
        var user = await _context.Users
            .Find(u => u.Id == userIdLogged)
            .FirstOrDefaultAsync();

        if (user == null)
            throw new Exception("User not found");

        var barberShopId = "";
        if (user.Role == "Owner")
        {
            barberShopId = await _context.Barbershops.Find(b => b.OwnerUserId == userIdLogged).Project(b => b.Id)
                .FirstOrDefaultAsync();
        }
        else
        {
            barberShopId = await _context.Barbers.Find(b => b.UserId == userIdLogged).Project(b => b.BarbershopId)
                .FirstOrDefaultAsync();
        }

        if (barberShopId == null)
        {
            throw new Exception("Barbershop not found");
        }

        return barberShopId;
    }
}