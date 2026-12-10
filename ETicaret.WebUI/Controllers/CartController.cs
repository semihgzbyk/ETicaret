using System.Security.Claims;
using ETicaret.Business.Services;
using ETicaret.Entity.Entities;
using ETicaret.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private static string Money(decimal value) => value.ToString("N2") + " ₺";

    // Entity -> ViewModel dönüşümü
    private static CartViewModel BuildViewModel(Cart? cart) => new()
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

    // ---------- Sepet sayfası ----------
    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync(UserId);
        return View(BuildViewModel(cart));
    }

    // ---------- Sepete ekle (giriş yapmamışsa JS giriş sayfasına yönlendirir) ----------
    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Json(new { success = false, requireLogin = true, loginUrl = Url.Action("Login", "Account") });

        var (success, message) = await _cartService.AddToCartAsync(userId, productId, quantity);
        var count = await _cartService.GetItemCountAsync(userId);

        return Json(new { success, message, cartCount = count });
    }

    // ---------- Adet güncelle (AJAX) ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var (success, message) = await _cartService.UpdateQuantityAsync(UserId, productId, quantity);

        var vm = BuildViewModel(await _cartService.GetCartAsync(UserId));
        var item = vm.Items.FirstOrDefault(i => i.ProductId == productId);

        return Json(new
        {
            success,
            message,
            quantity = item?.Quantity ?? 1,
            lineTotal = Money(item?.LineTotal ?? 0),
            cartTotal = Money(vm.TotalAmount),
            cartCount = vm.ItemCount
        });
    }

    // ---------- Üründen çıkar (AJAX) ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var (success, message) = await _cartService.RemoveItemAsync(UserId, productId);

        var vm = BuildViewModel(await _cartService.GetCartAsync(UserId));

        return Json(new
        {
            success,
            message,
            cartTotal = Money(vm.TotalAmount),
            cartCount = vm.ItemCount,
            isEmpty = !vm.Items.Any()
        });
    }
}