using System.Security.Claims;
using ETicaret.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Giriş yapmamışsa JS, kullanıcıyı giriş sayfasına yönlendirecek
        if (userId is null)
            return Json(new { success = false, requireLogin = true, loginUrl = Url.Action("Login", "Account") });

        var (success, message) = await _cartService.AddToCartAsync(userId, productId, quantity);
        var count = await _cartService.GetItemCountAsync(userId);

        return Json(new { success, message, cartCount = count });
    }
}