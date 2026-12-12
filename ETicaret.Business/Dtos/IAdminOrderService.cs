using ETicaret.Business.Dtos;
using ETicaret.Entity.Entities;
using ETicaret.Entity.Enums;

namespace ETicaret.Business.Services;

public interface IAdminOrderService
{
    Task<List<AdminOrderListItemDto>> GetAllAsync(OrderStatus? status, string? search);
    Task<Dictionary<OrderStatus, int>> GetStatusCountsAsync();
    Task<Order?> GetByIdAsync(int id);
    IReadOnlyList<OrderStatus> GetAllowedNextStatuses(OrderStatus current);
    Task<(bool Success, string Message)> UpdateStatusAsync(int id, OrderStatus newStatus);
}