using FoodOrdering.OrderService.Data;
using FoodOrdering.OrderService.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.OrderService.Features.Orders;

public record DayRevenueDto(string Date, decimal Revenue, int Orders);
public record TopItemDto(string Name, int Quantity, decimal Revenue);
public record RestaurantRevenueDto(string RestaurantName, int Orders, decimal Revenue);
public record StatusCountDto(string Status, int Count);

public record DashboardDto(
    decimal TotalRevenue,
    int TotalOrders,
    int OrdersToday,
    decimal RevenueToday,
    int ActiveOrders,
    decimal AverageOrderValue,
    List<DayRevenueDto> Last7Days,
    List<TopItemDto> TopItems,
    List<RestaurantRevenueDto> Restaurants,
    List<StatusCountDto> ByStatus);

// utcOffsetMinutes lets "today" match the admin's time zone
public record GetDashboardQuery(int UtcOffsetMinutes) : IRequest<DashboardDto>;

public class GetDashboardHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private static readonly OrderStatus[] Earning =
        [OrderStatus.Paid, OrderStatus.Preparing, OrderStatus.OutForDelivery, OrderStatus.Delivered];

    private readonly OrderDbContext _db;

    public GetDashboardHandler(OrderDbContext db) => _db = db;

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken ct)
    {
        var offset = TimeSpan.FromMinutes(Math.Clamp(request.UtcOffsetMinutes, -720, 840));

        // simple and fine for a demo sized db: load the needed columns and group in memory
        var orders = await _db.Orders
            .AsNoTracking()
            .Select(o => new { o.Status, o.TotalAmount, o.CreatedAt, o.RestaurantName })
            .ToListAsync(ct);

        var paid = orders.Where(o => Earning.Contains(o.Status)).ToList();

        var localToday = DateTime.UtcNow.Add(offset).Date;
        DateTime LocalDay(DateTime utc) => utc.Add(offset).Date;

        var today = paid.Where(o => LocalDay(o.CreatedAt) == localToday).ToList();

        var last7 = Enumerable.Range(0, 7)
            .Select(i => localToday.AddDays(-6 + i))
            .Select(day =>
            {
                var dayOrders = paid.Where(o => LocalDay(o.CreatedAt) == day).ToList();
                return new DayRevenueDto(day.ToString("yyyy-MM-dd"), dayOrders.Sum(o => o.TotalAmount), dayOrders.Count);
            })
            .ToList();

        var items = await _db.Orders
            .AsNoTracking()
            .SelectMany(o => o.Items, (o, i) => new { o.Status, i.Name, i.Quantity, i.UnitPrice })
            .ToListAsync(ct);

        var topItems = items
            .Where(i => Earning.Contains(i.Status))
            .GroupBy(i => i.Name)
            .Select(g => new TopItemDto(g.Key, g.Sum(i => i.Quantity), g.Sum(i => i.UnitPrice * i.Quantity)))
            .OrderByDescending(x => x.Quantity)
            .Take(5)
            .ToList();

        var restaurants = paid
            .GroupBy(o => o.RestaurantName)
            .Select(g => new RestaurantRevenueDto(g.Key, g.Count(), g.Sum(o => o.TotalAmount)))
            .OrderByDescending(x => x.Revenue)
            .ToList();

        var byStatus = orders
            .GroupBy(o => o.Status)
            .Select(g => new StatusCountDto(g.Key.ToString(), g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        var active = orders.Count(o => o.Status is OrderStatus.Paid or OrderStatus.Preparing or OrderStatus.OutForDelivery);
        var totalRevenue = paid.Sum(o => o.TotalAmount);

        return new DashboardDto(
            totalRevenue,
            paid.Count,
            today.Count,
            today.Sum(o => o.TotalAmount),
            active,
            paid.Count == 0 ? 0 : Math.Round(totalRevenue / paid.Count, 0),
            last7,
            topItems,
            restaurants,
            byStatus);
    }
}
