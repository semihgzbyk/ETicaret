using ETicaret.Business.Dtos;
using ETicaret.Business.Services;
using ETicaret.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriesController : AdminControllerBase
{
    private readonly IAdminCategoryService _service;

    public CategoriesController(IAdminCategoryService service)
    {
        _service = service;
    }

    // ---------- Liste ----------
    public async Task<IActionResult> Index()
    {
        var categories = await _service.GetAllAsync();

        return View(new AdminCategoriesIndexViewModel
        {
            Categories = categories.Select(c => new AdminListItemCategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                ProductCount = c.ProductCount
            }).ToList()
        });
    }

    // ---------- Ekle ----------
    [HttpGet]
    public IActionResult Create() => View(new AdminCreateCategoryViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCreateCategoryViewModel model)
    {
        if (ModelState.IsValid)
        {
            var (success, message) = await _service.CreateAsync(ToDto(model));
            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, message);
        }

        return View(model);
    }

    // ---------- Düzenle ----------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null)
        {
            TempData["Error"] = "Kategori bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(new AdminUpdateCategoryViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminUpdateCategoryViewModel model)
    {
        if (ModelState.IsValid)
        {
            var (success, message) = await _service.UpdateAsync(model.Id, ToDto(model));
            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, message);
        }

        return View(model);
    }

    // ---------- Sil ----------
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null)
        {
            TempData["Error"] = "Kategori bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(new AdminDeleteCategoryViewModel
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = category.ProductCount
        });
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, message) = await _service.DeleteAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    private static CategorySaveDto ToDto(AdminCreateCategoryViewModel m) => new()
    {
        Name = m.Name,
        Description = m.Description,
        ImageUrl = m.ImageUrl
    };
}