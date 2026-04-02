using System.Reflection.Metadata;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.DTOs.Response;
using WebApi.Models;

namespace WebApi.Services;

public class ServiceManagerService
{
    private readonly MongoContext _context;
    private readonly BarbershopService _barbershopService;

    public ServiceManagerService(MongoContext context, BarbershopService barbershopService)
    {
        _context = context;
        _barbershopService = barbershopService;
    }

    // public async Task<List<Service>> GetServices()
    // {
    //     var services = _context.Services
    // }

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
        var berber = await _context.Barbers.Find(b => b.UserId == userId).FirstOrDefaultAsync();
        if (berber == null)
        {
            throw new Exception("unidentified barber");
        }

        var services = await _context.Services.Find(s => s.BarberIds.Contains(userId)).ToListAsync();

        return services.Select(s => new ServiceResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Duracao = s.Duracao,
                Price = s.Price
            })
            .ToList();
    }
}