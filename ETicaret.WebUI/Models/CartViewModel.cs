namespace ETicaret.WebUI.Models;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    public int ItemCount => Items.Sum(i => i.Quantity);
}