namespace ETicaret.WebUI.Models;

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }   // indirimliyse indirimli fiyat
    public int Quantity { get; set; }
    public int Stock { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}