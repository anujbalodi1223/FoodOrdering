namespace FoodOrdering.OrderService.Entities;

public enum OrderStatus
{
    Pending,        // placed, waiting for payment
    Paid,           // payment done, waiting for restaurant
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled,
    PaymentFailed
}

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;

    // from the JWT of the person who ordered
    public int UserId { get; set; }

    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? Note { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? FailureReason { get; set; }

    public decimal ItemsTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    public bool WasPaid => PaidAt is not null;
}

public class OrderItem
{
    public int Id { get; set; }
    public Guid OrderId { get; set; }

    // copied from Restaurant service at order time, so later price changes don't affect old orders
    public int MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
