using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.DTOs.Response;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceController : ControllerBase
{
    private readonly ServiceManagerService _service;

    public ServiceController(ServiceManagerService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpPost]
    [Route("CreateService")]
    public async Task<IActionResult> CreateService(CreateServiceDto dto)
    {
        try
        {
            var userIdLogged = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _service.CreateService(dto, userIdLogged);
            return Ok(new
            {
                type = "success",
                message = "Service created successfully"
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

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetServices()
    {
        try
        {
            var userIdLogged = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var services = await _service.GetServices(userIdLogged);
            return Ok(services);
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