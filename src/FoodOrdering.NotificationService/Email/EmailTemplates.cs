using System.Net;
using FoodOrdering.Contracts;
using Microsoft.Extensions.Options;

namespace FoodOrdering.NotificationService.Email;

public class EmailTemplates
{
    private readonly EmailOptions _options;
    private readonly TimeZoneInfo _timeZone;

    public EmailTemplates(IOptions<EmailOptions> options)
    {
        _options = options.Value;
        _timeZone = TimeZoneInfo.TryFindSystemTimeZoneById(_options.TimeZone, out var tz) ? tz : TimeZoneInfo.Utc;
    }

    public EmailMessage Welcome(UserRegistered m)
    {
        var body = Layout($"""
            <h2 style="margin:0 0 8px">Welcome to FoodOrdering, {E(FirstName(m.Name))}!</h2>
            <p style="color:#6b7280;margin:0 0 4px">Your account is ready. Browse restaurants near you and get your favourite food delivered.</p>
            {Button(_options.ClientUrl, "Find something to eat")}
            """);

        return new EmailMessage(m.Email, "Welcome to FoodOrdering 🍽", body);
    }

    public EmailMessage OrderPlaced(OrderPlaced m)
    {
        var rows = string.Join("", m.Items.Select(i => Row($"{E(i.Name)} x {i.Quantity}", Money(i.LineTotal))));

        var body = Layout($"""
            <h2 style="margin:0 0 8px">We got your order!</h2>
            <p style="color:#6b7280;margin:0 0 20px">Hi {E(FirstName(m.CustomerName))}, your order from <strong>{E(m.RestaurantName)}</strong> has been placed. We'll let you know once the payment goes through.</p>
            <table style="width:100%;border-collapse:collapse;font-size:14px">
              {rows}
              {Row("<strong>Total</strong>", $"<strong>{Money(m.TotalAmount)}</strong>")}
              {Row("Deliver to", E(m.DeliveryAddress))}
              {Row("Placed at", Local(m.PlacedAt))}
              {Row("Order", m.OrderNumber)}
            </table>
            {Button(OrderLink(m.OrderNumber), "Track your order")}
            """);

        return new EmailMessage(m.CustomerEmail, $"Order placed: {m.RestaurantName} ({m.OrderNumber})", body);
    }

    public EmailMessage PaymentReceived(PaymentSucceeded m)
    {
        var body = Layout($"""
            <h2 style="margin:0 0 8px">Payment received ✅</h2>
            <p style="color:#6b7280;margin:0 0 4px">Hi {E(FirstName(m.CustomerName))}, we received {Money(m.Amount)} for order <strong>{m.OrderNumber}</strong>. The restaurant will start preparing it shortly.</p>
            {Button(OrderLink(m.OrderNumber), "Track your order")}
            """);

        return new EmailMessage(m.CustomerEmail, $"Payment received for {m.OrderNumber}", body);
    }

    public EmailMessage PaymentFailed(PaymentFailed m)
    {
        var body = Layout($"""
            <h2 style="margin:0 0 8px">Payment failed</h2>
            <p style="color:#6b7280;margin:0 0 4px">Hi {E(FirstName(m.CustomerName))}, the payment for order <strong>{m.OrderNumber}</strong> didn't go through.</p>
            <p style="color:#6b7280;margin:8px 0 0">Reason: {E(m.Reason)}</p>
            {Button(_options.ClientUrl, "Order again")}
            """);

        return new EmailMessage(m.CustomerEmail, $"Payment failed for {m.OrderNumber}", body);
    }

    // only some status changes are worth an email
    public EmailMessage? StatusChanged(OrderStatusChanged m)
    {
        var (title, text) = m.Status switch
        {
            "OutForDelivery" => ("Your food is on the way 🛵", $"Your order from {E(m.RestaurantName)} has left the restaurant and will reach you soon."),
            "Delivered" => ("Delivered. Enjoy your meal! 😋", $"Your order from {E(m.RestaurantName)} has been delivered. Thanks for ordering with us."),
            "Cancelled" => ("Order cancelled", m.WasPaid
                ? $"Your order from {E(m.RestaurantName)} has been cancelled. Your refund of {Money(m.TotalAmount)} has been started and usually reaches you in 5-7 working days."
                : $"Your order from {E(m.RestaurantName)} has been cancelled."),
            _ => (null, null)
        };

        if (title is null)
            return null;

        var body = Layout($"""
            <h2 style="margin:0 0 8px">{title}</h2>
            <p style="color:#6b7280;margin:0 0 4px">Hi {E(FirstName(m.CustomerName))}, {text}</p>
            <p style="color:#6b7280;margin:8px 0 0;font-size:13px">Order {m.OrderNumber}</p>
            {Button(OrderLink(m.OrderNumber), "View order")}
            """);

        return new EmailMessage(m.CustomerEmail, $"{title} ({m.OrderNumber})", body);
    }

    public EmailMessage PasswordReset(PasswordResetRequested m)
    {
        var body = Layout($"""
            <h2 style="margin:0 0 8px">Reset your password</h2>
            <p style="color:#6b7280;margin:0 0 4px">Hi {E(FirstName(m.Name))}, we got a request to reset the password for your FoodOrdering account.</p>
            {Button($"{_options.ClientUrl}/reset-password?token={m.Token}", "Choose a new password")}
            <p style="color:#6b7280;font-size:13px;margin:0">This link works once and expires in {m.ValidForMinutes} minutes.
              If you didn't ask for this, you can ignore this email. Your password stays the same.</p>
            """);

        return new EmailMessage(m.Email, "Reset your FoodOrdering password", body);
    }

    public EmailMessage PasswordChanged(PasswordChanged m)
    {
        var body = Layout($"""
            <h2 style="margin:0 0 8px">Your password was changed</h2>
            <p style="color:#6b7280;margin:0 0 4px">Hi {E(FirstName(m.Name))}, the password for your FoodOrdering account was just changed.</p>
            {Button($"{_options.ClientUrl}/login", "Log in")}
            <p style="color:#6b7280;font-size:13px;margin:0">If this wasn't you, reset your password again right away.</p>
            """);

        return new EmailMessage(m.Email, "Your FoodOrdering password was changed", body);
    }

    private string OrderLink(string orderNumber) => $"{_options.ClientUrl}/orders/{orderNumber}";

    private string Local(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), _timeZone).ToString("d MMM yyyy, h:mm tt");

    private static string Money(decimal amount) => $"₹{amount:N0}";

    private static string FirstName(string name) => name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name;

    // full width button, inline one was going outside the card on mobile
    private static string Button(string url, string text) => $"""
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="margin:24px 0">
          <tr>
            <td align="center" style="border-radius:10px;background:#6d28d9">
              <a href="{url}" target="_blank"
                 style="display:block;padding:14px 16px;color:#ffffff;font-size:15px;font-weight:600;text-decoration:none;border-radius:10px">
                {text}
              </a>
            </td>
          </tr>
        </table>
        """;

    private static string Row(string label, string value) =>
        $"""<tr><td style="padding:8px 0;color:#6b7280;border-bottom:1px solid #eee">{label}</td><td style="padding:8px 0;text-align:right;font-weight:600;border-bottom:1px solid #eee">{value}</td></tr>""";

    private static string Layout(string content) => $"""
        <div style="background:#f6f5fb;padding:24px 12px;font-family:Segoe UI,Arial,sans-serif;color:#1f2937">
          <div style="max-width:520px;margin:0 auto;background:#ffffff;border-radius:14px;padding:28px 24px;box-sizing:border-box">
            <div style="font-weight:700;color:#6d28d9;margin-bottom:18px">🍽 FoodOrdering</div>
            {content}
          </div>
          <p style="max-width:520px;margin:14px auto 0;text-align:center;color:#9ca3af;font-size:12px">
            This is an automated email from FoodOrdering, please don't reply to it.
          </p>
        </div>
        """;

    private static string E(string text) => WebUtility.HtmlEncode(text);
}
