using ETicaret.Entity.Entities;

namespace ETicaret.Business.Services;

public interface ICartService
{
    Task<(bool Success, string Message)> AddToCartAsync(string userId, int productId, int quantity);
    Task<int> GetItemCountAsync(string userId);
    Task<Cart?> GetCartAsync(string userId);
    Task<(bool Success, string Message)> UpdateQuantityAsync(string userId, int productId, int quantity);
    Task<(bool Success, string Message)> RemoveItemAsync(string userId, int productId);
}