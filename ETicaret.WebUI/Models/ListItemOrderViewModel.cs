using ETicaret.Entity.Enums;

namespace ETicaret.WebUI.Models;

public class ListItemOrderViewModel
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
}