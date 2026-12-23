namespace FoodOrdering.Shared;

public static class DatabaseSetup
{
    // apply migrations on startup only in Development (or when asked via config)
    public static bool ShouldRun(string environment, Microsoft.Extensions.Configuration.IConfiguration config) =>
        environment == "Development" || string.Equals(config["Database:SetupOnStartup"], "true", StringComparison.OrdinalIgnoreCase);
}
