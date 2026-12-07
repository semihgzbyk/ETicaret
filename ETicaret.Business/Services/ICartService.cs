namespace ETicaret.Business.Services;

public interface ICartService
{
    Task<(bool Success, string Message)> AddToCartAsync(string userId, int productId, int quantity);
    Task<int> GetItemCountAsync(string userId);
}