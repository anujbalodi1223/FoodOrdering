using FoodOrdering.Shared.Auth;

namespace FoodOrdering.IdentityService.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.User;

    // only hash of reset token saved, real token goes in email
    public string? PasswordResetTokenHash { get; set; }
    public DateTime? PasswordResetExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
