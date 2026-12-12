using ETicaret.Entity.Enums;
using ETicaret.WebUI.Models;

namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminDetailsOrderViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;

    public List<OrderLineViewModel> Lines { get; set; } = new();
    public List<OrderStatus> AllowedNextStatuses { get; set; } = new();
}