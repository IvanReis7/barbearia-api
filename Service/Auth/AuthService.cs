using MongoDB.Driver;
using WebApi.Data;
using WebApi.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApi.Config;
using WebApi.DTOs;


namespace WebApi.Services.Auth;

public class AuthService
{
    private readonly MongoContext _context;
    private readonly BarberService _barberService;

    public AuthService(MongoContext context, BarberService barberService)
    {
        _context = context;
        _barberService = barberService;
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

    public async Task<bool> ValidateUserIsOwner(string? idUser)
    {
        return await _context.Users
            .Find(u => u.Id == idUser && u.Role == "Owner")
            .AnyAsync();
    }

    public async Task<CreateNewBarberDto> CreateNewBarberForBarbershop(CreateNewBarberDto dto, string userId)
    {
        using var session = await _context.Client.StartSessionAsync();
        session.StartTransaction();

        try
        {
            await ApplyValidationsCreatingUser(dto, userId);
            var barbershop = await _context.Barbershops
                .Find(session, b => b.OwnerUserId == userId)
                .FirstOrDefaultAsync();

            if (barbershop == null)
                throw new Exception("No barbershop found for this user");

            var user = await CreateNewUser(dto, userId, session);

            var barber = await _barberService.RegisterNewBarber(dto, user.Id, barbershop.Id, session);

            await session.CommitTransactionAsync();

            return new CreateNewBarberDto
            {
                Name = barber.Name,
                Email = barber.Email,
                Phone = barber.Phone
            };
        }
        catch
        {
            await session.AbortTransactionAsync();
            throw;
        }
    }

    public async Task<User> CreateNewUser(CreateNewBarberDto dto, string userId, IClientSessionHandle session)
    {
        var hashPassword = HashPassword(dto.Password);

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = hashPassword,
            Role = "Barber"
        };

        await _context.Users.InsertOneAsync(session, user); 

        return user;
    }

    private async Task<bool> ApplyValidationsCreatingUser(CreateNewBarberDto dto, string userId)
    {
        var isOwner = await ValidateUserIsOwner(userId);
        if (!isOwner)
        {
            throw new Exception("Restricted functionality for owners only.");
        }

        var existingEmail = await _context.Users.Find(b => b.Email.ToLower() == dto.Email.ToLower()).AnyAsync();
        if (existingEmail)
        {
            throw new Exception("User with this email already exists");
        }

        return true;
    }

    private string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}