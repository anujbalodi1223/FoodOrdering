using FoodOrdering.IdentityService.Data;
using FoodOrdering.IdentityService.Entities;
using FoodOrdering.Shared.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.IdentityService;

// applies migrations and creates the demo admin
public static class DevDatabaseSetup
{
    public const string AdminEmail = "admin@foodordering.dev";
    private const string AdminPassword = "Admin@123";

    public static async Task RunAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<IdentityDbContext>>();

        if (!db.Database.GetMigrations().Any())
        {
            logger.LogWarning("No migrations found. Run Add-Migration InitialCreate for IdentityService first (see README).");
            return;
        }

        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync(u => u.Role == Roles.Admin))
            return;

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var admin = new User { Name = "Admin", Email = AdminEmail, Role = Roles.Admin };
        admin.PasswordHash = hasher.HashPassword(admin, AdminPassword);

        db.Users.Add(admin);
        await db.SaveChangesAsync();

        logger.LogInformation("Created demo admin {Email}", AdminEmail);
    }
}
