using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace FoodOrdering.PaymentService.Gateway;

// small wrapper over the Razorpay REST api
public class RazorpayGateway
{
    private readonly HttpClient _http;
    private readonly RazorpayOptions _options;

    public RazorpayGateway(HttpClient http, IOptions<RazorpayOptions> options)
    {
        _http = http;
        _options = options.Value;

        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.KeyId}:{_options.KeySecret}"));
        _http.BaseAddress = new Uri("https://api.razorpay.com/v1/");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
    }

    public string KeyId => _options.KeyId;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.KeyId) && !string.IsNullOrWhiteSpace(_options.KeySecret);

    public async Task<string> CreateOrderAsync(long amountInPaise, string receipt, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("orders",
            new { amount = amountInPaise, currency = "INR", receipt, payment_capture = 1 }, ct);
        response.EnsureSuccessStatusCode();

        var order = await response.Content.ReadFromJsonAsync<RazorpayEntity>(ct);
        return order!.Id;
    }

    // for when the money went through but the browser closed before telling us
    public async Task<string?> FindPaidPaymentAsync(string razorpayOrderId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"orders/{razorpayOrderId}/payments", ct);
        response.EnsureSuccessStatusCode();

        var list = await response.Content.ReadFromJsonAsync<RazorpayPaymentList>(ct);
        return list?.Items.FirstOrDefault(p => p.Status == "captured")?.Id;
    }

    // signature = HMAC SHA256 of "order_id|payment_id" with our secret, so nobody can fake a payment
    public bool IsValidSignature(string razorpayOrderId, string razorpayPaymentId, string signature)
    {
        var data = Encoding.UTF8.GetBytes($"{razorpayOrderId}|{razorpayPaymentId}");
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_options.KeySecret), data);
        var expected = Convert.ToHexString(hash).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
    }

    public async Task<string> RefundAsync(string razorpayPaymentId, long amountInPaise, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync($"payments/{razorpayPaymentId}/refund", new { amount = amountInPaise }, ct);
        response.EnsureSuccessStatusCode();

        var refund = await response.Content.ReadFromJsonAsync<RazorpayEntity>(ct);
        return refund!.Id;
    }

    private record RazorpayEntity([property: JsonPropertyName("id")] string Id);

    private record RazorpayPayment(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("status")] string Status);

    private record RazorpayPaymentList([property: JsonPropertyName("items")] List<RazorpayPayment> Items);
}
