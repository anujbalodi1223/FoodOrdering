using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.PaymentService.Data;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
    {
    }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>(p =>
        {
            p.Property(x => x.OrderNumber).HasMaxLength(20).IsRequired();
            p.Property(x => x.Amount).HasPrecision(10, 2);
            p.Property(x => x.FailureReason).HasMaxLength(200);

            // one payment per order, also protects us if the same message comes twice
            p.HasIndex(x => x.OrderId).IsUnique();
        });
    }
}
