


using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BarbersController : ControllerBase
{
    private readonly BarberService _service;

    public BarbersController(BarberService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetBarbers()
    {
        var barbers = await _service.GetBarbers();
        return Ok(barbers);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBarber([FromBody] Barber barber)
    {
        var barberCreated = await _service.CreateBarber(barber);
        return Ok(barberCreated);
    }
}