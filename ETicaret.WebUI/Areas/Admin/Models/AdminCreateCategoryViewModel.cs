using System.ComponentModel.DataAnnotations;

namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminCreateCategoryViewModel
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, ErrorMessage = "En fazla 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "En fazla 500 karakter.")]
    public string? Description { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin (https://...).")]
    [StringLength(500)]
    public string? ImageUrl { get; set; }
}