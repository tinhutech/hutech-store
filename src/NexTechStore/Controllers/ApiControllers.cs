using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Services;

namespace NexTechStore.Controllers;

// RESTful API phục vụ Ajax phía giao diện (bài RESTful API trong chương trình).
[ApiController, Route("api/products")]
public class ProductsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IProductService _products;
    public ProductsApiController(AppDbContext db, IProductService products) { _db = db; _products = products; }

    [HttpGet("suggest")]
    public async Task<IActionResult> Suggest(string q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2) return Ok(Array.Empty<object>());
        var term = q.Trim().ToLower();
        var items = await _db.Products.Where(p => p.IsActive && p.Name.ToLower().Contains(term))
            .OrderBy(p => p.Name).Take(8)
            .Select(p => new { p.Id, p.Name, p.Slug, price = p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price, p.ImageUrl })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet]
    public async Task<IActionResult> List(string? search, int? categoryId, int? brandId,
        decimal? minPrice, decimal? maxPrice, string? sort, int page = 1, int pageSize = 8)
    {
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 24);
        var query = _products.Query(search, categoryId, brandId, minPrice, maxPrice, sort);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new
            {
                p.Id, p.Name, p.Slug, p.ImageUrl, p.Price, p.SalePrice,
                effectivePrice = p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price, p.Stock,
                brand = p.Brand!.Name, category = p.Category!.Name
            }).ToListAsync();
        return Ok(new { items, page, pageSize, total, hasMore = page * pageSize < total });
    }
}

[ApiController, Route("api/cart")]
public class CartApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICartService _cart;
    public CartApiController(AppDbContext db, ICartService cart) { _db = db; _cart = cart; }

    [HttpGet("count")]
    public IActionResult Count() => Ok(new { count = _cart.Count, subtotal = _cart.Subtotal });

    public record VoucherRequest(string Code);

    [HttpPost("voucher")]
    public async Task<IActionResult> CheckVoucher([FromBody] VoucherRequest request)
    {
        var code = (request.Code ?? "").Trim().ToUpperInvariant();
        var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == code);
        var subtotal = _cart.Subtotal;
        var discount = PricingCalculator.Discount(voucher, subtotal, DateTime.UtcNow);
        if (voucher is null || discount <= 0)
            return Ok(new { valid = false, message = "Mã giảm giá không hợp lệ hoặc chưa đủ điều kiện áp dụng.", discount = 0, total = PricingCalculator.Total(subtotal, 0) });
        return Ok(new
        {
            valid = true, message = $"Áp dụng mã {voucher.Code} thành công.",
            discount, shippingFee = PricingCalculator.ShippingFee(subtotal - discount),
            total = PricingCalculator.Total(subtotal, discount)
        });
    }
}
