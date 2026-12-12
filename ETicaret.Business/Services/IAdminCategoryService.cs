using ETicaret.Business.Dtos;

namespace ETicaret.Business.Services;

public interface IAdminCategoryService
{
    Task<List<AdminCategoryDto>> GetAllAsync();
    Task<AdminCategoryDto?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> CreateAsync(CategorySaveDto dto);
    Task<(bool Success, string Message)> UpdateAsync(int id, CategorySaveDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}