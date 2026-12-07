using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;

namespace ETicaret.Business.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<(bool Success, string Message)> AddToCartAsync(string userId, int productId, int quantity)
    {
        if (quantity < 1) return (false, "Adet en az 1 olmalı.");

        var product = await _productRepository.GetByIdAsync(productId);
        if (product is null) return (false, "Ürün bulunamadı.");
        if (product.Stock < 1) return (false, "Bu ürün tükendi.");

        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null)
        {
            cart = new Cart { AppUserId = userId };
            await _cartRepository.AddAsync(cart);
        }

        var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
        var newQuantity = (item?.Quantity ?? 0) + quantity;

        if (newQuantity > product.Stock)
            return (false, $"Stokta yalnızca {product.Stock} adet var.");

        if (item is null)
            cart.CartItems.Add(new CartItem { ProductId = productId, Quantity = newQuantity });
        else
            item.Quantity = newQuantity;

        await _cartRepository.SaveChangesAsync();
        return (true, $"{product.Name} sepete eklendi.");
    }

    public async Task<int> GetItemCountAsync(string userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        return cart?.CartItems.Sum(i => i.Quantity) ?? 0;
    }
}