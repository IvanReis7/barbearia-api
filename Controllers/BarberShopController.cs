


using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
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
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetBarbershops()
    {
        var barbershops = await _service.GetBarbershops();
        return Ok(barbershops);
    }
    [Authorize]
    [HttpPost]
    [Route("CreateBarbershopForOwner")]
    public async Task<IActionResult> CreateBarbershopForOwner([FromBody] CreateBarbershopDto dto)
    {
        try
        {
            var userIdLogged = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var barbershopCreated = await _service.CreateBarbershopForOwner(dto, userIdLogged);
            return Ok(barbershopCreated);
        }
        catch (Exception e)
        {
            return BadRequest(new { type = "error", message = e.Message });
        }
    }

    [HttpGet("check-barbershop")]
    [Authorize]
    public async Task<IActionResult> CheckBarbershop()
    {
        var userIdLogged = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var hasBarbershop = await _service.CheckBarbershop(userIdLogged);
        return Ok(new { hasBarbershop });
    }

    [Authorize]
    [HttpGet]
    [Route("get-barbershop-id")]
    public async Task<string> GetBarbershopId()
    {
        var userIdLogged = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return await _service.GetBarbershopId(userIdLogged);
    }
}