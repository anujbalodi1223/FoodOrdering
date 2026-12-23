using FoodOrdering.RestaurantService.Data;
using FoodOrdering.RestaurantService.Storage;
using FoodOrdering.Shared;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddSingleton<LocalImageStorage>();

var app = builder.Build();

if (DatabaseSetup.ShouldRun(app.Environment.EnvironmentName, app.Configuration))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
    if (db.Database.GetMigrations().Any())
        await db.Database.MigrateAsync();
}

app.UseExceptionHandler();

// restaurant / dish photos uploaded by admin
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
