using ETicaret.Business.Services;
using ETicaret.Entity.Enums;
using ETicaret.WebUI.Areas.Admin.Models;
using ETicaret.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
public class OrdersController : AdminControllerBase
{
    private readonly IAdminOrderService _service;

    public OrdersController(IAdminOrderService service)
    {
        _service = service;
    }

    // ---------- Liste ----------
    public async Task<IActionResult> Index(OrderStatus? status, string? search)
    {
        var orders = await _service.GetAllAsync(status, search);

        return View(new AdminOrdersIndexViewModel
        {
            SelectedStatus = status,
            Search = search,
            StatusCounts = await _service.GetStatusCountsAsync(),
            Orders = orders.Select(o => new AdminListItemOrderViewModel
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                CustomerName = o.CustomerName,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                ItemCount = o.ItemCount
            }).ToList()
        });
    }

    // ---------- Detay ----------
    public async Task<IActionResult> Details(int id)
    {
        var order = await _service.GetByIdAsync(id);
        if (order is null)
        {
            TempData["Error"] = "Sipariş bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(new AdminDetailsOrderViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            FullName = order.FullName,
            Phone = order.Phone,
            City = order.City,
            District = order.District,
            AddressLine = order.AddressLine,
            AllowedNextStatuses = _service.GetAllowedNextStatuses(order.Status).ToList(),
            Lines = order.OrderItems.Select(i => new OrderLineViewModel
            {
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        });
    }

    // ---------- Durum güncelle ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var (success, message) = await _service.UpdateStatusAsync(id, status);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}