using FoodOrdering.Contracts;
using FoodOrdering.OrderService.Data;
using FoodOrdering.OrderService.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.OrderService.Consumers;

public class PaymentSucceededConsumer : IConsumer<PaymentSucceeded>
{
    private readonly OrderDbContext _db;
    private readonly ILogger<PaymentSucceededConsumer> _logger;

    public PaymentSucceededConsumer(OrderDbContext db, ILogger<PaymentSucceededConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PaymentSucceeded> context)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == context.Message.OrderId);

        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found for payment", context.Message.OrderId);
            return;
        }

        // message can come twice, only update if still pending
        if (order.Status != OrderStatus.Pending)
            return;

        order.Status = OrderStatus.Paid;
        order.PaidAt = context.Message.PaidAt;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderNumber} marked as paid", order.OrderNumber);
    }
}

public class PaymentFailedConsumer : IConsumer<PaymentFailed>
{
    private readonly OrderDbContext _db;

    public PaymentFailedConsumer(OrderDbContext db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<PaymentFailed> context)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == context.Message.OrderId);

        if (order is null || order.Status != OrderStatus.Pending)
            return;

        order.Status = OrderStatus.PaymentFailed;
        order.FailureReason = context.Message.Reason;
        order.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
