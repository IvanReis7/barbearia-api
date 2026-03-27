

using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Auth;
using WebApi.Services.Auth;

namespace WebApi.Controllers.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try
        {
            var user = await _service.Register(dto);
            return Ok(new
            {
                user.Id,
                user.Email,
                user.Name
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

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _service.Login(dto);

        if (user == null)
        {
            return Unauthorized("Dados Inválidos");
        }
        return Ok(user);
    }
}