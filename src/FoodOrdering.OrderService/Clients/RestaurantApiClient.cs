namespace FoodOrdering.OrderService.Clients;

public record MenuLookupItem(int Id, int RestaurantId, string RestaurantName, bool RestaurantOpen, string Name, decimal Price, bool IsAvailable);

// Typed HttpClient for the Restaurant service
public class RestaurantApiClient
{
    private readonly HttpClient _http;

    public RestaurantApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<MenuLookupItem>> GetMenuItemsAsync(IEnumerable<int> menuItemIds, CancellationToken ct)
    {
        var response = await _http.PostAsJsonAsync("internal/menu/lookup", new { menuItemIds }, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<MenuLookupItem>>(ct) ?? new();
    }
}
