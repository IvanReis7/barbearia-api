

using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApi.Config;

namespace WebApi.Services.Auth;

public class AuthService
{
    private readonly MongoContext _context;

    public AuthService(MongoContext context)
    {
        _context = context;
    }

    public async Task<User> Register(RegisterDto registerDto)
    {
        var exists = await _context.Users.Find(u => u.Email == registerDto.Email)
        .AnyAsync();

        if (exists)
        {
            throw new Exception("Email Já Cadastrado");
        }
        var hash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            PasswordHash = hash,
            Role = "Owner"
        };

        await _context.Users.InsertOneAsync(user);
        return user;
    }

    public async Task<string?> Login(User user, JwtSettings jwtSettings)
    {
        return await GenerateToken(user, jwtSettings);
    }

    public async Task<User?> GetUserValidated(LoginDto dto)
    {
        var user = await _context.Users.Find(u => u.Email == dto.Email)
        .FirstOrDefaultAsync();

        if (user == null)
        {
            return null;
        }

        var validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

        if (!validPassword)
        {
            return null;
        }

        return user;
    }

    private async Task<string> GenerateToken(User user, JwtSettings jwtSettings)
    {
        string? barbershopId = null;

        barbershopId = await _context.Barbershops
            .Find(b => b.OwnerUserId == user.Id)
            .Project(b => b.Id)
            .FirstOrDefaultAsync();

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id!),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

        if (!string.IsNullOrEmpty(barbershopId))
        {
            claims.Add(new Claim("barbershopId", barbershopId));
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}