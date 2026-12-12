using ETicaret.Entity.Enums;

namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminOrdersIndexViewModel
{
    public List<AdminListItemOrderViewModel> Orders { get; set; } = new();
    public OrderStatus? SelectedStatus { get; set; }
    public string? Search { get; set; }
    public Dictionary<OrderStatus, int> StatusCounts { get; set; } = new();

    public int TotalCount => StatusCounts.Values.Sum();
}