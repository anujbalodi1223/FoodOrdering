using FoodOrdering.RestaurantService.Data;
using FoodOrdering.RestaurantService.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.RestaurantService.Controllers;

// Called by Order service only. The gateway has no route for /internal.
[ApiController]
[Route("internal/menu")]
public class InternalMenuController : ControllerBase
{
    private readonly RestaurantDbContext _db;

    public InternalMenuController(RestaurantDbContext db)
    {
        _db = db;
    }

    // POST because the list of ids can be long. It only reads data.
    [HttpPost("lookup")]
    public async Task<ActionResult<List<MenuLookupItemDto>>> Lookup(MenuLookupRequest request, CancellationToken ct)
    {
        var ids = request.MenuItemIds.Distinct().ToList();

        var items = await _db.MenuItems
            .AsNoTracking()
            .Where(m => ids.Contains(m.Id))
            .Select(m => new MenuLookupItemDto(
                m.Id,
                m.RestaurantId,
                m.Restaurant!.Name,
                m.Restaurant.IsOpen,
                m.Name,
                m.Price,
                m.IsAvailable))
            .ToListAsync(ct);

        return Ok(items);
    }
}
