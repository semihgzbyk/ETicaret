using System.Linq.Expressions;
using ETicaret.DataAccess.Repositories;
using ETicaret.Entity.Entities;
using ETicaret.WebAPI.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ETicaret.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Brand> _brands;

    public ProductsController(
        IRepository<Product> products,
        IRepository<Category> categories,
        IRepository<Brand> brands)
    {
        _products = products;
        _categories = categories;
        _brands = brands;
    }

    // Entity -> DTO dönüşümü tek yerde
    private static readonly Expression<Func<Product, ProductResponse>> ToResponse = p =>
        new ProductResponse(
            p.Id, p.Name, p.Description, p.Price, p.DiscountPrice, p.Stock, p.ImageUrl,
            p.CategoryId, p.Category.Name, p.BrandId, p.Brand.Name);

    private Task<ProductResponse?> GetResponseAsync(int id) =>
        _products.Query().Where(p => p.Id == id).Select(ToResponse).FirstOrDefaultAsync();

    // GET api/products?categoryId=1&search=tel
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery] string? search)
    {
        IQueryable<Product> query = _products.Query();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        var products = await query.OrderBy(p => p.Name).Select(ToResponse).ToListAsync();
        return Ok(products);
    }

    // GET api/products/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        var product = await GetResponseAsync(id);
        if (product is null) return NotFound(new { message = "Ürün bulunamadı." });
        return Ok(product);
    }

    // POST api/products
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request)
    {
        var error = await ValidateAsync(request.Name, request.Price, request.DiscountPrice,
            request.Stock, request.CategoryId, request.BrandId);
        if (error is not null) return BadRequest(new { message = error });

        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            DiscountPrice = request.DiscountPrice,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId,
            BrandId = request.BrandId
        };

        await _products.AddAsync(product);
        await _products.SaveChangesAsync();

        var response = await GetResponseAsync(product.Id);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
    }

    // PUT api/products/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return NotFound(new { message = "Ürün bulunamadı." });

        var error = await ValidateAsync(request.Name, request.Price, request.DiscountPrice,
            request.Stock, request.CategoryId, request.BrandId);
        if (error is not null) return BadRequest(new { message = error });

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.DiscountPrice = request.DiscountPrice;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;

        _products.Update(product);
        await _products.SaveChangesAsync();

        return Ok(await GetResponseAsync(id));
    }

    // DELETE api/products/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product is null) return NotFound(new { message = "Ürün bulunamadı." });

        try
        {
            _products.Delete(product);
            await _products.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Ürün sepet veya siparişlerde kullanıldığı için silinemez." });
        }

        return NoContent();
    }

    // PUT api/products/decrease/5
    [HttpPut("decrease/{id:int}")]
    public async Task<ActionResult<ProductResponse>> Decrease(int id, [FromBody] DecreaseStockRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest(new { message = "Adet pozitif bir değer olmalı." });

        var product = await _products.GetByIdAsync(id);
        if (product is null) return NotFound(new { message = "Ürün bulunamadı." });

        if (product.Stock < request.Quantity)
        {
            return Conflict(new
            {
                message = "Yetersiz stok.",
                productId = product.Id,
                available = product.Stock,
                requested = request.Quantity
            });
        }

        product.Stock -= request.Quantity;
        _products.Update(product);
        await _products.SaveChangesAsync();

        return Ok(await GetResponseAsync(id));
    }

    // Create ve Update'in ortak doğrulaması; hata varsa mesajı, yoksa null döner
    private async Task<string?> ValidateAsync(
        string name, decimal price, decimal? discountPrice, int stock, int categoryId, int brandId)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Ürün adı zorunlu.";
        if (price <= 0) return "Fiyat sıfırdan büyük olmalı.";
        if (discountPrice.HasValue && (discountPrice.Value <= 0 || discountPrice.Value >= price))
            return "İndirimli fiyat sıfırdan büyük ve normal fiyattan küçük olmalı.";
        if (stock < 0) return "Stok miktarı negatif olamaz.";
        if (await _categories.GetByIdAsync(categoryId) is null) return "Kategori bulunamadı.";
        if (await _brands.GetByIdAsync(brandId) is null) return "Marka bulunamadı.";
        return null;
    }
}