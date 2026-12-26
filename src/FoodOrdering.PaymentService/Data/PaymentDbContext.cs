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
            p.Property(x => x.CustomerName).HasMaxLength(100);
            p.Property(x => x.CustomerEmail).HasMaxLength(200);
            p.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            p.Property(x => x.RazorpayOrderId).HasMaxLength(50);
            p.Property(x => x.RazorpayPaymentId).HasMaxLength(50);
            p.Property(x => x.RefundId).HasMaxLength(50);
            p.Ignore(x => x.AmountInPaise);

            // one payment per order, also protects us if the same message comes twice
            p.HasIndex(x => x.OrderId).IsUnique();
            p.HasIndex(x => x.OrderNumber);
        });
    }
}
