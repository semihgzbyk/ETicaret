using System.Globalization;
using System.Security.Claims;
using ETicaret.Business.Dtos;
using ETicaret.Business.Services;
using ETicaret.Entity.Entities;
using ETicaret.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly UserManager<AppUser> _userManager;

    public OrdersController(
        ICartService cartService,
        IOrderService orderService,
        UserManager<AppUser> userManager)
    {
        _cartService = cartService;
        _orderService = orderService;
        _userManager = userManager;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ---------- Ödeme formu ----------
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cartVm = CartViewModel.FromCart(await _cartService.GetCartAsync(UserId));
        if (!cartVm.Items.Any())
            return RedirectToAction("Index", "Cart");

        var user = await _userManager.GetUserAsync(User);
        return View(new CheckoutViewModel
        {
            FullName = user?.FullName ?? string.Empty,
            Items = cartVm.Items
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cartVm = CartViewModel.FromCart(await _cartService.GetCartAsync(UserId));
        if (!cartVm.Items.Any())
            return RedirectToAction("Index", "Cart");

        model.Items = cartVm.Items;   // hata olursa formu tekrar gösterirken lazım

        if (!IsExpiryValid(model.ExpiryDate))
            ModelState.AddModelError(nameof(model.ExpiryDate), "Kartın son kullanma tarihi geçmiş.");

        if (!ModelState.IsValid)
            return View(model);

        var (success, message, orderNumber) = await _orderService.CreateOrderAsync(UserId, new CreateOrderRequest
        {
            FullName = model.FullName,
            Phone = model.Phone,
            City = model.City,
            District = model.District,
            AddressLine = model.AddressLine
        });

        if (!success)
        {
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        return RedirectToAction(nameof(Confirmation), new { orderNumber });
    }

    // ---------- Sipariş alındı sayfası ----------
    public async Task<IActionResult> Confirmation(string orderNumber)
    {
        var order = await _orderService.GetOrderByNumberAsync(UserId, orderNumber);
        if (order is null) return NotFound();

        return View(ToDetails(order));
    }

    // ---------- Siparişlerim ----------
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetUserOrdersAsync(UserId);

        return View(new OrdersIndexViewModel
        {
            Orders = orders.Select(o => new ListItemOrderViewModel
            {
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                ItemCount = o.OrderItems.Sum(i => i.Quantity)
            }).ToList()
        });
    }

    // ---------- Sipariş detayı ----------
    public async Task<IActionResult> Details(string orderNumber)
    {
        var order = await _orderService.GetOrderByNumberAsync(UserId, orderNumber);
        if (order is null)
        {
            TempData["Error"] = "Sipariş bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(ToDetails(order));
    }

    // ---------- Yardımcılar ----------
    private static bool IsExpiryValid(string value)
    {
        if (!DateTime.TryParseExact(value, "MM/yy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            return false;

        // Kart, son kullanma ayının sonuna kadar geçerlidir
        return new DateTime(date.Year, date.Month, 1).AddMonths(1) > DateTime.Today;
    }

    private static DetailsOrderViewModel ToDetails(Order o) => new()
    {
        OrderNumber = o.OrderNumber,
        OrderDate = o.OrderDate,
        Status = o.Status,
        TotalAmount = o.TotalAmount,
        FullName = o.FullName,
        Phone = o.Phone,
        City = o.City,
        District = o.District,
        AddressLine = o.AddressLine,
        Lines = o.OrderItems.Select(i => new OrderLineViewModel
        {
            ProductName = i.ProductName,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity
        }).ToList()
    };
}