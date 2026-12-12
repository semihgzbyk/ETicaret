using ETicaret.Business.Dtos;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.Business.Services;

public class AdminCategoryService : IAdminCategoryService
{
    private readonly IRepository<Category> _categories;

    public AdminCategoryService(IRepository<Category> categories)
    {
        _categories = categories;
    }

    public async Task<List<AdminCategoryDto>> GetAllAsync() =>
        await _categories.Query()
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new AdminCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

    public async Task<AdminCategoryDto?> GetByIdAsync(int id) =>
        await _categories.Query()
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new AdminCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.Products.Count
            })
            .FirstOrDefaultAsync();

    public async Task<(bool Success, string Message)> CreateAsync(CategorySaveDto dto)
    {
        var error = await ValidateAsync(dto, excludeId: null);
        if (error is not null) return (false, error);

        var category = new Category();
        Apply(category, dto);

        await _categories.AddAsync(category);
        return await SaveAsync($"{category.Name} eklendi.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, CategorySaveDto dto)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null) return (false, "Kategori bulunamadı.");

        var error = await ValidateAsync(dto, excludeId: id);
        if (error is not null) return (false, error);

        Apply(category, dto);
        _categories.Update(category);
        return await SaveAsync($"{category.Name} güncellendi.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null) return (false, "Kategori bulunamadı.");

        var productCount = await _categories.Query()
            .Where(c => c.Id == id)
            .Select(c => c.Products.Count)
            .FirstOrDefaultAsync();

        if (productCount > 0)
            return (false, $"Bu kategoride {productCount} ürün var. Önce ürünleri başka bir kategoriye taşıyın veya silin.");

        _categories.Delete(category);
        return await SaveAsync($"{category.Name} silindi.");
    }

    // ---------- Yardımcılar ----------
    private async Task<string?> ValidateAsync(CategorySaveDto d, int? excludeId)
    {
        if (string.IsNullOrWhiteSpace(d.Name)) return "Kategori adı zorunludur.";

        var name = d.Name.Trim();
        if (await _categories.Query().AnyAsync(c => c.Name == name && c.Id != excludeId))
            return "Bu isimde bir kategori zaten var.";

        return null;
    }

    private async Task<(bool Success, string Message)> SaveAsync(string successMessage)
    {
        try
        {
            await _categories.SaveChangesAsync();
            return (true, successMessage);
        }
        catch (DbUpdateException)
        {
            return (false, "Kayıt sırasında bir hata oluştu (aynı isimde başka bir kategori olabilir).");
        }
    }

    private static void Apply(Category c, CategorySaveDto d)
    {
        c.Name = d.Name.Trim();
        c.Description = string.IsNullOrWhiteSpace(d.Description) ? null : d.Description.Trim();
        c.ImageUrl = string.IsNullOrWhiteSpace(d.ImageUrl) ? DefaultImage(c.Name) : d.ImageUrl.Trim();
    }

    private static string DefaultImage(string name) =>
        $"https://placehold.co/600x400/3366ff/ffffff?text={Uri.EscapeDataString(name).Replace("%20", "+")}&font=roboto";
}