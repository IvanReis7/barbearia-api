


using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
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

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetBarbers()
    {
        var barbers = await _service.GetBarbers();
        return Ok(barbers);
    }

    [Authorize]
    [HttpPost("CreateBarberForOwner")]
    public async Task<IActionResult> CreateBarberForOwner([FromBody] CreateBarberDto dto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var barberCreated = await _service.CreateBarberForOwner(dto, userId);
            return Ok(barberCreated);
        }
        catch (Exception e)
        {
            return BadRequest(new { type = "error", message = e.Message });
        }

    }

    [Authorize]
    [HttpPost("CreateNewBarber")]
    public async Task<IActionResult> CreateNewBarberForBarbershop([FromBody] CreateNewBarberDto dto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var newBarberCreated = await _service.CreateNewBarberForBarbershop(dto, userId);
            return Ok(new
            {
                type = "success",
                message = "Barber created successfully"
            });
        }
        catch (Exception e)
        {
            return BadRequest(new
            {
                message = e.Message
            });
        }

    }
}