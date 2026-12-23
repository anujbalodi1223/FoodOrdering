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

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly RestaurantDbContext _db;
    private readonly LocalImageStorage _images;

    public RestaurantsController(RestaurantDbContext db, LocalImageStorage images)
    {
        _db = db;
        _images = images;
    }

    [HttpGet]
    public async Task<ActionResult<List<RestaurantSummaryDto>>> GetAll([FromQuery] string? search, CancellationToken ct)
    {
        var query = _db.Restaurants.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.Name.Contains(term) || r.Cuisine.Contains(term)
                || r.MenuItems.Any(m => m.Name.Contains(term)));
        }

        var restaurants = await query
            .OrderByDescending(r => r.IsOpen)
            .ThenByDescending(r => r.Rating)
            .Select(r => new RestaurantSummaryDto(
                r.Id, r.Name, r.Description, r.Cuisine, r.Area, r.Rating, r.DeliveryTimeMins, r.CostForTwo,
                r.IsOpen, r.ImageUrl, r.MenuItems.Any(m => m.IsVeg), r.MenuItems.Count))
            .ToListAsync(ct);

        return Ok(restaurants);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RestaurantDetailsDto>> GetById(int id, CancellationToken ct)
    {
        var r = await _db.Restaurants
            .AsNoTracking()
            .Include(x => x.MenuItems)
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException("Restaurant not found.");

        return Ok(ToDetails(r));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<ActionResult<RestaurantDetailsDto>> Create(SaveRestaurantRequest request, CancellationToken ct)
    {
        var restaurant = new Restaurant();
        Apply(restaurant, request);

        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, ToDetails(restaurant));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RestaurantDetailsDto>> Update(int id, SaveRestaurantRequest request, CancellationToken ct)
    {
        var restaurant = await _db.Restaurants.Include(r => r.MenuItems).FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new NotFoundException("Restaurant not found.");

        var oldImage = restaurant.ImageUrl;
        Apply(restaurant, request);
        await _db.SaveChangesAsync(ct);

        if (oldImage != restaurant.ImageUrl)
            _images.Delete(oldImage);

        return Ok(ToDetails(restaurant));
    }

    // quick open / close from the admin list
    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id:int}/open")]
    public async Task<IActionResult> SetOpen(int id, [FromQuery] bool isOpen, CancellationToken ct)
    {
        var restaurant = await _db.Restaurants.FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new NotFoundException("Restaurant not found.");

        restaurant.IsOpen = isOpen;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("images")]
    [RequestSizeLimit(LocalImageStorage.MaxBytes + 100_000)]
    public async Task<ActionResult<ImageUploadResult>> UploadImage(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var url = await _images.SaveAsync(stream, file.FileName, file.Length, ct);
        return Ok(new ImageUploadResult(url));
    }

    private static void Apply(Restaurant r, SaveRestaurantRequest request)
    {
        r.Name = request.Name.Trim();
        r.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        r.Cuisine = request.Cuisine.Trim();
        r.Area = request.Area.Trim();
        r.Rating = Math.Round(request.Rating, 1);
        r.DeliveryTimeMins = request.DeliveryTimeMins;
        r.CostForTwo = request.CostForTwo;
        r.IsOpen = request.IsOpen;
        r.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl;
    }

    internal static MenuItemDto ToDto(MenuItem m) =>
        new(m.Id, m.Name, m.Description, m.Category, m.Price, m.IsVeg, m.IsBestseller, m.IsAvailable, m.ImageUrl);

    private static RestaurantDetailsDto ToDetails(Restaurant r)
    {
        var menu = r.MenuItems
            .OrderBy(m => m.Category)
            .ThenByDescending(m => m.IsBestseller)
            .ThenBy(m => m.Name)
            .Select(ToDto)
            .ToList();

        return new RestaurantDetailsDto(r.Id, r.Name, r.Description, r.Cuisine, r.Area, r.Rating, r.DeliveryTimeMins,
            r.CostForTwo, r.IsOpen, r.ImageUrl, menu);
    }
}
