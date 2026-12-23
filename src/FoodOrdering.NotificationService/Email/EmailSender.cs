using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace FoodOrdering.NotificationService.Email;

public record EmailMessage(string To, string Subject, string HtmlBody);

public class EmailSender
{
    private readonly EmailOptions _options;
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(IOptions<EmailOptions> options, ILogger<EmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    // throws on failure so MassTransit retries the message
    public async Task SendAsync(EmailMessage email, CancellationToken ct)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_options.From, _options.FromName),
            Subject = email.Subject,
            Body = email.HtmlBody,
            IsBodyHtml = true
        };
        message.To.Add(email.To);

        if (!string.IsNullOrWhiteSpace(_options.ReplyTo))
            message.ReplyToList.Add(_options.ReplyTo);

        using var client = CreateClient();
        await client.SendMailAsync(message, ct);

        _logger.LogInformation("Email '{Subject}' sent to {To}", email.Subject, email.To);
    }

    private SmtpClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_options.Host))
        {
            var folder = Path.GetFullPath(_options.PickupFolder);
            Directory.CreateDirectory(folder);

            return new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = folder
            };
        }

        return new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_options.UserName, _options.Password)
        };
    }
}
