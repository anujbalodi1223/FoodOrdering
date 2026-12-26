using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.PaymentService.Dtos;

// what React needs to open the Razorpay popup
public record CheckoutDto(
    string KeyId,
    string RazorpayOrderId,
    long AmountInPaise,
    string CustomerName,
    string CustomerEmail);

public class VerifyPaymentRequest
{
    [Required]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required]
    public string RazorpaySignature { get; set; } = string.Empty;
}
