using FoodOrdering.Contracts;
using FoodOrdering.PaymentService.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.PaymentService.Consumers;

// creates a pending payment, the customer pays it from the order page
public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private readonly PaymentDbContext _db;
    private readonly ILogger<OrderPlacedConsumer> _logger;

    public OrderPlacedConsumer(PaymentDbContext db, ILogger<OrderPlacedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var msg = context.Message;

        // same message can come twice -> do nothing
        if (await _db.Payments.AnyAsync(p => p.OrderId == msg.OrderId))
        {
            _logger.LogInformation("Payment for {OrderNumber} already exists, skipping", msg.OrderNumber);
            return;
        }

        _db.Payments.Add(new Payment
        {
            OrderId = msg.OrderId,
            OrderNumber = msg.OrderNumber,
            CustomerName = msg.CustomerName,
            CustomerEmail = msg.CustomerEmail,
            Amount = msg.TotalAmount
        });
        await _db.SaveChangesAsync();

        _logger.LogInformation("Waiting for payment of {OrderNumber}, Rs. {Amount}", msg.OrderNumber, msg.TotalAmount);
    }
}
