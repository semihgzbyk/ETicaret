using ETicaret.Business.Dtos;
using ETicaret.Business.Services;
using ETicaret.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ETicaret.WebUI.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductsController : AdminControllerBase
{
    private readonly IAdminProductService _service;

    public ProductsController(IAdminProductService service)
    {
        _service = service;
    }

    // ---------- Liste ----------
    public async Task<IActionResult> Index(string? search)
    {
        var products = await _service.GetAllAsync(search);

        return View(new AdminProductsIndexViewModel
        {
            Search = search,
            Products = products.Select(p => new AdminListItemProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name ?? "-",
                BrandName = p.Brand?.Name ?? "-",
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                Stock = p.Stock,
                IsFeatured = p.IsFeatured
            }).ToList()
        });
    }

    // ---------- Ekle ----------
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminCreateProductViewModel();
        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCreateProductViewModel model)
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

        await FillListsAsync(model);
        return View(model);
    }

    // ---------- Düzenle ----------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var model = new AdminUpdateProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            IsFeatured = product.IsFeatured,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId
        };
        await FillListsAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminUpdateProductViewModel model)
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

        await FillListsAsync(model);
        return View(model);
    }

    // ---------- Sil ----------
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            TempData["Error"] = "Ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(new AdminDeleteProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            ImageUrl = product.ImageUrl
        });
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, message) = await _service.DeleteAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    // ---------- Yardımcılar ----------
    private async Task FillListsAsync(AdminCreateProductViewModel model)
    {
        model.Categories = (await _service.GetCategoriesAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        model.Brands = (await _service.GetBrandsAsync())
            .Select(b => new SelectListItem(b.Name, b.Id.ToString())).ToList();
    }

    private static ProductSaveDto ToDto(AdminCreateProductViewModel m) => new()
    {
        Name = m.Name,
        Description = m.Description,
        Price = m.Price,
        DiscountPrice = m.DiscountPrice,
        Stock = m.Stock,
        ImageUrl = m.ImageUrl,
        IsFeatured = m.IsFeatured,
        CategoryId = m.CategoryId,
        BrandId = m.BrandId
    };
}