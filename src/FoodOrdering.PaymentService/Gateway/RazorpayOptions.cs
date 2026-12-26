namespace FoodOrdering.PaymentService.Gateway;

public class RazorpayOptions
{
    public const string SectionName = "Razorpay";

    // test keys, kept in user secrets
    public string KeyId { get; set; } = string.Empty;
    public string KeySecret { get; set; } = string.Empty;
}
