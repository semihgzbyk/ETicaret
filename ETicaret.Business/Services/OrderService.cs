using ETicaret.Business.Dtos;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using ETicaret.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.Business.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepository;
    private readonly ICartRepository _cartRepository;

    public OrderService(IRepository<Order> orderRepository, ICartRepository cartRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
    }

    public async Task<(bool Success, string Message, string? OrderNumber)> CreateOrderAsync(
        string userId, CreateOrderRequest request)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null || !cart.CartItems.Any())
            return (false, "Sepetiniz boş.", null);

        // Stok kontrolü
        foreach (var item in cart.CartItems)
        {
            if (item.Product is null)
                return (false, "Sepetinizdeki bir ürün artık mevcut değil.", null);

            if (item.Product.Stock < item.Quantity)
                return (false, $"{item.Product.Name} için stokta yalnızca {item.Product.Stock} adet var.", null);
        }

        var order = new Order
        {
            AppUserId = userId,
            OrderNumber = $"ET-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}",
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            FullName = request.FullName,
            Phone = request.Phone,
            City = request.City,
            District = request.District,
            AddressLine = request.AddressLine,
            OrderItems = cart.CartItems.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product!.Name,                      // siparişteki ad ve fiyat o anki hâliyle saklanır
                UnitPrice = i.Product.DiscountPrice ?? i.Product.Price,
                Quantity = i.Quantity
            }).ToList()
        };
        order.TotalAmount = order.OrderItems.Sum(i => i.UnitPrice * i.Quantity);

        // Stok düş, sepeti boşalt
        foreach (var item in cart.CartItems)
            item.Product!.Stock -= item.Quantity;
        cart.CartItems.Clear();

        // Tek SaveChanges: sipariş + stok + sepet birlikte kaydedilir
        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        return (true, "Siparişiniz alındı.", order.OrderNumber);
    }

    public async Task<Order?> GetOrderByNumberAsync(string userId, string orderNumber)
    {
        return await _orderRepository.Query()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && o.AppUserId == userId);
    }

    public async Task<List<Order>> GetUserOrdersAsync(string userId)
    {
        return await _orderRepository.Query()
            .Include(o => o.OrderItems)
            .Where(o => o.AppUserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}