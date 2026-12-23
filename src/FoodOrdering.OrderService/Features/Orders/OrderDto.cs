using FoodOrdering.OrderService.Entities;

namespace FoodOrdering.OrderService.Features.Orders;

public record OrderItemDto(int MenuItemId, string Name, decimal UnitPrice, int Quantity, decimal LineTotal);

public record OrderDto(
    Guid Id,
    string OrderNumber,
    int RestaurantId,
    string RestaurantName,
    string CustomerName,
    string CustomerEmail,
    string Phone,
    string DeliveryAddress,
    string? Note,
    string Status,
    string? FailureReason,
    decimal ItemsTotal,
    decimal DeliveryFee,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime? PaidAt,
    DateTime? DeliveredAt,
    DateTime? CancelledAt,
    bool CanCancel,
    List<OrderItemDto> Items)
{
    public static OrderDto From(Order o) => new(
        o.Id,
        o.OrderNumber,
        o.RestaurantId,
        o.RestaurantName,
        o.CustomerName,
        o.CustomerEmail,
        o.Phone,
        o.DeliveryAddress,
        o.Note,
        o.Status.ToString(),
        o.FailureReason,
        o.ItemsTotal,
        o.DeliveryFee,
        o.TotalAmount,
        o.CreatedAt,
        o.PaidAt,
        o.DeliveredAt,
        o.CancelledAt,
        OrderRules.CustomerCanCancel(o.Status),
        o.Items.Select(i => new OrderItemDto(i.MenuItemId, i.Name, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity)).ToList());
}
