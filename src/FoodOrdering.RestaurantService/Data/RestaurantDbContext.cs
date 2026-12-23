using FoodOrdering.RestaurantService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.RestaurantService.Data;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
    {
    }

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(r =>
        {
            r.Property(x => x.Name).HasMaxLength(100).IsRequired();
            r.Property(x => x.Cuisine).HasMaxLength(100);
            r.Property(x => x.Area).HasMaxLength(100);
            r.Property(x => x.Description).HasMaxLength(300);
            r.Property(x => x.Rating).HasPrecision(2, 1);
            r.Property(x => x.CostForTwo).HasPrecision(10, 2);
            r.Property(x => x.ImageUrl).HasMaxLength(300);

            r.HasMany(x => x.MenuItems)
                .WithOne(m => m.Restaurant)
                .HasForeignKey(m => m.RestaurantId);
        });

        modelBuilder.Entity<MenuItem>(m =>
        {
            m.Property(x => x.Name).HasMaxLength(100).IsRequired();
            m.Property(x => x.Description).HasMaxLength(300);
            m.Property(x => x.Category).HasMaxLength(50);
            m.Property(x => x.Price).HasPrecision(10, 2);
            m.Property(x => x.ImageUrl).HasMaxLength(300);
        });

        SeedData.Apply(modelBuilder);
    }
}
