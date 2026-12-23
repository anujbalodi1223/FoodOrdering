using System.ComponentModel.DataAnnotations;
using FoodOrdering.Contracts;
using FoodOrdering.OrderService.Clients;
using FoodOrdering.OrderService.Data;
using FoodOrdering.OrderService.Entities;
using FoodOrdering.Shared.Errors;
using MassTransit;
using MediatR;

namespace FoodOrdering.OrderService.Features.Orders;

public class PlaceOrderRequest
{
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    [Required, Phone, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Note { get; set; }

    [Required, MinLength(1), MaxLength(30)]
    public List<CartItem> Items { get; set; } = new();
}

public class CartItem
{
    public int MenuItemId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; }
}

// who is ordering comes from the token, not from the request body
public record PlaceOrderCommand(int UserId, string CustomerName, string CustomerEmail, PlaceOrderRequest Request)
    : IRequest<OrderDto>;

public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, OrderDto>
{
    private readonly OrderDbContext _db;
    private readonly RestaurantApiClient _restaurantApi;
    private readonly IPublishEndpoint _publisher;

    public PlaceOrderHandler(OrderDbContext db, RestaurantApiClient restaurantApi, IPublishEndpoint publisher)
    {
        _db = db;
        _restaurantApi = restaurantApi;
        _publisher = publisher;
    }

    public async Task<OrderDto> Handle(PlaceOrderCommand command, CancellationToken ct)
    {
        var request = command.Request;

        // same item added twice in the cart -> merge it
        var cart = request.Items
            .GroupBy(i => i.MenuItemId)
            .Select(g => new { MenuItemId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        // never trust prices from the frontend, take them from Restaurant service
        var menuItems = await _restaurantApi.GetMenuItemsAsync(cart.Select(c => c.MenuItemId), ct);

        if (menuItems.Count != cart.Count)
            throw new BadRequestException("Some items in your cart are no longer on the menu.");

        if (menuItems.Any(m => m.RestaurantId != request.RestaurantId))
            throw new BadRequestException("All items must be from the same restaurant.");

        if (!menuItems[0].RestaurantOpen)
            throw new BadRequestException($"{menuItems[0].RestaurantName} is closed right now.");

        var unavailable = menuItems.Where(m => !m.IsAvailable).Select(m => m.Name).ToList();
        if (unavailable.Count > 0)
            throw new BadRequestException($"Not available right now: {string.Join(", ", unavailable)}");

        var order = new Order
        {
            OrderNumber = "ORD-" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            UserId = command.UserId,
            RestaurantId = request.RestaurantId,
            RestaurantName = menuItems[0].RestaurantName,
            CustomerName = command.CustomerName,
            CustomerEmail = command.CustomerEmail,
            Phone = request.Phone.Trim(),
            DeliveryAddress = request.DeliveryAddress.Trim(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
        };

        foreach (var c in cart)
        {
            var menuItem = menuItems.First(m => m.Id == c.MenuItemId);
            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Name = menuItem.Name,
                UnitPrice = menuItem.Price,
                Quantity = c.Quantity
            });
        }

        order.ItemsTotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.DeliveryFee = OrderRules.DeliveryFeeFor(order.ItemsTotal);
        order.TotalAmount = order.ItemsTotal + order.DeliveryFee;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        // Payment service picks this up from RabbitMQ
        await _publisher.Publish(new OrderPlaced(
            order.Id,
            order.OrderNumber,
            order.RestaurantName,
            order.CustomerName,
            order.CustomerEmail,
            order.DeliveryAddress,
            order.Items.Select(i => new OrderLine(i.Name, i.Quantity, i.UnitPrice * i.Quantity)).ToList(),
            order.TotalAmount,
            order.CreatedAt), ct);

        return OrderDto.From(order);
    }
}
