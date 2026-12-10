using ETicaret.Business.Dtos;
using ETicaret.Entity.Entities;

namespace ETicaret.Business.Services;

public interface IOrderService
{
    Task<(bool Success, string Message, string? OrderNumber)> CreateOrderAsync(string userId, CreateOrderRequest request);
    Task<Order?> GetOrderByNumberAsync(string userId, string orderNumber);
    Task<List<Order>> GetUserOrdersAsync(string userId);
}