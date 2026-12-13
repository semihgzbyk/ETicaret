namespace ETicaret.WebAPI.Dtos;

public record CreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    decimal? DiscountPrice,
    int Stock,
    string? ImageUrl,
    int CategoryId,
    int BrandId);

public record UpdateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    decimal? DiscountPrice,
    int Stock,
    string? ImageUrl,
    int CategoryId,
    int BrandId);

public record ProductResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    decimal? DiscountPrice,
    int Stock,
    string? ImageUrl,
    int CategoryId,
    string CategoryName,
    int BrandId,
    string BrandName);

public record DecreaseStockRequest(int Quantity);