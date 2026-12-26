using FoodOrdering.Contracts;
using FoodOrdering.PaymentService.Data;
using FoodOrdering.PaymentService.Gateway;
using MassTransit;

namespace FoodOrdering.PaymentService.Services;

// used by the API (customer pays) and the consumer (order cancelled)
public class PaymentProcessor
{
    private readonly PaymentDbContext _db;
    private readonly RazorpayGateway _razorpay;
    private readonly IPublishEndpoint _publisher;
    private readonly ILogger<PaymentProcessor> _logger;

    public PaymentProcessor(PaymentDbContext db, RazorpayGateway razorpay, IPublishEndpoint publisher, ILogger<PaymentProcessor> logger)
    {
        _db = db;
        _razorpay = razorpay;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task MarkPaidAsync(Payment payment, string razorpayPaymentId, CancellationToken ct)
    {
        payment.RazorpayPaymentId = razorpayPaymentId;
        payment.PaidAt = DateTime.UtcNow;

        // order got cancelled while the customer was paying, so send the money back
        if (payment.Status == PaymentStatus.Cancelled)
        {
            await RefundAsync(payment, ct);
            return;
        }

        // publish before saving: if RabbitMQ is down the payment stays Pending and can be checked again
        await _publisher.Publish(new PaymentSucceeded(
            payment.OrderId, payment.OrderNumber, payment.CustomerName, payment.CustomerEmail,
            payment.Id, payment.Amount, payment.PaidAt.Value), ct);

        payment.Status = PaymentStatus.Paid;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Payment done for {OrderNumber}, Rs. {Amount}", payment.OrderNumber, payment.Amount);
    }

    public async Task RefundAsync(Payment payment, CancellationToken ct)
    {
        // old demo payments have no Razorpay id, there is no money to return
        if (payment.RazorpayPaymentId is not null)
            payment.RefundId = await _razorpay.RefundAsync(payment.RazorpayPaymentId, payment.AmountInPaise, ct);

        payment.Status = PaymentStatus.Refunded;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Refund {RefundId} started for {OrderNumber}", payment.RefundId, payment.OrderNumber);
    }
}
