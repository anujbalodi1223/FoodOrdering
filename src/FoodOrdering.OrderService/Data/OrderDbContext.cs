using FoodOrdering.OrderService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.OrderService.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(o =>
        {
            o.Property(x => x.OrderNumber).HasMaxLength(20).IsRequired();
            o.Property(x => x.RestaurantName).HasMaxLength(100).IsRequired();
            o.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
            o.Property(x => x.CustomerEmail).HasMaxLength(150).IsRequired();
            o.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            o.Property(x => x.DeliveryAddress).HasMaxLength(300).IsRequired();
            o.Property(x => x.Note).HasMaxLength(200);
            o.Property(x => x.FailureReason).HasMaxLength(200);
            o.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            o.Property(x => x.ItemsTotal).HasPrecision(10, 2);
            o.Property(x => x.DeliveryFee).HasPrecision(10, 2);
            o.Property(x => x.TotalAmount).HasPrecision(10, 2);
            o.Ignore(x => x.WasPaid);

            o.HasIndex(x => x.OrderNumber).IsUnique();
            o.HasIndex(x => x.UserId);
            o.HasIndex(x => x.Status);
            o.HasIndex(x => x.CreatedAt);

            o.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(i =>
        {
            i.Property(x => x.Name).HasMaxLength(100).IsRequired();
            i.Property(x => x.UnitPrice).HasPrecision(10, 2);
        });
    }
}
