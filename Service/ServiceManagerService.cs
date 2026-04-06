using System.Reflection.Metadata;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.DTOs.Response;
using WebApi.Models;
using WebApi.Services.Auth;

namespace WebApi.Services;

public class ServiceManagerService
{
    private readonly MongoContext _context;
    private readonly BarbershopService _barbershopService;
    private readonly AuthService _authService;

    public ServiceManagerService(MongoContext context, BarbershopService barbershopService, AuthService authService)
    {
        _context = context;
        _barbershopService = barbershopService;
        _authService = authService;
    }

    public async Task<Service> CreateService([FromBody] CreateServiceDto dto, string userIdLogged)
    {
        await ValidateIfTheServiceExists(dto, userIdLogged);
        var barbershopId = await _barbershopService.GetBarbershopId(userIdLogged);

        var service = new Service
        {
            Name = dto.Name,
            Price = dto.Price,
            Duracao = dto.Duracao,
            BarberIds = dto.BarberIds,
            BarbershopId = barbershopId
        };
        await _context.Services.InsertOneAsync(service);
        return service;
    }

    private async Task ValidateIfTheServiceExists(CreateServiceDto dto, string userIdLogged)
    {
        var barbershopId = await _barbershopService.GetBarbershopId(userIdLogged);

        if (string.IsNullOrEmpty(barbershopId))
            throw new Exception("Barbershop not located");

        var existsServiceInBarbershop = await _context.Services
            .Find(s => s.BarbershopId == barbershopId &&
                       s.Name.ToLower() == dto.Name.ToLower())
            .AnyAsync();

        if (existsServiceInBarbershop)
            throw new Exception("There is already a service with that name");

        var validBarbersCount = await _context.Barbers
            .Find(b => dto.BarberIds.Contains(b.Id) &&
                       b.BarbershopId == barbershopId)
            .CountDocumentsAsync();

        if (validBarbersCount != dto.BarberIds.Count)
            throw new Exception("Unidentified professionals.");
    }

    public async Task<List<ServiceResponseDto>> GetServices(string? userId)
    {
        Console.WriteLine("============== DEBUG ==============");
        Console.WriteLine($"UserId: {userId}");

        var isOwner = await _authService.ValidateUserIsOwner(userId);
        Console.WriteLine($"isOwner: {isOwner}");
        if (isOwner)
        {
            var barbershop = await _context.Barbershops
                .Find(b => b.OwnerUserId == userId)
                .FirstOrDefaultAsync();

            if (barbershop == null)
                throw new Exception("Barbershop not found");

            return await _context.Services
                .Find(s => s.BarbershopId == barbershop.Id)
                .Project(s => new ServiceResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Duracao = s.Duracao,
                    Price = s.Price
                })
                .ToListAsync();
        }

        var barber = await _context.Barbers
            .Find(b => b.UserId == userId)
            .FirstOrDefaultAsync();

        if (barber == null)
            throw new Exception("Barber not found");

        return await _context.Services
            .Find(s => s.BarberIds.Contains(barber.Id))
            .Project(s => new ServiceResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Duracao = s.Duracao,
                Price = s.Price
            })
            .ToListAsync();
    }
}