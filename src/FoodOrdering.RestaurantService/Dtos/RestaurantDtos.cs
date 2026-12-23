using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.RestaurantService.Dtos;

public record RestaurantSummaryDto(
    int Id,
    string Name,
    string? Description,
    string Cuisine,
    string Area,
    decimal Rating,
    int DeliveryTimeMins,
    decimal CostForTwo,
    bool IsOpen,
    string? ImageUrl,
    bool HasVeg,
    int MenuCount);

public record MenuItemDto(
    int Id,
    string Name,
    string? Description,
    string Category,
    decimal Price,
    bool IsVeg,
    bool IsBestseller,
    bool IsAvailable,
    string? ImageUrl);

public record RestaurantDetailsDto(
    int Id,
    string Name,
    string? Description,
    string Cuisine,
    string Area,
    decimal Rating,
    int DeliveryTimeMins,
    decimal CostForTwo,
    bool IsOpen,
    string? ImageUrl,
    List<MenuItemDto> Menu);

public class SaveRestaurantRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Required, MaxLength(100)]
    public string Cuisine { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Area { get; set; } = string.Empty;

    [Range(0, 5)]
    public decimal Rating { get; set; }

    [Range(5, 180)]
    public int DeliveryTimeMins { get; set; } = 30;

    [Range(0, 100000)]
    public decimal CostForTwo { get; set; }

    public bool IsOpen { get; set; } = true;

    [MaxLength(300)]
    public string? ImageUrl { get; set; }
}

public class SaveMenuItemRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal Price { get; set; }

    public bool IsVeg { get; set; }
    public bool IsBestseller { get; set; }
    public bool IsAvailable { get; set; } = true;

    [MaxLength(300)]
    public string? ImageUrl { get; set; }
}

public record ImageUploadResult(string Url);

// used by Order service to get current prices
public class MenuLookupRequest
{
    [Required, MinLength(1)]
    public List<int> MenuItemIds { get; set; } = new();
}

public record MenuLookupItemDto(int Id, int RestaurantId, string RestaurantName, bool RestaurantOpen, string Name, decimal Price, bool IsAvailable);
