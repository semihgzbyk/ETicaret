using ETicaret.Business.Dtos;
using ETicaret.Entity.Entities;

namespace ETicaret.Business.Services;

public interface IAdminProductService
{
    Task<List<Product>> GetAllAsync(string? search);
    Task<Product?> GetByIdAsync(int id);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Brand>> GetBrandsAsync();
    Task<(bool Success, string Message)> CreateAsync(ProductSaveDto dto);
    Task<(bool Success, string Message)> UpdateAsync(int id, ProductSaveDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}