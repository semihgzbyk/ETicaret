using ETicaret.Business.Services;
using ETicaret.Entity.Entities;
using ETicaret.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : AdminControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(IDashboardService dashboardService, UserManager<AppUser> userManager)
    {
        _dashboardService = dashboardService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _dashboardService.GetStatsAsync();

        return View(new DashboardViewModel
        {
            ProductCount = stats.ProductCount,
            CategoryCount = stats.CategoryCount,
            OrderCount = stats.OrderCount,
            PendingOrderCount = stats.PendingOrderCount,
            TotalRevenue = stats.TotalRevenue,
            RecentOrders = stats.RecentOrders,
            UserCount = await _userManager.Users.CountAsync()
        });
    }
}