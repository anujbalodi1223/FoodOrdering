using System.Security.Cryptography;
using System.Text;
using FoodOrdering.Contracts;
using FoodOrdering.IdentityService.Data;
using FoodOrdering.IdentityService.Dtos;
using FoodOrdering.IdentityService.Entities;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.IdentityService.Services;

public class AuthService
{
    public static readonly TimeSpan ResetLinkLifetime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan ResendWait = TimeSpan.FromMinutes(1);

    private readonly IdentityDbContext _db;
    private readonly TokenService _tokens;
    private readonly IPasswordHasher<User> _hasher;
    private readonly IPublishEndpoint _publisher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IdentityDbContext db,
        TokenService tokens,
        IPasswordHasher<User> hasher,
        IPublishEndpoint publisher,
        ILogger<AuthService> logger)
    {
        _db = db;
        _tokens = tokens;
        _hasher = hasher;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLower();

        if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("An account with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Role = Roles.User
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        // welcome email is sent by NotificationService
        await _publisher.Publish(new UserRegistered(user.Id, user.Name, user.Email), ct);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null)
            throw new UnauthorizedException("No account found with this email. Please create an account first.");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Wrong password. Try again, or use Forgot password if your account exists.");

        return CreateResponse(user);
    }

    // same response even if email not found, so nobody can check which emails exist
    public async Task ForgotPasswordAsync(string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalized, ct);

        if (user is null)
        {
            _logger.LogInformation("Password reset asked for unknown email");
            return;
        }

        var now = DateTime.UtcNow;

        // dont send again within 1 min
        if (user.PasswordResetExpiresAt is { } expires && expires - ResetLinkLifetime + ResendWait > now)
            return;

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLower();

        user.PasswordResetTokenHash = Hash(token);
        user.PasswordResetExpiresAt = now.Add(ResetLinkLifetime);
        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(
            new PasswordResetRequested(user.Name, user.Email, token, (int)ResetLinkLifetime.TotalMinutes), ct);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct)
    {
        var hash = Hash(request.Token.Trim());
        var user = await _db.Users.FirstOrDefaultAsync(u => u.PasswordResetTokenHash == hash, ct);

        if (user is null || user.PasswordResetExpiresAt <= DateTime.UtcNow)
            throw new BadRequestException("This reset link is invalid or has expired. Please ask for a new one.");

        user.PasswordHash = _hasher.HashPassword(user, request.NewPassword);

        // link works only once
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresAt = null;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Password reset for user {UserId}", user.Id);
        await _publisher.Publish(new PasswordChanged(user.Name, user.Email), ct);
    }

    public async Task<UserDto?> GetUserAsync(int userId, CancellationToken ct)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserStatsDto> GetStatsAsync(CancellationToken ct)
    {
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var total = await _db.Users.CountAsync(u => u.Role == Roles.User, ct);
        var newThisWeek = await _db.Users.CountAsync(u => u.Role == Roles.User && u.CreatedAt >= weekAgo, ct);
        return new UserStatsDto(total, newThisWeek);
    }

    private AuthResponse CreateResponse(User user)
    {
        var (token, expiresAt) = _tokens.CreateToken(user);
        return new AuthResponse(token, expiresAt, ToDto(user));
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLower();

    private static UserDto ToDto(User user) => new(user.Id, user.Name, user.Email, user.Phone, user.Role);
}
