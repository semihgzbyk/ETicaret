using ETicaret.Entity.Enums;

namespace ETicaret.WebUI.Models;

public class DetailsOrderViewModel
{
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

    public string StatusText => Status.ToText();
}