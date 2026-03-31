

using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Services;

public class ServiceManagerService
{
    private readonly MongoContext _context;

    public ServiceManagerService(MongoContext context)
    {
        _context = context;
    }

    // public async Task<List<Service>> GetServices()
    // {
    //     var services = _context.Services
    // }

    public async Task<Service> CreateService([FromBody] CreateServiceDto dto)
    {
        var exists = await this.ValidateIfTheServiceExists(dto);

        if (exists)
        {
            throw new Exception("Serviço já Cadastrado");
        }

        var servico = new Service
        {
            Name = dto.Name,
            Price = dto.Price
        };
        await _context.Services.InsertOneAsync(servico);
        return servico;
    }

    public async Task<bool> ValidateIfTheServiceExists(CreateServiceDto dto)
    {
        return await _context.Services
            .Find(s => s.Name == dto.Name)
            .AnyAsync();
    }
}