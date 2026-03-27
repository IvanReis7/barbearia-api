

using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs.Auth;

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

    public async Task<User?> Login(LoginDto dto)
    {
        var user = await _context.Users.Find(u => u.Email == dto.Email)
        .FirstOrDefaultAsync();

        if(user == null)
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
}