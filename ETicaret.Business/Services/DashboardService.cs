using ETicaret.Business.Dtos;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using ETicaret.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Order> _orderRepository;

    public DashboardService(
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IRepository<Order> orderRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _orderRepository = orderRepository;
    }

    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var orders = _orderRepository.Query().AsNoTracking();

        return new DashboardStatsDto
        {
            ProductCount = await _productRepository.Query().CountAsync(),
            CategoryCount = await _categoryRepository.Query().CountAsync(),
            OrderCount = await orders.CountAsync(),
            PendingOrderCount = await orders.CountAsync(o => o.Status == OrderStatus.Pending),

            // İptal edilen siparişler ciroya dahil değil
            TotalRevenue = await orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SumAsync(o => o.TotalAmount),

            RecentOrders = await orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new RecentOrderDto
                {
                    OrderNumber = o.OrderNumber,
                    OrderDate = o.OrderDate,
                    CustomerName = o.FullName,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount
                })
                .ToListAsync()
        };
    }
}