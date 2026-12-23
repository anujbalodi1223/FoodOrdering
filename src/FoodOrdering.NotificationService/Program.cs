using FoodOrdering.NotificationService.Email;
using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddSingleton<EmailTemplates>();
builder.Services.AddSingleton<EmailSender>();

builder.Services.AddMassTransit(x =>
{
    // picks up every IConsumer in this project
    x.AddConsumers(typeof(Program).Assembly);

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"], builder.Configuration["RabbitMq:VirtualHost"] ?? "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:Username"]!);
            h.Password(builder.Configuration["RabbitMq:Password"]!);
        });

        // smtp can fail for a moment, try a few times before the message goes to _error queue
        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(10)));
        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
