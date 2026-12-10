using ETicaret.Entity.Entities;

namespace ETicaret.WebUI.Models;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    public int ItemCount => Items.Sum(i => i.Quantity);

    public static CartViewModel FromCart(Cart? cart) => new()
    {
        Items = cart?.CartItems
            .Select(i => new CartItemViewModel
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                ImageUrl = i.Product?.ImageUrl,
                UnitPrice = i.Product?.DiscountPrice ?? i.Product?.Price ?? 0,
                Quantity = i.Quantity,
                Stock = i.Product?.Stock ?? 0
            })
            .OrderBy(i => i.ProductName)
            .ToList() ?? new()
    };
}