using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Controllers;

public class ServiceController : ControllerBase
{
    private readonly ServiceManagerService _service;

    public ServiceController(ServiceManagerService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateService(CreateServiceDto dto)
    {
        try
        {
            var ServiceCreated = await _service.CreateService(dto);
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
}