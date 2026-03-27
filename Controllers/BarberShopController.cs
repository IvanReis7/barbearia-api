


using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class BarberShopController : ControllerBase
{
    private readonly BarbershopService _service;

    public BarberShopController(BarbershopService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetBarbershops()
    {
        var barbershops = await _service.GetBarbershops();
        return Ok(barbershops);
    }

    public async Task<IActionResult> CreateBarbershop([FromBody] Barbershop barbershop)
    {
        var barbershopCreated = await _service.CreateBarbershop(barbershop);
        return Ok(barbershopCreated);
    }
}