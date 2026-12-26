namespace FoodOrdering.PaymentService.Data;

public enum PaymentStatus
{
    Pending,    // waiting for the customer to pay
    Paid,
    Failed,
    Cancelled,  // order cancelled before paying
    Refunded
}

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    // ids given by Razorpay
    public string? RazorpayOrderId { get; set; }
    public string? RazorpayPaymentId { get; set; }
    public string? RefundId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    // Razorpay takes the amount in paise
    public long AmountInPaise => (long)Math.Round(Amount * 100);
}
