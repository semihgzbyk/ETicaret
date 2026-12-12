using ETicaret.Business.Dtos;

namespace ETicaret.WebUI.Areas.Admin.Models;

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int OrderCount { get; set; }
    public int PendingOrderCount { get; set; }
    public int UserCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}