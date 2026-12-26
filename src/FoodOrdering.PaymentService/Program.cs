using FoodOrdering.PaymentService.Data;
using FoodOrdering.PaymentService.Gateway;
using FoodOrdering.PaymentService.Services;
using FoodOrdering.Shared;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddJwtAuth(builder.Configuration);

builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<RazorpayOptions>(builder.Configuration.GetSection(RazorpayOptions.SectionName));
builder.Services.AddHttpClient<RazorpayGateway>();
builder.Services.AddScoped<PaymentProcessor>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumers(typeof(Program).Assembly);

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"], builder.Configuration["RabbitMq:VirtualHost"] ?? "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:Username"]!);
            h.Password(builder.Configuration["RabbitMq:Password"]!);
        });

        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

if (DatabaseSetup.ShouldRun(app.Environment.EnvironmentName, app.Configuration))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    if (db.Database.GetMigrations().Any())
        await db.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// open http://localhost:5003 to check if the keys were picked up
app.MapGet("/", (RazorpayGateway razorpay) =>
    razorpay.IsConfigured ? "PaymentService is running" : "PaymentService is running, but Razorpay keys are missing");

app.Run();
