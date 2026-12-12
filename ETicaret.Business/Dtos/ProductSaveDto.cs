namespace ETicaret.Business.Dtos;

public class ProductSaveDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
}