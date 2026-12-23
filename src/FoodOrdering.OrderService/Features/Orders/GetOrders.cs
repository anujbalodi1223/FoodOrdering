using FoodOrdering.OrderService.Data;
using FoodOrdering.OrderService.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.OrderService.Features.Orders;

public record GetOrderByNumberQuery(string OrderNumber) : IRequest<OrderDto?>;

public record GetMyOrdersQuery(int UserId) : IRequest<List<OrderDto>>;

// admin list, optional status filter
public record GetAllOrdersQuery(string? Status) : IRequest<List<OrderDto>>;

public class GetOrderByNumberHandler : IRequestHandler<GetOrderByNumberQuery, OrderDto?>
{
    private readonly OrderDbContext _db;

    public GetOrderByNumberHandler(OrderDbContext db) => _db = db;

    public async Task<OrderDto?> Handle(GetOrderByNumberQuery request, CancellationToken ct)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderNumber == request.OrderNumber, ct);

        return order is null ? null : OrderDto.From(order);
    }
}

public class GetMyOrdersHandler : IRequestHandler<GetMyOrdersQuery, List<OrderDto>>
{
    private readonly OrderDbContext _db;

    public GetMyOrdersHandler(OrderDbContext db) => _db = db;

    public async Task<List<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken ct)
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == request.UserId)
            .OrderByDescending(o => o.CreatedAt)
            .Take(50)
            .ToListAsync(ct);

        return orders.Select(OrderDto.From).ToList();
    }
}

public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly OrderDbContext _db;

    public GetAllOrdersHandler(OrderDbContext db) => _db = db;

    public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken ct)
    {
        var query = _db.Orders.AsNoTracking().Include(o => o.Items).AsQueryable();

        if (request.Status == "Active")
        {
            query = query.Where(o => o.Status == OrderStatus.Paid
                || o.Status == OrderStatus.Preparing
                || o.Status == OrderStatus.OutForDelivery);
        }
        else if (Enum.TryParse<OrderStatus>(request.Status, out var status))
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Take(200)
            .ToListAsync(ct);

        return orders.Select(OrderDto.From).ToList();
    }
}
