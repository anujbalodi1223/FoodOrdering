using FoodOrdering.Contracts;
using FoodOrdering.PaymentService.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.PaymentService.Consumers;

// Fake payment gateway. Real one (Razorpay etc.) can replace ProcessPayment later.
public class OrderPlacedConsumer : IConsumer<OrderPlaced>
{
    private const decimal DemoLimit = 2000;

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

        // already processed this order (duplicate message) -> do nothing
        if (await _db.Payments.AnyAsync(p => p.OrderId == msg.OrderId))
        {
            _logger.LogInformation("Payment for {OrderNumber} already processed, skipping", msg.OrderNumber);
            return;
        }

        var (success, reason) = await ProcessPayment(msg.TotalAmount);

        var payment = new Payment
        {
            OrderId = msg.OrderId,
            OrderNumber = msg.OrderNumber,
            Amount = msg.TotalAmount,
            IsSuccess = success,
            FailureReason = reason
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        if (success)
        {
            await context.Publish(new PaymentSucceeded(msg.OrderId, msg.OrderNumber, msg.CustomerName, msg.CustomerEmail, payment.Id, payment.Amount, payment.CreatedAt));
            _logger.LogInformation("Payment done for {OrderNumber}, Rs. {Amount}", msg.OrderNumber, msg.TotalAmount);
        }
        else
        {
            await context.Publish(new PaymentFailed(msg.OrderId, msg.OrderNumber, msg.CustomerName, msg.CustomerEmail, reason!));
            _logger.LogWarning("Payment failed for {OrderNumber}: {Reason}", msg.OrderNumber, reason);
        }
    }

    private static async Task<(bool Success, string? Reason)> ProcessPayment(decimal amount)
    {
        // pretend we are waiting for the bank
        await Task.Delay(2000);

        if (amount > DemoLimit)
            return (false, $"Amount above demo limit of Rs. {DemoLimit}");

        return (true, null);
    }
}
