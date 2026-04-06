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
    [HttpGet]
    [Route("get-barbers-for-owner")]
    public async Task<IActionResult> GetBarbersForOwner()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var barbers = await _service.GetBarbersForOwner(userId);
            return Ok(barbers);
        }
        catch (Exception e)
        {
            return BadRequest(new { type = "error", message = e.Message });
        }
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
}