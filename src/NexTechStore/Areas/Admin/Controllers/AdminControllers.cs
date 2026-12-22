using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;

namespace NexTechStore.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public abstract class AdminBaseController : Controller
{
    protected readonly AppDbContext Db;
    protected AdminBaseController(AppDbContext db) => Db = db;
}

[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public class DashboardController : AdminBaseController
{
    public DashboardController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var vm = new AdminDashboardViewModel
        {
            TotalCustomers = await Db.Users.CountAsync(),
            OrdersToday = await Db.Orders.CountAsync(o => o.CreatedAt >= today),
            PendingOrders = await Db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            ProcessingOrders = await Db.Orders.CountAsync(o => o.Status == OrderStatus.Processing || o.Status == OrderStatus.Shipping),
            CompletedOrders = await Db.Orders.CountAsync(o => o.Status == OrderStatus.Completed),
            CancelledOrders = await Db.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled),
            RevenueThisMonth = await Db.Orders.Where(o => o.Status == OrderStatus.Completed && o.CreatedAt >= monthStart).SumAsync(o => o.Total),
            TotalProducts = await Db.Products.CountAsync(p => p.IsActive),
            LowStockProducts = await Db.Products.CountAsync(p => p.IsActive && p.Stock <= 10),
            VisitsToday = await Db.VisitLogs.CountAsync(v => v.VisitedAt >= today),
            RecentOrders = await Db.Orders.OrderByDescending(o => o.CreatedAt).Take(8).ToListAsync()
        };
        for (var i = 6; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            vm.RevenueLabels.Add(day.ToString("dd/MM"));
            vm.RevenueValues.Add(await Db.Orders
                .Where(o => o.Status == OrderStatus.Completed && o.CreatedAt >= day && o.CreatedAt < day.AddDays(1))
                .SumAsync(o => o.Total));
        }
        return View(vm);
    }
}

// CRUD dùng chung cho các nhóm dữ liệu quản trị. Mỗi nhóm vẫn có View riêng.
[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public abstract class CrudController<T> : AdminBaseController where T : class
{
    protected CrudController(AppDbContext db) : base(db) { }
    protected abstract DbSet<T> Set { get; }
    protected virtual IQueryable<T> Query() => Set;
    protected virtual Task PrepareAsync() => Task.CompletedTask;
    protected abstract int GetId(T entity);

    public virtual async Task<IActionResult> Index(string? search)
    {
        var items = await Query().ToListAsync();
        ViewBag.Search = search;
        return View(items);
    }

    public virtual async Task<IActionResult> Create() { await PrepareAsync(); return View(Activator.CreateInstance<T>()); }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(T entity)
    {
        if (!ModelState.IsValid) { await PrepareAsync(); return View(entity); }
        Set.Add(entity);
        await Db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm dữ liệu mới.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    public virtual async Task<IActionResult> Edit(int id)
    {
        var entity = await Set.FindAsync(id);
        if (entity is null) return NotFound();
        await PrepareAsync();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Edit(int id, T entity)
    {
        if (GetId(entity) != id) return BadRequest();
        if (!ModelState.IsValid) { await PrepareAsync(); return View(entity); }
        Db.Update(entity);
        await Db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật dữ liệu.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var entity = await Set.FindAsync(id);
        if (entity is null) return NotFound();
        Set.Remove(entity);
        await Db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa dữ liệu.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
}

// CRUD có tải ảnh: form nhận file ảnh JPG/PNG/WebP tối đa 3 MB,
// vẫn giữ lựa chọn nhập đường dẫn ảnh bằng tay.
[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public abstract class ImageCrudController<T> : CrudController<T> where T : class
{
    private readonly IImageUploadService _images;
    protected ImageCrudController(AppDbContext db, IImageUploadService images) : base(db) => _images = images;
    protected abstract string ImageGroup { get; }
    protected abstract string GetImageUrl(T entity);
    protected abstract void SetImageUrl(T entity, string imageUrl);

    // Tắt hai Action POST của lớp CRUD chung để tránh trùng đường dẫn,
    // chỉ dùng bản có nhận file ảnh bên dưới.
    [NonAction] public override Task<IActionResult> Create(T entity) => base.Create(entity);
    [NonAction] public override Task<IActionResult> Edit(int id, T entity) => base.Edit(id, entity);

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(T entity, IFormFile? imageFile)
    {
        string? uploadedPath = null;
        if (imageFile is { Length: > 0 })
        {
            var (path, error) = await _images.SaveAsync(imageFile, ImageGroup);
            if (error is not null) ModelState.AddModelError("imageFile", error);
            else { uploadedPath = path; SetImageUrl(entity, path!); }
        }
        if (!ModelState.IsValid) { _images.DeleteIfUploaded(uploadedPath); await PrepareAsync(); return View(entity); }
        Set.Add(entity);
        try { await Db.SaveChangesAsync(); }
        catch { _images.DeleteIfUploaded(uploadedPath); throw; }
        TempData["Success"] = "Đã thêm dữ liệu mới.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Edit(int id, T entity, IFormFile? imageFile)
    {
        if (GetId(entity) != id) return BadRequest();
        var existing = await Set.FindAsync(id);
        if (existing is null) return NotFound();
        var oldImageUrl = GetImageUrl(existing);
        Db.Entry(existing).State = EntityState.Detached;
        string? uploadedPath = null;
        if (imageFile is { Length: > 0 })
        {
            var (path, error) = await _images.SaveAsync(imageFile, ImageGroup);
            if (error is not null) ModelState.AddModelError("imageFile", error);
            else { uploadedPath = path; SetImageUrl(entity, path!); }
        }
        if (!ModelState.IsValid) { _images.DeleteIfUploaded(uploadedPath); await PrepareAsync(); return View(entity); }
        Db.Update(entity);
        try { await Db.SaveChangesAsync(); }
        catch { _images.DeleteIfUploaded(uploadedPath); throw; }
        // Ảnh tải lên cũ không còn dùng thì xóa để tránh file rác;
        // ảnh minh họa dùng chung trong /images không bao giờ bị xóa.
        if (uploadedPath is not null && oldImageUrl != uploadedPath)
            _images.DeleteIfUploaded(oldImageUrl);
        TempData["Success"] = "Đã cập nhật dữ liệu.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
}

public class CategoriesController : CrudController<Category>
{
    public CategoriesController(AppDbContext db) : base(db) { }
    protected override DbSet<Category> Set => Db.Categories;
    protected override IQueryable<Category> Query() => Db.Categories.Include(c => c.Parent).OrderBy(c => c.SortOrder);
    protected override int GetId(Category e) => e.Id;
    protected override async Task PrepareAsync()
        => ViewBag.Parents = new SelectList(await Db.Categories.Where(c => c.ParentId == null).ToListAsync(), "Id", "Name");
}

public class BrandsController : CrudController<Brand>
{
    public BrandsController(AppDbContext db) : base(db) { }
    protected override DbSet<Brand> Set => Db.Brands;
    protected override int GetId(Brand e) => e.Id;
}

public class ProductsController : ImageCrudController<Product>
{
    public ProductsController(AppDbContext db, IImageUploadService images) : base(db, images) { }
    protected override string ImageGroup => "products";
    protected override string GetImageUrl(Product e) => e.ImageUrl;
    protected override void SetImageUrl(Product e, string imageUrl) => e.ImageUrl = imageUrl;
    protected override DbSet<Product> Set => Db.Products;
    protected override IQueryable<Product> Query() => Db.Products.Include(p => p.Brand).Include(p => p.Category).Include(p => p.GiftProduct).OrderByDescending(p => p.CreatedAt);
    protected override int GetId(Product e) => e.Id;
    protected override async Task PrepareAsync()
    {
        ViewBag.Categories = new SelectList(await Db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        ViewBag.Brands = new SelectList(await Db.Brands.OrderBy(b => b.Name).ToListAsync(), "Id", "Name");
        // Danh sách chọn quà tặng kèm: gán hoặc bỏ quà ngay trong form sản phẩm.
        ViewBag.GiftProducts = await Db.Products.Where(p => p.IsActive)
            .OrderBy(p => p.Name).ToListAsync();
    }

    // Kiểm tra quà tặng kèm trước khi lưu: không tự tặng chính nó, quà phải đang kinh doanh.
    private async Task<bool> ValidateGiftAsync(Product entity)
    {
        if (entity.GiftProductId is null) return true;
        if (entity.Id > 0 && entity.GiftProductId == entity.Id)
        {
            ModelState.AddModelError(nameof(Product.GiftProductId),
                "Sản phẩm không thể là quà tặng kèm của chính nó.");
            return false;
        }
        var gift = await Db.Products.FirstOrDefaultAsync(p => p.Id == entity.GiftProductId);
        if (gift is null || !gift.IsActive)
        {
            ModelState.AddModelError(nameof(Product.GiftProductId),
                "Quà tặng kèm không tồn tại hoặc đã ngừng kinh doanh.");
            return false;
        }
        return true;
    }

    public override async Task<IActionResult> Create(Product entity, IFormFile? imageFile)
    {
        if (!await ValidateGiftAsync(entity)) { await PrepareAsync(); return View(entity); }
        return await base.Create(entity, imageFile);
    }

    public override async Task<IActionResult> Edit(int id, Product entity, IFormFile? imageFile)
    {
        if (!await ValidateGiftAsync(entity)) { await PrepareAsync(); return View(entity); }
        return await base.Edit(id, entity, imageFile);
    }

    // Xóa sản phẩm chỉ dành cho quản trị viên. Sản phẩm đã nằm trong đơn, combo
    // hoặc đang là quà của sản phẩm khác thì chặn xóa để không hỏng lịch sử,
    // hướng dẫn tắt trạng thái kinh doanh thay thế.
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public override async Task<IActionResult> Delete(int id)
    {
        var product = await Db.Products.FindAsync(id);
        if (product is null) return NotFound();
        var inOrders = await Db.OrderDetails.AnyAsync(d => d.ProductId == id)
            || await Db.OrderDetailComponents.AnyAsync(c => c.ProductId == id);
        var inCombos = await Db.ComboItems.AnyAsync(i => i.ProductId == id);
        var isGift = await Db.Products.AnyAsync(p => p.GiftProductId == id);
        if (inOrders || inCombos || isGift)
        {
            TempData["Error"] = "Không xóa được sản phẩm vì đã có trong đơn hàng, combo hoặc đang là quà tặng kèm. "
                + "Hãy sửa sản phẩm và bỏ chọn mục Đang kinh doanh để ẩn khỏi mặt tiền.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        Db.Products.Remove(product);
        await Db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
    public override async Task<IActionResult> Index(string? search)
    {
        var q = Query();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.Name.Contains(search) || p.Sku.Contains(search));
        ViewBag.Search = search;
        return View(await q.ToListAsync());
    }
}

public class BannersController : ImageCrudController<Banner>
{
    public BannersController(AppDbContext db, IImageUploadService images) : base(db, images) { }
    protected override string ImageGroup => "banners";
    protected override string GetImageUrl(Banner e) => e.ImageUrl;
    protected override void SetImageUrl(Banner e, string imageUrl) => e.ImageUrl = imageUrl;
    protected override DbSet<Banner> Set => Db.Banners;
    protected override int GetId(Banner e) => e.Id;
}

public class ArticlesController : ImageCrudController<Article>
{
    public ArticlesController(AppDbContext db, IImageUploadService images) : base(db, images) { }
    protected override string ImageGroup => "articles";
    protected override string GetImageUrl(Article e) => e.ImageUrl;
    protected override void SetImageUrl(Article e, string imageUrl) => e.ImageUrl = imageUrl;
    protected override DbSet<Article> Set => Db.Articles;
    protected override int GetId(Article e) => e.Id;
}

public class VouchersController : CrudController<Voucher>
{
    public VouchersController(AppDbContext db) : base(db) { }
    protected override DbSet<Voucher> Set => Db.Vouchers;
    protected override int GetId(Voucher e) => e.Id;
}

[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public class OrdersController : AdminBaseController
{
    public OrdersController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index(OrderStatus? status, string? search)
    {
        var q = Db.Orders.Include(o => o.Details).AsQueryable();
        if (status is not null) q = q.Where(o => o.Status == status);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(o => o.Code.Contains(search) || o.CustomerName.Contains(search) || o.Phone.Contains(search));
        ViewBag.Status = status; ViewBag.Search = search;
        return View(await q.OrderByDescending(o => o.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await Db.Orders.Include(o => o.Details).ThenInclude(d => d.Product)
            .Include(o => o.Details).ThenInclude(d => d.Components)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await Db.Orders.Include(o => o.Details).ThenInclude(d => d.Components)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();
        // Hoàn hoặc trừ tồn kho theo thành phần đã chụp trong đơn:
        // dòng combo hoàn từng sản phẩm thành phần, dòng lẻ hoàn sản phẩm đó.
        var units = new Dictionary<int, int>();
        foreach (var detail in order.Details)
        {
            if (detail.Components.Count > 0)
                foreach (var component in detail.Components)
                    units[component.ProductId] = units.GetValueOrDefault(component.ProductId) + component.Quantity;
            else if (detail.ProductId is not null)
                units[detail.ProductId.Value] = units.GetValueOrDefault(detail.ProductId.Value) + detail.Quantity;
        }
        if (order.Status != OrderStatus.Cancelled && status == OrderStatus.Cancelled)
            foreach (var (productId, quantity) in units)
            {
                var product = await Db.Products.FindAsync(productId);
                if (product is not null) product.Stock += quantity;
            }
        if (order.Status == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
            foreach (var (productId, quantity) in units)
            {
                var product = await Db.Products.FindAsync(productId);
                if (product is not null) product.Stock = Math.Max(0, product.Stock - quantity);
            }
        order.Status = status;
        await Db.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật đơn {order.Code}.";
        return RedirectToAction(nameof(Details), new { area = "Admin", id });
    }
}

// Quản lý combo trong quản trị: danh sách, tìm kiếm, thêm, sửa, ẩn/hiện và xóa.
// Nhân viên thêm/sửa được như các nhóm dữ liệu khác, chỉ quản trị viên mới xóa.
// Combo đã có trong đơn hàng cũ thì chặn xóa để giữ lịch sử đơn, thay vào đó ẩn combo.
[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public class CombosController : AdminBaseController
{
    private readonly IImageUploadService _images;
    public CombosController(AppDbContext db, IImageUploadService images) : base(db) => _images = images;

    public async Task<IActionResult> Index(string? search)
    {
        var q = Db.Combos.Include(c => c.Items).ThenInclude(i => i.Product).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.Name.Contains(search) || c.Slug.Contains(search));
        ViewBag.Search = search;
        ViewBag.OrderCounts = await Db.OrderDetails.Where(d => d.ComboId != null)
            .GroupBy(d => d.ComboId!.Value)
            .Select(g => new { ComboId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ComboId, x => x.Count);
        return View(await q.OrderByDescending(c => c.IsActive).ThenBy(c => c.Name).ToListAsync());
    }

    private async Task<ComboFormViewModel> BuildFormAsync(Combo? combo)
    {
        var products = await Db.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();
        var chosen = combo?.Items.ToDictionary(i => i.ProductId, i => i.Quantity)
            ?? new Dictionary<int, int>();
        return new ComboFormViewModel
        {
            Id = combo?.Id ?? 0,
            Name = combo?.Name ?? "",
            Slug = combo?.Slug,
            Description = combo?.Description ?? "",
            Price = combo?.Price ?? 0,
            ImageUrl = combo?.ImageUrl ?? "",
            IsActive = combo?.IsActive ?? true,
            Items = products.Select(p => new ComboItemForm
            {
                ProductId = p.Id, ProductName = p.Name, Sku = p.Sku,
                EffectivePrice = p.EffectivePrice, Stock = p.Stock,
                Selected = chosen.ContainsKey(p.Id),
                Quantity = chosen.GetValueOrDefault(p.Id, 1)
            }).ToList()
        };
    }

    // Giữ lại lựa chọn người dùng đã nhập khi form có lỗi, đồng thời nạp tên và giá sản phẩm.
    private async Task RefreshItemInfoAsync(ComboFormViewModel model)
    {
        var products = await Db.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();
        var submitted = model.Items.ToDictionary(i => i.ProductId);
        model.Items = products.Select(p =>
        {
            var item = submitted.GetValueOrDefault(p.Id) ?? new ComboItemForm { ProductId = p.Id };
            item.ProductName = p.Name; item.Sku = p.Sku;
            item.EffectivePrice = p.EffectivePrice; item.Stock = p.Stock;
            if (item.Quantity < 1) item.Quantity = 1;
            return item;
        }).ToList();
    }

    private async Task<bool> ValidateFormAsync(ComboFormViewModel model)
    {
        var selected = model.Items.Where(i => i.Selected).ToList();
        if (selected.Count < 2)
            ModelState.AddModelError("", "Combo cần ít nhất 2 sản phẩm thành phần.");
        if (selected.Any(i => i.Quantity < 1 || i.Quantity > 100))
            ModelState.AddModelError("", "Số lượng mỗi thành phần phải từ 1 đến 100.");
        var slug = string.IsNullOrWhiteSpace(model.Slug)
            ? SlugHelper.ToSlug(model.Name) : SlugHelper.ToSlug(model.Slug);
        if (string.IsNullOrWhiteSpace(slug))
            ModelState.AddModelError(nameof(model.Slug), "Đường dẫn rút gọn không hợp lệ.");
        else if (await Db.Combos.AnyAsync(c => c.Slug == slug && c.Id != model.Id))
            ModelState.AddModelError(nameof(model.Slug), "Đường dẫn rút gọn đã được combo khác sử dụng.");
        model.Slug = slug;
        return ModelState.IsValid;
    }

    public async Task<IActionResult> Create() => View(await BuildFormAsync(null));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ComboFormViewModel model, IFormFile? imageFile)
    {
        string? uploadedPath = null;
        if (imageFile is { Length: > 0 })
        {
            var (path, error) = await _images.SaveAsync(imageFile, "combos");
            if (error is not null) ModelState.AddModelError("imageFile", error);
            else { uploadedPath = path; model.ImageUrl = path!; }
        }
        if (!await ValidateFormAsync(model))
        {
            _images.DeleteIfUploaded(uploadedPath);
            await RefreshItemInfoAsync(model);
            return View(model);
        }
        var combo = new Combo
        {
            Name = model.Name.Trim(), Slug = model.Slug!, Description = model.Description ?? "",
            Price = model.Price, ImageUrl = model.ImageUrl ?? "", IsActive = model.IsActive,
            Items = model.Items.Where(i => i.Selected)
                .Select(i => new ComboItem { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
        };
        Db.Combos.Add(combo);
        await Db.SaveChangesAsync();
        TempData["Success"] = $"Đã tạo combo {combo.Name}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var combo = await Db.Combos.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == id);
        return combo is null ? NotFound() : View(await BuildFormAsync(combo));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ComboFormViewModel model, IFormFile? imageFile)
    {
        if (model.Id != id) return BadRequest();
        var combo = await Db.Combos.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == id);
        if (combo is null) return NotFound();
        var oldImageUrl = combo.ImageUrl;
        string? uploadedPath = null;
        if (imageFile is { Length: > 0 })
        {
            var (path, error) = await _images.SaveAsync(imageFile, "combos");
            if (error is not null) ModelState.AddModelError("imageFile", error);
            else { uploadedPath = path; model.ImageUrl = path!; }
        }
        if (!await ValidateFormAsync(model))
        {
            _images.DeleteIfUploaded(uploadedPath);
            await RefreshItemInfoAsync(model);
            return View(model);
        }
        combo.Name = model.Name.Trim();
        combo.Slug = model.Slug!;
        combo.Description = model.Description ?? "";
        combo.Price = model.Price;
        combo.ImageUrl = model.ImageUrl ?? "";
        combo.IsActive = model.IsActive;
        // Thay toàn bộ thành phần theo lựa chọn mới. Đơn cũ đã chụp thành phần
        // tại thời điểm đặt nên không bị ảnh hưởng khi sửa combo.
        Db.ComboItems.RemoveRange(combo.Items);
        combo.Items = model.Items.Where(i => i.Selected)
            .Select(i => new ComboItem { ComboId = combo.Id, ProductId = i.ProductId, Quantity = i.Quantity })
            .ToList();
        await Db.SaveChangesAsync();
        if (uploadedPath is not null && oldImageUrl != uploadedPath)
            _images.DeleteIfUploaded(oldImageUrl);
        TempData["Success"] = $"Đã cập nhật combo {combo.Name}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    // Ẩn hoặc hiện combo ở mặt tiền mà không xóa dữ liệu.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var combo = await Db.Combos.FindAsync(id);
        if (combo is null) return NotFound();
        combo.IsActive = !combo.IsActive;
        await Db.SaveChangesAsync();
        TempData["Success"] = combo.IsActive
            ? $"Đã hiển thị combo {combo.Name} ở mặt tiền."
            : $"Đã ẩn combo {combo.Name} khỏi mặt tiền.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    // Chỉ quản trị viên xóa combo. Combo đã xuất hiện trong đơn hàng thì chặn xóa
    // để giữ lịch sử đơn, quản trị viên ẩn combo thay thế.
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var combo = await Db.Combos.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == id);
        if (combo is null) return NotFound();
        if (await Db.OrderDetails.AnyAsync(d => d.ComboId == id))
        {
            TempData["Error"] = $"Không xóa được combo {combo.Name} vì đã có trong đơn hàng cũ. "
                + "Hãy bấm Ẩn để ngừng bán combo, lịch sử đơn vẫn được giữ nguyên.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        Db.ComboItems.RemoveRange(combo.Items);
        Db.Combos.Remove(combo);
        await Db.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa combo {combo.Name}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
}

// Quản lý người dùng: chỉ quản trị viên. Tạo tài khoản, sửa họ tên/email/vai trò,
// khóa và mở khóa đăng nhập, đặt lại mật khẩu tạm. Chặn tự khóa, tự đổi vai trò
// của chính mình và khóa/hạ quyền quản trị viên cuối cùng còn hoạt động.
[Area("Admin"), Authorize(Roles = "Admin")]
public class UsersController : AdminBaseController
{
    private static readonly string[] AllRoles = { "Admin", "Staff", "Customer" };
    private readonly UserManager<ApplicationUser> _users;
    public UsersController(AppDbContext db, UserManager<ApplicationUser> users) : base(db) => _users = users;

    private static bool IsLocked(ApplicationUser user)
        => user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow;

    // Số quản trị viên còn đăng nhập được, không tính tài khoản excludeUserId.
    private async Task<int> ActiveAdminCountAsync(string? excludeUserId = null)
    {
        var admins = await _users.GetUsersInRoleAsync("Admin");
        return admins.Count(u => u.Id != excludeUserId && !IsLocked(u));
    }

    public async Task<IActionResult> Index(string? search)
    {
        var q = Db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(u => u.Email!.Contains(search) || u.FullName.Contains(search));
        var users = await q.OrderBy(u => u.Email).ToListAsync();
        var roles = new Dictionary<string, string>();
        foreach (var user in users) roles[user.Id] = string.Join(", ", await _users.GetRolesAsync(user));
        ViewBag.Roles = roles; ViewBag.Search = search;
        ViewBag.CurrentUserId = _users.GetUserId(User);
        return View(users);
    }

    public IActionResult Create() => View(new AdminUserFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminUserFormViewModel model)
    {
        if (!AllRoles.Contains(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ.");
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 6)
            ModelState.AddModelError(nameof(model.Password), "Mật khẩu ban đầu tối thiểu 6 ký tự.");
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(), Email = model.Email.Trim(),
            FullName = model.FullName.Trim(), PhoneNumber = model.PhoneNumber,
            EmailConfirmed = true, LockoutEnabled = true
        };
        var result = await _users.CreateAsync(user, model.Password!);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }
        await _users.AddToRoleAsync(user, model.Role);
        TempData["Success"] = $"Đã tạo tài khoản {user.Email} với vai trò {model.Role}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        var roles = await _users.GetRolesAsync(user);
        return View(new AdminUserFormViewModel
        {
            Id = user.Id, FullName = user.FullName, Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber, Role = roles.FirstOrDefault() ?? "Customer"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, AdminUserFormViewModel model)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        model.Id = id;
        if (!AllRoles.Contains(model.Role))
            ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ.");
        var currentRoles = await _users.GetRolesAsync(user);
        var roleChanged = !currentRoles.Contains(model.Role) || currentRoles.Count != 1;
        if (roleChanged && id == _users.GetUserId(User))
            ModelState.AddModelError(nameof(model.Role),
                "Không thể tự đổi vai trò của chính mình. Hãy nhờ quản trị viên khác thực hiện.");
        if (roleChanged && currentRoles.Contains("Admin") && model.Role != "Admin"
            && await ActiveAdminCountAsync(id) < 1)
            ModelState.AddModelError(nameof(model.Role),
                "Không thể hạ quyền quản trị viên cuối cùng còn hoạt động.");
        if (!ModelState.IsValid) return View(model);

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber;
        var newEmail = model.Email.Trim();
        if (!string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _users.SetEmailAsync(user, newEmail);
            if (!emailResult.Succeeded)
            {
                foreach (var error in emailResult.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }
            await _users.SetUserNameAsync(user, newEmail);
            user.EmailConfirmed = true;
        }
        var updateResult = await _users.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }
        if (roleChanged)
        {
            await _users.RemoveFromRolesAsync(user, currentRoles);
            await _users.AddToRoleAsync(user, model.Role);
            // Đổi vai trò thì làm mới dấu bảo mật để phiên đăng nhập cũ mất quyền cũ.
            await _users.UpdateSecurityStampAsync(user);
        }
        TempData["Success"] = $"Đã cập nhật tài khoản {user.Email}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    // Khóa đăng nhập vô thời hạn cho tới khi quản trị viên mở khóa.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (id == _users.GetUserId(User))
        {
            TempData["Error"] = "Không thể tự khóa tài khoản của chính mình.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        if (await _users.IsInRoleAsync(user, "Admin") && await ActiveAdminCountAsync(id) < 1)
        {
            TempData["Error"] = "Không thể khóa quản trị viên cuối cùng còn hoạt động.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        await _users.SetLockoutEnabledAsync(user, true);
        await _users.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await _users.UpdateSecurityStampAsync(user);
        TempData["Success"] = $"Đã khóa tài khoản {user.Email}. Tài khoản này không đăng nhập được nữa.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        await _users.SetLockoutEndDateAsync(user, null);
        await _users.ResetAccessFailedCountAsync(user);
        TempData["Success"] = $"Đã mở khóa tài khoản {user.Email}.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    // Đặt lại mật khẩu tạm: quản trị viên nhập mật khẩu mới, hoặc để trống để
    // hệ thống sinh mật khẩu ngẫu nhiên mạnh và hiển thị đúng một lần.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string id, string? newPassword)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        var generated = string.IsNullOrWhiteSpace(newPassword);
        var password = generated ? GenerateTemporaryPassword() : newPassword!.Trim();
        if (password.Length < 6)
        {
            TempData["Error"] = "Mật khẩu tạm tối thiểu 6 ký tự.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        var token = await _users.GeneratePasswordResetTokenAsync(user);
        var result = await _users.ResetPasswordAsync(user, token, password);
        if (!result.Succeeded)
        {
            TempData["Error"] = "Không đặt lại được mật khẩu: "
                + string.Join("; ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }
        await _users.UpdateSecurityStampAsync(user);
        TempData["Success"] = generated
            ? $"Đã đặt lại mật khẩu tạm cho {user.Email}: {password} — hãy bàn giao riêng cho người dùng và yêu cầu đổi ngay sau khi đăng nhập. Mật khẩu này chỉ hiển thị một lần."
            : $"Đã đặt lại mật khẩu cho {user.Email}. Hãy yêu cầu người dùng đổi mật khẩu sau khi đăng nhập.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    private static string GenerateTemporaryPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string symbols = "!@#$%*?";
        var all = upper + lower + digits + symbols;
        var chars = new List<char>
        {
            upper[System.Security.Cryptography.RandomNumberGenerator.GetInt32(upper.Length)],
            lower[System.Security.Cryptography.RandomNumberGenerator.GetInt32(lower.Length)],
            digits[System.Security.Cryptography.RandomNumberGenerator.GetInt32(digits.Length)],
            symbols[System.Security.Cryptography.RandomNumberGenerator.GetInt32(symbols.Length)]
        };
        while (chars.Count < 12)
            chars.Add(all[System.Security.Cryptography.RandomNumberGenerator.GetInt32(all.Length)]);
        return new string(chars.OrderBy(_ =>
            System.Security.Cryptography.RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
    }
}

[Area("Admin"), Authorize(Roles = "Admin,Staff")]
public class ReportsController : AdminBaseController
{
    public ReportsController(AppDbContext db) : base(db) { }

    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var start = (from ?? DateTime.UtcNow.Date.AddDays(-30)).Date;
        var end = (to ?? DateTime.UtcNow.Date).Date.AddDays(1);
        ViewBag.From = start.ToString("yyyy-MM-dd");
        ViewBag.To = end.AddDays(-1).ToString("yyyy-MM-dd");
        ViewBag.Revenue = await Db.Orders
            .Where(o => o.Status == OrderStatus.Completed && o.CreatedAt >= start && o.CreatedAt < end)
            .SumAsync(o => o.Total);
        ViewBag.OrderCount = await Db.Orders.CountAsync(o => o.CreatedAt >= start && o.CreatedAt < end);
        ViewBag.TopProducts = await Db.OrderDetails
            .Where(d => d.Order!.Status == OrderStatus.Completed && d.Order.CreatedAt >= start && d.Order.CreatedAt < end && !d.IsGift)
            .GroupBy(d => d.ProductName)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(d => d.Quantity), Revenue = g.Sum(d => d.Quantity * d.UnitPrice) })
            .OrderByDescending(x => x.Quantity).Take(10).ToListAsync();
        ViewBag.LowStock = await Db.Products.Include(p => p.Brand)
            .Where(p => p.IsActive && p.Stock <= 10).OrderBy(p => p.Stock).ToListAsync();
        return View();
    }
}
