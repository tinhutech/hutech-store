using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;

namespace NexTechStore.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly IProductService _products;
    public HomeController(AppDbContext db, IProductService products) { _db = db; _products = products; }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Banners = await _db.Banners.Where(b => b.IsActive).OrderBy(b => b.SortOrder).ToListAsync(),
            Categories = await _db.Categories.Where(c => c.IsActive && c.ParentId == null).OrderBy(c => c.SortOrder).ToListAsync(),
            Brands = await _db.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync(),
            Featured = await _products.FeaturedAsync(),
            Newest = await _products.NewestAsync(),
            BestSellers = await _products.BestSellersAsync(),
            Combos = await _db.Combos.Include(c => c.Items).ThenInclude(i => i.Product).Where(c => c.IsActive).ToListAsync(),
            Articles = await _db.Articles.Where(a => a.IsActive).OrderByDescending(a => a.CreatedAt).Take(4).ToListAsync()
        };
        return View(vm);
    }

    [Route("gioi-thieu")] public IActionResult About() => View();
    [Route("chinh-sach")] public IActionResult Policy() => View();
    public IActionResult Error() => View();
}

public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IProductService _products;
    private readonly ICartService _cart;
    public ProductsController(AppDbContext db, IProductService products, ICartService cart)
    { _db = db; _products = products; _cart = cart; }

    [Route("san-pham")]
    public async Task<IActionResult> Index(string? search, int? categoryId, int? brandId,
        decimal? minPrice, decimal? maxPrice, string? sort)
    {
        var query = _products.Query(search, categoryId, brandId, minPrice, maxPrice, sort);
        var vm = new ProductListViewModel
        {
            Products = await query.Take(8).ToListAsync(),
            Total = await query.CountAsync(),
            Categories = await _db.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync(),
            Brands = await _db.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync(),
            Search = search, CategoryId = categoryId, BrandId = brandId,
            MinPrice = minPrice, MaxPrice = maxPrice, Sort = sort
        };
        return View(vm);
    }

    [Route("san-pham/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var product = await _products.GetBySlugAsync(slug);
        if (product is null) return NotFound();
        ViewBag.Related = await _products.RelatedAsync(product);
        var inCart = CartStockCalculator.RequiredUnits(_cart.GetItems()).Keys.ToList();
        ViewBag.Recommendations = await _products.FrequentlyBoughtWithAsync(
            new[] { product.Id }, inCart, product.CategoryId);
        return View(product);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(ReviewViewModel model)
    {
        var product = await _db.Products.FindAsync(model.ProductId);
        if (product is null) return NotFound();
        if (!ModelState.IsValid) { TempData["Error"] = "Nhận xét chưa hợp lệ, vui lòng kiểm tra lại."; return Redirect($"/san-pham/{product.Slug}"); }
        _db.Reviews.Add(new Review
        {
            ProductId = model.ProductId, Rating = model.Rating, Comment = model.Comment,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            UserName = User.Identity?.Name ?? "Khách hàng"
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Cảm ơn bạn đã đánh giá sản phẩm.";
        return Redirect($"/san-pham/{product.Slug}");
    }
}

public class CartController : Controller
{
    private readonly AppDbContext _db;
    private readonly ICartService _cart;
    private readonly IOrderService _orders;
    private readonly IProductService _products;
    private readonly IVnPayService _vnPay;
    public CartController(AppDbContext db, ICartService cart, IOrderService orders,
        IProductService products, IVnPayService vnPay)
    { _db = db; _cart = cart; _orders = orders; _products = products; _vnPay = vnPay; }

    // Làm mới quà tặng kèm theo cấu hình hiện tại để giỏ và trang thanh toán
    // hiển thị đúng kể cả khi quản trị vừa gán hoặc bỏ quà.
    private async Task RefreshGiftsAsync(List<CartItem> items)
    {
        var looseIds = items.Where(i => !i.IsCombo).Select(i => i.ProductId).Distinct().ToList();
        if (looseIds.Count == 0) return;
        var products = await _db.Products.Include(p => p.GiftProduct)
            .Where(p => looseIds.Contains(p.Id)).ToListAsync();
        foreach (var item in items.Where(i => !i.IsCombo))
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            item.GiftProductId = product?.GiftProduct is { IsActive: true } ? product.GiftProductId : null;
            item.GiftName = item.GiftProductId is null ? null : product!.GiftProduct!.Name;
        }
    }

    [Route("gio-hang")]
    public async Task<IActionResult> Index()
    {
        var items = _cart.GetItems();
        await RefreshGiftsAsync(items);
        var seedIds = CartStockCalculator.RequiredUnits(items).Keys.ToList();
        var vm = new CartViewModel
        {
            Items = items,
            Recommendations = items.Count == 0
                ? new List<RecommendationItem>()
                : await _products.FrequentlyBoughtWithAsync(seedIds, seedIds)
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, bool buyNow = false)
    {
        var product = await _db.Products.Include(p => p.GiftProduct)
            .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        if (product is null) return NotFound(new { message = "Sản phẩm không tồn tại." });
        // Quà tặng kèm trừ tồn kho nên số lượng thêm được bị giới hạn bởi cả
        // tồn kho sản phẩm chính và tồn kho quà.
        var required = CartStockCalculator.RequiredUnits(_cart.GetItems());
        var available = product.Stock - required.GetValueOrDefault(product.Id);
        var giftLimited = false;
        if (product.GiftProduct is { IsActive: true } gift)
        {
            var giftAvailable = gift.Stock - required.GetValueOrDefault(gift.Id);
            if (giftAvailable < available) { available = giftAvailable; giftLimited = true; }
        }
        if (available <= 0)
            return BadRequest(new
            {
                message = giftLimited
                    ? $"Quà tặng kèm {product.GiftProduct!.Name} đã hết hàng nên chưa thêm được sản phẩm này vào giỏ."
                    : "Sản phẩm đã hết hàng hoặc giỏ hàng đã giữ hết tồn kho."
            });
        _cart.Add(product, Math.Min(Math.Max(1, quantity), available));
        if (buyNow) return RedirectToAction(nameof(Checkout));
        return Json(new { message = $"Đã thêm {product.Name} vào giỏ hàng.", cartCount = _cart.Count, subtotal = _cart.Subtotal });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCombo(int comboId, int quantity = 1, bool buyNow = false)
    {
        var combo = await _db.Combos.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == comboId && c.IsActive);
        if (combo is null || combo.Items.Count == 0)
            return NotFound(new { message = "Combo không tồn tại." });
        if (combo.Items.Any(i => i.Product is null || !i.Product.IsActive))
            return BadRequest(new { message = "Combo có sản phẩm không còn kinh doanh." });
        var alreadyRequired = CartStockCalculator.RequiredUnits(_cart.GetItems());
        var available = CartStockCalculator.MaxComboQuantity(combo, alreadyRequired);
        if (available <= 0)
            return BadRequest(new { message = "Combo đã hết hàng do một sản phẩm thành phần không đủ tồn kho." });
        _cart.AddCombo(combo, Math.Min(Math.Max(1, quantity), available));
        if (buyNow) return RedirectToAction(nameof(Checkout));
        return Json(new { message = $"Đã thêm {combo.Name} vào giỏ hàng.", cartCount = _cart.Count, subtotal = _cart.Subtotal });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity, string? lineKey = null)
    {
        var key = string.IsNullOrWhiteSpace(lineKey) ? $"p{productId}" : lineKey;
        _cart.UpdateLine(key, quantity);
        var item = _cart.GetItems().FirstOrDefault(i => i.LineKey == key);
        return Json(new { cartCount = _cart.Count, subtotal = _cart.Subtotal, lineTotal = item?.LineTotal ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int productId, string? lineKey = null)
    {
        _cart.RemoveLine(string.IsNullOrWhiteSpace(lineKey) ? $"p{productId}" : lineKey);
        return Json(new { cartCount = _cart.Count, subtotal = _cart.Subtotal });
    }

    [Route("thanh-toan")]
    public async Task<IActionResult> Checkout()
    {
        var items = _cart.GetItems();
        if (items.Count == 0) { TempData["Error"] = "Giỏ hàng đang trống."; return RedirectToAction(nameof(Index)); }
        await RefreshGiftsAsync(items);
        ViewBag.VnPayDemoMode = _vnPay.IsDemoMode;
        return View(new CheckoutViewModel { Items = items, Subtotal = _cart.Subtotal, Email = User.Identity?.Name ?? "" });
    }

    [HttpPost, Route("thanh-toan"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        model.Items = _cart.GetItems();
        model.Subtotal = _cart.Subtotal;
        await RefreshGiftsAsync(model.Items);
        ViewBag.VnPayDemoMode = _vnPay.IsDemoMode;
        if (!new[] { "COD", "VietQR", "VNPay" }.Contains(model.PaymentMethod))
            model.PaymentMethod = "COD";
        if (!ModelState.IsValid) return View(model);
        var (order, error) = await _orders.CreateOrderAsync(new CheckoutRequest
        {
            CustomerName = model.CustomerName, Email = model.Email, Phone = model.Phone,
            Address = model.Address, Note = model.Note, VoucherCode = model.VoucherCode,
            PaymentMethod = model.PaymentMethod
        }, model.Items, User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (order is null) { ModelState.AddModelError("", error ?? "Không tạo được đơn hàng."); return View(model); }
        _cart.Clear();
        // Thanh toán VNPay: chuyển khách sang cổng thanh toán với URL đã ký.
        // Chưa cấu hình thông tin đối tác sandbox thì sang trang mô phỏng nội bộ.
        if (order.PaymentMethod == "VNPay")
        {
            var returnUrl = $"{Request.Scheme}://{Request.Host}/thanh-toan/vnpay-return";
            var paymentUrl = await _vnPay.CreatePaymentUrlAsync(
                order, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", returnUrl);
            return Redirect(paymentUrl);
        }
        return RedirectToAction(nameof(Success), new { code = order.Code });
    }

    [Route("dat-hang-thanh-cong/{code}")]
    public async Task<IActionResult> Success(string code)
    {
        var order = await _db.Orders.Include(o => o.Details).ThenInclude(d => d.Components).FirstOrDefaultAsync(o => o.Code == code);
        return order is null ? NotFound() : View(order);
    }
}

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    [Route("don-hang-cua-toi")]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await _db.Orders.Include(o => o.Details).ThenInclude(d => d.Components)
            .Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return View(orders);
    }
}

public class CombosController : Controller
{
    private readonly AppDbContext _db;
    public CombosController(AppDbContext db) => _db = db;

    [Route("combo")]
    public async Task<IActionResult> Index() => View(await _db.Combos
        .Include(c => c.Items).ThenInclude(i => i.Product)
        .Where(c => c.IsActive).ToListAsync());

    [Route("combo/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var combo = await _db.Combos.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Slug == slug && c.IsActive);
        return combo is null ? NotFound() : View(combo);
    }
}

public class ArticlesController : Controller
{
    private readonly AppDbContext _db;
    public ArticlesController(AppDbContext db) => _db = db;

    [Route("bai-viet")]
    public async Task<IActionResult> Index() => View(await _db.Articles
        .Where(a => a.IsActive).OrderByDescending(a => a.CreatedAt).ToListAsync());

    [Route("bai-viet/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var article = await _db.Articles.FirstOrDefaultAsync(a => a.Slug == slug && a.IsActive);
        if (article is null) return NotFound();
        ViewBag.Related = await _db.Articles.Where(a => a.IsActive && a.Id != article.Id)
            .OrderByDescending(a => a.CreatedAt).Take(3).ToListAsync();
        return View(article);
    }
}

public class ContactController : Controller
{
    private readonly AppDbContext _db;
    public ContactController(AppDbContext db) => _db = db;

    [Route("lien-he")] public IActionResult Index() => View(new ContactViewModel());

    [HttpPost, Route("lien-he"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.ContactMessages.Add(new ContactMessage
        { Name = model.Name, Email = model.Email, Phone = model.Phone, Message = model.Message });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã gửi liên hệ. NexTech Store sẽ phản hồi sớm nhất có thể.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return BadRequest(new { message = "Email chưa đúng định dạng." });
        email = email.Trim().ToLowerInvariant();
        if (!await _db.NewsletterSubscribers.AnyAsync(n => n.Email == email))
        {
            _db.NewsletterSubscribers.Add(new NewsletterSubscriber { Email = email });
            await _db.SaveChangesAsync();
        }
        return Json(new { message = "Đã đăng ký nhận thông tin khuyến mãi." });
    }
}

public class SitemapController : Controller
{
    private readonly AppDbContext _db;
    public SitemapController(AppDbContext db) => _db = db;

    [Route("sitemap.xml")]
    public async Task<IActionResult> Index()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var urls = new List<string> { "/", "/san-pham", "/bai-viet", "/lien-he", "/gioi-thieu", "/chinh-sach" };
        urls.AddRange(await _db.Products.Where(p => p.IsActive).Select(p => "/san-pham/" + p.Slug).ToListAsync());
        urls.AddRange(await _db.Articles.Where(a => a.IsActive).Select(a => "/bai-viet/" + a.Slug).ToListAsync());
        urls.Add("/combo");
        urls.AddRange(await _db.Combos.Where(c => c.IsActive).Select(c => "/combo/" + c.Slug).ToListAsync());
        var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n");
        foreach (var url in urls) sb.AppendLine($"  <url><loc>{baseUrl}{url}</loc></url>");
        sb.AppendLine("</urlset>");
        return Content(sb.ToString(), "application/xml");
    }
}
