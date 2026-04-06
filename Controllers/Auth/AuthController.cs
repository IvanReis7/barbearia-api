

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApi.Config;
using WebApi.DTOs.Auth;
using WebApi.Services.Auth;
using WebApi.DTOs;
using System.Security.Claims;
using WebApi.Services;

namespace WebApi.Controllers.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;
    private readonly JwtSettings _jwtSettings;

    public AuthController(AuthService service, IOptions<JwtSettings> jwtOptions)
    {
        _service = service;
        _jwtSettings = jwtOptions.Value;;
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
        var user = await _service.GetUserValidated(dto);
        if (user == null)
            return Unauthorized(new { message = "Usuario não encontrado" });

        var token = await _service.Login(user, _jwtSettings);

        if (token == null)
            return Unauthorized(new { message = "Email ou senha inválidos" });

        return Ok(new
        {
            User = new
            {
                name = user.Name
            },
            
            token
        });
    }
    
    [Authorize]
    [HttpPost("create-professional")]
    public async Task<IActionResult> CreateProfessional([FromBody] CreateNewBarberDto dto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _service.CreateNewBarberForBarbershop(dto, userId);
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