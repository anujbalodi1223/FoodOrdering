using FoodOrdering.RestaurantService.Data;
using FoodOrdering.RestaurantService.Dtos;
using FoodOrdering.RestaurantService.Entities;
using FoodOrdering.RestaurantService.Storage;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.RestaurantService.Controllers;

// admin only: manage the menu of one restaurant
[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/restaurants/{restaurantId:int}/menu")]
public class MenuController : ControllerBase
{
    private readonly RestaurantDbContext _db;
    private readonly LocalImageStorage _images;

    public MenuController(RestaurantDbContext db, LocalImageStorage images)
    {
        _db = db;
        _images = images;
    }

    [HttpPost]
    public async Task<ActionResult<MenuItemDto>> Add(int restaurantId, SaveMenuItemRequest request, CancellationToken ct)
    {
        if (!await _db.Restaurants.AnyAsync(r => r.Id == restaurantId, ct))
            throw new NotFoundException("Restaurant not found.");

        var item = new MenuItem { RestaurantId = restaurantId };
        Apply(item, request);

        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync(ct);

        return Ok(RestaurantsController.ToDto(item));
    }

    [HttpPut("{itemId:int}")]
    public async Task<ActionResult<MenuItemDto>> Update(int restaurantId, int itemId, SaveMenuItemRequest request, CancellationToken ct)
    {
        var item = await Find(restaurantId, itemId, ct);

        var oldImage = item.ImageUrl;
        Apply(item, request);
        await _db.SaveChangesAsync(ct);

        if (oldImage != item.ImageUrl)
            _images.Delete(oldImage);

        return Ok(RestaurantsController.ToDto(item));
    }

    // old orders keep their own copy of name + price, so deleting is safe
    [HttpDelete("{itemId:int}")]
    public async Task<IActionResult> Delete(int restaurantId, int itemId, CancellationToken ct)
    {
        var item = await Find(restaurantId, itemId, ct);

        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync(ct);
        _images.Delete(item.ImageUrl);

        return NoContent();
    }

    private async Task<MenuItem> Find(int restaurantId, int itemId, CancellationToken ct) =>
        await _db.MenuItems.FirstOrDefaultAsync(m => m.Id == itemId && m.RestaurantId == restaurantId, ct)
        ?? throw new NotFoundException("Menu item not found.");

    private static void Apply(MenuItem m, SaveMenuItemRequest request)
    {
        m.Name = request.Name.Trim();
        m.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        m.Category = request.Category.Trim();
        m.Price = request.Price;
        m.IsVeg = request.IsVeg;
        m.IsBestseller = request.IsBestseller;
        m.IsAvailable = request.IsAvailable;
        m.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl;
    }
}
