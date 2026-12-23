using FoodOrdering.IdentityService;
using FoodOrdering.IdentityService.Data;
using FoodOrdering.IdentityService.Entities;
using FoodOrdering.IdentityService.Services;
using FoodOrdering.Shared;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddAppRateLimits();

builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<AuthService>();

// only publishes (welcome / reset emails go through NotificationService)
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"], builder.Configuration["RabbitMq:VirtualHost"] ?? "/", h =>
        {
            h.Username(builder.Configuration["RabbitMq:Username"]!);
            h.Password(builder.Configuration["RabbitMq:Password"]!);
        });
    });
});

var app = builder.Build();

if (DatabaseSetup.ShouldRun(app.Environment.EnvironmentName, app.Configuration))
    await DevDatabaseSetup.RunAsync(app);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();

// quick check that the service is up: open http://localhost:5004 in the browser
app.MapGet("/", () => "IdentityService is running");

app.Run();
