using FoodOrdering.IdentityService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.IdentityService.Data;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(u =>
        {
            u.Property(x => x.Name).HasMaxLength(100).IsRequired();
            u.Property(x => x.Email).HasMaxLength(150).IsRequired();
            u.Property(x => x.Phone).HasMaxLength(20);
            u.Property(x => x.PasswordHash).IsRequired();
            u.Property(x => x.Role).HasMaxLength(20).IsRequired();
            u.Property(x => x.PasswordResetTokenHash).HasMaxLength(64);

            u.HasIndex(x => x.Email).IsUnique();
            u.HasIndex(x => x.PasswordResetTokenHash);
        });
    }
}
