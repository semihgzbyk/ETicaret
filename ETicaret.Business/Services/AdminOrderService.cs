using ETicaret.Business.Dtos;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using ETicaret.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.Business.Services;

public class AdminOrderService : IAdminOrderService
{
    // İzin verilen durum geçişleri
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Transitions = new()
    {
        [OrderStatus.Pending] = new[] { OrderStatus.Preparing, OrderStatus.Cancelled },
        [OrderStatus.Preparing] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
        [OrderStatus.Shipped] = new[] { OrderStatus.Delivered }
    };

    private readonly IRepository<Order> _orders;
    private readonly IRepository<Product> _products;

    public AdminOrderService(IRepository<Order> orders, IRepository<Product> products)
    {
        _orders = orders;
        _products = products;
    }

    public IReadOnlyList<OrderStatus> GetAllowedNextStatuses(OrderStatus current) =>
        Transitions.TryGetValue(current, out var next) ? next : Array.Empty<OrderStatus>();

    public async Task<List<AdminOrderListItemDto>> GetAllAsync(OrderStatus? status, string? search)
    {
        var query = _orders.Query().AsNoTracking();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(o => o.OrderNumber.Contains(s) || o.FullName.Contains(s));
        }

        return await query
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new AdminOrderListItemDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                CustomerName = o.FullName,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                ItemCount = o.OrderItems.Sum(i => i.Quantity)
            })
            .ToListAsync();
    }

    public async Task<Dictionary<OrderStatus, int>> GetStatusCountsAsync()
    {
        var counts = await _orders.Query()
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return counts.ToDictionary(x => x.Status, x => x.Count);
    }

    public async Task<Order?> GetByIdAsync(int id) =>
        await _orders.Query()
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<(bool Success, string Message)> UpdateStatusAsync(int id, OrderStatus newStatus)
    {
        var order = await _orders.Query()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return (false, "Sipariş bulunamadı.");

        if (!GetAllowedNextStatuses(order.Status).Contains(newStatus))
            return (false, "Sipariş mevcut durumundan seçilen duruma geçirilemez.");

        // İptalde ürünlerin stoğunu geri ekle
        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.OrderItems)
            {
                var product = await _products.GetByIdAsync(item.ProductId);
                if (product is not null)
                    product.Stock += item.Quantity;
            }
        }

        order.Status = newStatus;
        _orders.Update(order);

        // Tek SaveChanges: durum + stoklar birlikte kaydedilir
        await _orders.SaveChangesAsync();
        return (true, $"{order.OrderNumber} numaralı siparişin durumu güncellendi.");
    }
}