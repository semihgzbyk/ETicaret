namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminProductsIndexViewModel
{
    public List<AdminListItemProductViewModel> Products { get; set; } = new();
    public string? Search { get; set; }
}