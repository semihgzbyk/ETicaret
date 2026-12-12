using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ETicaret.WebUI.Areas.Admin.Models;

public class AdminCreateProductViewModel
{
    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150, ErrorMessage = "En fazla 150 karakter.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "En fazla 2000 karakter.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Fiyat zorunludur.")]
    [Range(0.01, 10000000, ErrorMessage = "Fiyat 0'dan büyük olmalı.")]
    public decimal Price { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "İndirimli fiyat 0'dan büyük olmalı.")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Stok 0 veya daha büyük olmalı.")]
    public int Stock { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin (https://...).")]
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin.")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Marka seçin.")]
    public int BrandId { get; set; }

    // Açılır liste verileri (formdan gelmez)
    [BindNever, ValidateNever]
    public List<SelectListItem> Categories { get; set; } = new();

    [BindNever, ValidateNever]
    public List<SelectListItem> Brands { get; set; } = new();
}