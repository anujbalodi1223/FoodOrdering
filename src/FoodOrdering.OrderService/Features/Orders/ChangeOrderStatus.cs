using FoodOrdering.Contracts;
using FoodOrdering.OrderService.Data;
using FoodOrdering.OrderService.Entities;
using FoodOrdering.Shared.Errors;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.OrderService.Features.Orders;

// customer cancels own order (before cooking starts)
public record CancelOrderCommand(string OrderNumber, int UserId, bool IsAdmin) : IRequest<OrderDto>;

// admin moves the order to the next step: Paid -> Preparing -> OutForDelivery -> Delivered
public record AdvanceOrderCommand(string OrderNumber) : IRequest<OrderDto>;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, OrderDto>
{
    private readonly OrderDbContext _db;
    private readonly IPublishEndpoint _publisher;

    public CancelOrderHandler(OrderDbContext db, IPublishEndpoint publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await _db.Orders.Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderNumber == request.OrderNumber, ct)
            ?? throw new NotFoundException("Order not found.");

        if (!request.IsAdmin && order.UserId != request.UserId)
            throw new NotFoundException("Order not found.");

        // admin can cancel anything that isn't finished, customer only before cooking
        var allowed = request.IsAdmin ? !OrderRules.IsFinal(order.Status) : OrderRules.CustomerCanCancel(order.Status);
        if (!allowed)
            throw new ConflictException("This order can't be cancelled anymore. The restaurant has already started on it.");

        order.Status = OrderStatus.Cancelled;
        order.CancelledAt = DateTime.UtcNow;
        order.UpdatedAt = order.CancelledAt;
        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(StatusEvents.From(order), ct);
        return OrderDto.From(order);
    }
}

public class AdvanceOrderHandler : IRequestHandler<AdvanceOrderCommand, OrderDto>
{
    private readonly OrderDbContext _db;
    private readonly IPublishEndpoint _publisher;

    public AdvanceOrderHandler(OrderDbContext db, IPublishEndpoint publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<OrderDto> Handle(AdvanceOrderCommand request, CancellationToken ct)
    {
        var order = await _db.Orders.Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderNumber == request.OrderNumber, ct)
            ?? throw new NotFoundException("Order not found.");

        var next = OrderRules.NextStatus(order.Status)
            ?? throw new ConflictException($"An order that is {order.Status} can't be moved forward.");

        order.Status = next;
        order.UpdatedAt = DateTime.UtcNow;
        if (next == OrderStatus.Delivered)
            order.DeliveredAt = order.UpdatedAt;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(StatusEvents.From(order), ct);
        return OrderDto.From(order);
    }
}

internal static class StatusEvents
{
    public static OrderStatusChanged From(Order o) => new(
        o.Id, o.OrderNumber, o.RestaurantName, o.CustomerName, o.CustomerEmail,
        o.Status.ToString(), o.TotalAmount, o.WasPaid, o.UpdatedAt ?? DateTime.UtcNow);
}
