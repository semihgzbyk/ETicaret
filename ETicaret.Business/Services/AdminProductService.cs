using ETicaret.Business.Dtos;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.Business.Services;

public class AdminProductService : IAdminProductService
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Brand> _brands;
    private readonly IRepository<OrderItem> _orderItems;
    private readonly IRepository<CartItem> _cartItems;

    public AdminProductService(
        IRepository<Product> products,
        IRepository<Category> categories,
        IRepository<Brand> brands,
        IRepository<OrderItem> orderItems,
        IRepository<CartItem> cartItems)
    {
        _products = products;
        _categories = categories;
        _brands = brands;
        _orderItems = orderItems;
        _cartItems = cartItems;
    }

    public async Task<List<Product>> GetAllAsync(string? search)
    {
        var query = _products.Query()
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        return await query.OrderByDescending(p => p.Id).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) => _products.GetByIdAsync(id);

    public async Task<List<Category>> GetCategoriesAsync() =>
        (await _categories.GetAllAsync()).OrderBy(c => c.Name).ToList();

    public async Task<List<Brand>> GetBrandsAsync() =>
        (await _brands.GetAllAsync()).OrderBy(b => b.Name).ToList();

    public async Task<(bool Success, string Message)> CreateAsync(ProductSaveDto dto)
    {
        var error = await ValidateAsync(dto);
        if (error is not null) return (false, error);

        var product = new Product();
        Apply(product, dto);

        await _products.AddAsync(product);
        await _products.SaveChangesAsync();
        return (true, $"{product.Name} eklendi.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, ProductSaveDto dto)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return (false, "Ürün bulunamadı.");

        var error = await ValidateAsync(dto);
        if (error is not null) return (false, error);

        Apply(product, dto);
        _products.Update(product);
        await _products.SaveChangesAsync();
        return (true, $"{product.Name} güncellendi.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return (false, "Ürün bulunamadı.");

        // Geçmiş siparişlerde yer alan ürün silinirse sipariş kayıtları bozulur
        if (await _orderItems.Query().AnyAsync(i => i.ProductId == id))
            return (false, "Bu ürün siparişlerde yer aldığı için silinemez. Stoğunu 0 yaparak satıştan kaldırabilirsiniz.");

        // Kullanıcıların sepetlerinden çıkar
        var inCarts = await _cartItems.Query().Where(i => i.ProductId == id).ToListAsync();
        foreach (var item in inCarts) _cartItems.Delete(item);

        _products.Delete(product);

        try
        {
            await _products.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return (false, "Ürün silinirken bir hata oluştu.");
        }

        return (true, $"{product.Name} silindi.");
    }

    // ---------- Yardımcılar ----------
    private async Task<string?> ValidateAsync(ProductSaveDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Name)) return "Ürün adı zorunludur.";
        if (d.Price <= 0) return "Fiyat 0'dan büyük olmalı.";
        if (d.DiscountPrice is not null && (d.DiscountPrice <= 0 || d.DiscountPrice >= d.Price))
            return "İndirimli fiyat 0'dan büyük ve normal fiyattan küçük olmalı.";
        if (d.Stock < 0) return "Stok negatif olamaz.";
        if (!await _categories.Query().AnyAsync(c => c.Id == d.CategoryId)) return "Geçerli bir kategori seçin.";
        if (!await _brands.Query().AnyAsync(b => b.Id == d.BrandId)) return "Geçerli bir marka seçin.";
        return null;
    }

    private static void Apply(Product p, ProductSaveDto d)
    {
        p.Name = d.Name.Trim();
        p.Description = string.IsNullOrWhiteSpace(d.Description) ? null : d.Description.Trim();
        p.Price = d.Price;
        p.DiscountPrice = d.DiscountPrice;
        p.Stock = d.Stock;
        p.IsFeatured = d.IsFeatured;
        p.CategoryId = d.CategoryId;
        p.BrandId = d.BrandId;
        p.ImageUrl = string.IsNullOrWhiteSpace(d.ImageUrl) ? DefaultImage(p.Name) : d.ImageUrl.Trim();
    }

    private static string DefaultImage(string name) =>
        $"https://placehold.co/600x400/3366ff/ffffff?text={Uri.EscapeDataString(name).Replace("%20", "+")}&font=roboto";
}