using FoodOrdering.Contracts;
using FoodOrdering.PaymentService.Data;
using FoodOrdering.PaymentService.Gateway;
using FoodOrdering.PaymentService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.PaymentService.Consumers;

// order cancelled -> refund if it was paid, otherwise just close the payment
public class OrderCancelledConsumer : IConsumer<OrderStatusChanged>
{
    private readonly PaymentDbContext _db;
    private readonly RazorpayGateway _razorpay;
    private readonly PaymentProcessor _processor;

    public OrderCancelledConsumer(PaymentDbContext db, RazorpayGateway razorpay, PaymentProcessor processor)
    {
        _db = db;
        _razorpay = razorpay;
        _processor = processor;
    }

    public async Task Consume(ConsumeContext<OrderStatusChanged> context)
    {
        if (context.Message.Status != "Cancelled")
            return;

        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.OrderId == context.Message.OrderId);
        if (payment is null)
            return;

        // if Razorpay is down this throws and MassTransit tries again
        if (payment.Status == PaymentStatus.Paid)
        {
            await _processor.RefundAsync(payment, context.CancellationToken);
            return;
        }

        if (payment.Status is not (PaymentStatus.Pending or PaymentStatus.Cancelled))
            return;

        payment.Status = PaymentStatus.Cancelled;
        await _db.SaveChangesAsync();

        // popup was closed but the money may have gone through anyway
        if (payment.RazorpayOrderId is not null)
        {
            var paidId = await _razorpay.FindPaidPaymentAsync(payment.RazorpayOrderId, context.CancellationToken);
            if (paidId is not null)
                await _processor.MarkPaidAsync(payment, paidId, context.CancellationToken);
        }
    }
}
