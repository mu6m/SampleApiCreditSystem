using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.RegularExpressions;

using System.Text;
using Hangfire;
using ApiNet.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ApiNet.Data;
using ApiNet.DTOs;
using ApiNet.Models;

namespace ApiNet.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest req);
    Task<AuthResponse> LoginAsync(LoginRequest req);
    Task<UserInfo?> GetUserAsync(Guid userId);
}

public class AuthService(AppDbContext db, IConfiguration config) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        if (!Regex.IsMatch(req.Username, "^[a-z0-9]+$"))
            throw new InvalidOperationException("Username must contain only lowercase letters and numbers");

        if (req.Password.Length < 8 || !req.Password.Any(char.IsLetter) || !req.Password.Any(char.IsDigit))
            throw new InvalidOperationException("Password must be at least 8 characters and contain both letters and numbers");

        if (await db.Users.AnyAsync(u => u.Email == req.Email))
            throw new InvalidOperationException("Email already in use");
        if (await db.Users.AnyAsync(u => u.Username == req.Username))
            throw new InvalidOperationException("Username already taken");

        var user = new User {
            Id = Guid.NewGuid(),
            Email = req.Email,
            Username = req.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Credits = 500,
            RegisteredAt = DateTime.UtcNow,
            LastCreditGrant = DateTime.UtcNow
        };
        db.Users.Add(user);
        db.CreditTransactions.Add(new CreditTransaction {
            Id = Guid.NewGuid(), UserId = user.Id, Amount = 500,
            Type = TransactionType.Initial, CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        BackgroundJob.Schedule<CreditGrantJob>(j => j.GrantCreditsAsync(user.Id), TimeSpan.FromDays(3));

        return new AuthResponse(GenerateToken(user), ToUserInfo(user));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Identifier || u.Username == req.Identifier);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");
        return new AuthResponse(GenerateToken(user), ToUserInfo(user));
    }

    public async Task<UserInfo?> GetUserAsync(Guid userId)
    {
        var user = await db.Users.FindAsync(userId);
        return user == null ? null : ToUserInfo(user);
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username)
            ],
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserInfo ToUserInfo(User u) => new(u.Id, u.Email, u.Username, u.Credits, u.RegisteredAt);
}
