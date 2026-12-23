using FoodOrdering.OrderService.Entities;

namespace FoodOrdering.OrderService.Features.Orders;

public static class OrderRules
{
    public const decimal FreeDeliveryAbove = 499;
    public const decimal DeliveryFee = 40;

    public static decimal DeliveryFeeFor(decimal itemsTotal) => itemsTotal >= FreeDeliveryAbove ? 0 : DeliveryFee;

    // customer can cancel until the restaurant starts cooking
    public static bool CustomerCanCancel(OrderStatus status) =>
        status is OrderStatus.Pending or OrderStatus.Paid;

    // admin moves the order one step at a time
    public static OrderStatus? NextStatus(OrderStatus status) => status switch
    {
        OrderStatus.Paid => OrderStatus.Preparing,
        OrderStatus.Preparing => OrderStatus.OutForDelivery,
        OrderStatus.OutForDelivery => OrderStatus.Delivered,
        _ => null
    };

    public static bool IsFinal(OrderStatus status) =>
        status is OrderStatus.Delivered or OrderStatus.Cancelled or OrderStatus.PaymentFailed;
}
