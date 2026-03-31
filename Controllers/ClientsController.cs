using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly ClientService _service;

    public ClientsController(ClientService service)
    {
        _service = service;
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        var clients = await _service.GetAll();
        return Ok(clients);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateClient([FromBody] Client client)
    {
        var clientCreated = await _service.CreateClient(client);
        return Ok(clientCreated);
    }

}


