using FoodOrdering.Contracts;
using FoodOrdering.NotificationService.Email;
using MassTransit;

namespace FoodOrdering.NotificationService.Consumers;

// each consumer gets its own queue, so every message reaches every service that listens to it

public class WelcomeEmailConsumer : IConsumer<UserRegistered>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public WelcomeEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<UserRegistered> context) =>
        _sender.SendAsync(_templates.Welcome(context.Message), context.CancellationToken);
}

public class OrderPlacedEmailConsumer : IConsumer<OrderPlaced>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public OrderPlacedEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<OrderPlaced> context) =>
        _sender.SendAsync(_templates.OrderPlaced(context.Message), context.CancellationToken);
}

public class PaymentSucceededEmailConsumer : IConsumer<PaymentSucceeded>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public PaymentSucceededEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<PaymentSucceeded> context) =>
        _sender.SendAsync(_templates.PaymentReceived(context.Message), context.CancellationToken);
}

public class PaymentFailedEmailConsumer : IConsumer<PaymentFailed>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public PaymentFailedEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<PaymentFailed> context) =>
        _sender.SendAsync(_templates.PaymentFailed(context.Message), context.CancellationToken);
}

public class OrderStatusEmailConsumer : IConsumer<OrderStatusChanged>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public OrderStatusEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public async Task Consume(ConsumeContext<OrderStatusChanged> context)
    {
        var email = _templates.StatusChanged(context.Message);
        if (email is not null)
            await _sender.SendAsync(email, context.CancellationToken);
    }
}

public class PasswordResetEmailConsumer : IConsumer<PasswordResetRequested>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public PasswordResetEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<PasswordResetRequested> context) =>
        _sender.SendAsync(_templates.PasswordReset(context.Message), context.CancellationToken);
}

public class PasswordChangedEmailConsumer : IConsumer<PasswordChanged>
{
    private readonly EmailSender _sender;
    private readonly EmailTemplates _templates;

    public PasswordChangedEmailConsumer(EmailSender sender, EmailTemplates templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public Task Consume(ConsumeContext<PasswordChanged> context) =>
        _sender.SendAsync(_templates.PasswordChanged(context.Message), context.CancellationToken);
}
