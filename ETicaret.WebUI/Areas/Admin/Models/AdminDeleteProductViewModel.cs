namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminDeleteProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}