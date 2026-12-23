namespace FoodOrdering.Contracts;

public record OrderLine(string Name, int Quantity, decimal LineTotal);

// Order service -> Payment, Notification
public record OrderPlaced(
    Guid OrderId,
    string OrderNumber,
    string RestaurantName,
    string CustomerName,
    string CustomerEmail,
    string DeliveryAddress,
    List<OrderLine> Items,
    decimal TotalAmount,
    DateTime PlacedAt);

// Payment service -> Order, Notification
public record PaymentSucceeded(
    Guid OrderId,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    Guid PaymentId,
    decimal Amount,
    DateTime PaidAt);

public record PaymentFailed(
    Guid OrderId,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    string Reason);

// Order service -> Notification, when the restaurant/admin moves the order forward or it gets cancelled
public record OrderStatusChanged(
    Guid OrderId,
    string OrderNumber,
    string RestaurantName,
    string CustomerName,
    string CustomerEmail,
    string Status,
    decimal TotalAmount,
    bool WasPaid,
    DateTime ChangedAt);
