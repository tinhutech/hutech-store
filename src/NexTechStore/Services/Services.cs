using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;

namespace NexTechStore.Services;

public class CartComponent
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public int QuantityPerCombo { get; set; } = 1;
}

public class CartItem
{
    // Dòng sản phẩm lẻ: ProductId có giá trị. Dòng combo: ComboId có giá trị,
    // Components liệt kê sản phẩm thành phần trong một combo.
    public int ProductId { get; set; }
    public int? ComboId { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    // Quà tặng kèm của dòng sản phẩm lẻ: mỗi chiếc sản phẩm chính tặng 1 chiếc quà.
    // Quà có trừ tồn kho khi đặt hàng và hoàn lại khi hủy đơn.
    public int? GiftProductId { get; set; }
    public string? GiftName { get; set; }
    public List<CartComponent> Components { get; set; } = new();
    public bool IsCombo => ComboId is not null;
    public string LineKey => IsCombo ? $"c{ComboId}" : $"p{ProductId}";
    public decimal LineTotal => UnitPrice * Quantity;
}

// Tính nhu cầu tồn kho của giỏ: cộng dồn sản phẩm lẻ, quà tặng kèm và thành phần combo.
public static class CartStockCalculator
{
    public static Dictionary<int, int> RequiredUnits(IEnumerable<CartItem> items)
    {
        var required = new Dictionary<int, int>();
        foreach (var item in items)
        {
            if (item.IsCombo)
                foreach (var component in item.Components)
                    required[component.ProductId] = required.GetValueOrDefault(component.ProductId)
                        + component.QuantityPerCombo * item.Quantity;
            else if (item.ProductId > 0)
            {
                required[item.ProductId] = required.GetValueOrDefault(item.ProductId) + item.Quantity;
                if (item.GiftProductId is > 0)
                    required[item.GiftProductId.Value] = required.GetValueOrDefault(item.GiftProductId.Value) + item.Quantity;
            }
        }
        return required;
    }

    // Số combo tối đa thêm được khi đã tính tồn kho còn lại sau giỏ hiện tại.
    public static int MaxComboQuantity(Combo combo, IReadOnlyDictionary<int, int> alreadyRequired)
    {
        if (combo.Items.Count == 0) return 0;
        return combo.Items.Min(i => i.Quantity <= 0 || i.Product is null ? 0
            : Math.Max(0, i.Product.Stock - alreadyRequired.GetValueOrDefault(i.ProductId)) / i.Quantity);
    }
}

public static class PricingCalculator
{
    public const decimal FreeShippingThreshold = 500_000m;
    public const decimal StandardShippingFee = 30_000m;

    public static decimal Subtotal(IEnumerable<CartItem> items) => items.Sum(i => i.LineTotal);

    public static decimal Discount(Voucher? voucher, decimal subtotal, DateTime nowUtc)
    {
        if (voucher is null || !voucher.IsActive) return 0;
        if (nowUtc < voucher.StartAt || nowUtc > voucher.EndAt) return 0;
        if (subtotal < voucher.MinOrderAmount) return 0;
        if (voucher.UsedCount >= voucher.UsageLimit) return 0;
        var discount = voucher.DiscountType == DiscountType.Percent
            ? subtotal * voucher.Value / 100m
            : voucher.Value;
        if (voucher.MaxDiscountAmount is > 0)
            discount = Math.Min(discount, voucher.MaxDiscountAmount.Value);
        return Math.Min(Math.Round(discount, 0), subtotal);
    }

    public static decimal ShippingFee(decimal subtotalAfterDiscount)
        => subtotalAfterDiscount >= FreeShippingThreshold || subtotalAfterDiscount == 0 ? 0 : StandardShippingFee;

    public static decimal Total(decimal subtotal, decimal discount)
        => Math.Max(0, subtotal - discount) + ShippingFee(subtotal - discount);
}

public interface ICartService
{
    List<CartItem> GetItems();
    void Add(Product product, int quantity);
    void AddCombo(Combo combo, int quantity);
    void UpdateLine(string lineKey, int quantity);
    void RemoveLine(string lineKey);
    void Clear();
    void SaveItems(List<CartItem> items);
    int Count { get; }
    decimal Subtotal { get; }
}

public class CartService : ICartService
{
    private const string Key = "HutechStoreCart";
    private readonly IHttpContextAccessor _http;
    public CartService(IHttpContextAccessor http) => _http = http;
    private ISession Session => _http.HttpContext!.Session;

    public List<CartItem> GetItems()
    {
        var json = Session.GetString(Key);
        return string.IsNullOrEmpty(json) ? new() : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new();
    }
    private void Save(List<CartItem> items) => Session.SetString(Key, JsonSerializer.Serialize(items));

    public void Add(Product product, int quantity)
    {
        var items = GetItems();
        var found = items.FirstOrDefault(i => !i.IsCombo && i.ProductId == product.Id);
        if (found is null)
            items.Add(new CartItem
            {
                ProductId = product.Id, Name = product.Name, Slug = product.Slug,
                ImageUrl = product.ImageUrl, UnitPrice = product.EffectivePrice,
                Quantity = Math.Max(1, quantity), GiftProductId = product.GiftProductId, GiftName = product.GiftProduct?.Name
            });
        else
        {
            found.Quantity += Math.Max(1, quantity);
            found.GiftProductId = product.GiftProductId;
            found.GiftName = product.GiftProduct?.Name;
        }
        Save(items);
    }
    public void AddCombo(Combo combo, int quantity)
    {
        var items = GetItems();
        var found = items.FirstOrDefault(i => i.ComboId == combo.Id);
        if (found is null)
            items.Add(new CartItem
            {
                ComboId = combo.Id, Name = combo.Name, Slug = combo.Slug,
                ImageUrl = combo.ImageUrl, UnitPrice = combo.Price,
                Quantity = Math.Max(1, quantity),
                Components = combo.Items.Select(i => new CartComponent
                {
                    ProductId = i.ProductId, Name = i.Product?.Name ?? "",
                    QuantityPerCombo = i.Quantity
                }).ToList()
            });
        else found.Quantity += Math.Max(1, quantity);
        Save(items);
    }
    public void UpdateLine(string lineKey, int quantity)
    {
        var items = GetItems();
        var found = items.FirstOrDefault(i => i.LineKey == lineKey);
        if (found is null) return;
        if (quantity <= 0) items.Remove(found); else found.Quantity = quantity;
        Save(items);
    }
    public void RemoveLine(string lineKey)
    {
        var items = GetItems();
        items.RemoveAll(i => i.LineKey == lineKey);
        Save(items);
    }
    public void Clear() => Session.Remove(Key);
    // Ghi lại giỏ sau khi máy chủ làm mới giá, quà tặng và thành phần combo.
    public void SaveItems(List<CartItem> items) => Save(items);
    public int Count => GetItems().Sum(i => i.Quantity);
    public decimal Subtotal => PricingCalculator.Subtotal(GetItems());
}

public interface IProductService
{
    IQueryable<Product> Query(string? search, int? categoryId, int? brandId, decimal? minPrice, decimal? maxPrice, string? sort);
    Task<Product?> GetBySlugAsync(string slug);
    Task<List<Product>> RelatedAsync(Product product, int take = 4);
    Task<List<Product>> BestSellersAsync(int take = 8);
    Task<List<Product>> FeaturedAsync(int take = 8);
    Task<List<Product>> NewestAsync(int take = 8);
    Task<List<RecommendationItem>> FrequentlyBoughtWithAsync(
        IReadOnlyCollection<int> seedProductIds, IReadOnlyCollection<int> excludeProductIds,
        int? fallbackCategoryId = null, int take = 4);
}

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    public ProductService(AppDbContext db) => _db = db;

    public IQueryable<Product> Query(string? search, int? categoryId, int? brandId, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        var q = _db.Products.Include(p => p.Brand).Include(p => p.Category).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Sku.ToLower().Contains(s)
                || (p.Brand != null && p.Brand.Name.ToLower().Contains(s)));
        }
        if (categoryId is > 0)
        {
            var ids = _db.Categories.Where(c => c.Id == categoryId || c.ParentId == categoryId).Select(c => c.Id);
            q = q.Where(p => ids.Contains(p.CategoryId));
        }
        if (brandId is > 0) q = q.Where(p => p.BrandId == brandId);
        // Giá hiệu lực phải khớp Product.EffectivePrice: giá khuyến mãi chỉ
        // áp dụng khi lớn hơn 0 và nhỏ hơn giá gốc, tránh lọc/sắp xếp sai giá.
        if (minPrice is > 0) q = q.Where(p =>
            (p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price) >= minPrice);
        if (maxPrice is > 0) q = q.Where(p =>
            (p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price) <= maxPrice);
        q = sort switch
        {
            "price-asc" => q.OrderBy(p => p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price),
            "price-desc" => q.OrderByDescending(p => p.SalePrice != null && p.SalePrice > 0 && p.SalePrice < p.Price ? p.SalePrice.Value : p.Price),
            "name" => q.OrderBy(p => p.Name),
            _ => q.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt)
        };
        return q;
    }

    public Task<Product?> GetBySlugAsync(string slug) => _db.Products
        .Include(p => p.Brand).Include(p => p.Category).Include(p => p.GiftProduct)
        .Include(p => p.Reviews.Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt))
        .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);

    public Task<List<Product>> RelatedAsync(Product product, int take = 4) => _db.Products
        .Include(p => p.Brand).Where(p => p.IsActive && p.Id != product.Id && p.CategoryId == product.CategoryId)
        .OrderByDescending(p => p.IsFeatured).Take(take).ToListAsync();

    public async Task<List<Product>> BestSellersAsync(int take = 8)
    {
        var ids = await _db.OrderDetails
            .Where(d => d.Order!.Status != OrderStatus.Cancelled && d.ProductId != null && !d.IsGift)
            .GroupBy(d => d.ProductId!.Value).OrderByDescending(g => g.Sum(d => d.Quantity))
            .Select(g => g.Key).Take(take).ToListAsync();
        var products = await _db.Products.Include(p => p.Brand).Where(p => ids.Contains(p.Id) && p.IsActive).ToListAsync();
        return ids.Select(id => products.FirstOrDefault(p => p.Id == id)).Where(p => p is not null).Cast<Product>().ToList();
    }

    public Task<List<Product>> FeaturedAsync(int take = 8) => _db.Products.Include(p => p.Brand)
        .Where(p => p.IsActive && p.IsFeatured).OrderByDescending(p => p.CreatedAt).Take(take).ToListAsync();

    public Task<List<Product>> NewestAsync(int take = 8) => _db.Products.Include(p => p.Brand)
        .Where(p => p.IsActive).OrderByDescending(p => p.CreatedAt).Take(take).ToListAsync();

    // Gợi ý thường mua cùng nhau: đếm số đơn không bị hủy mà hai sản phẩm
    // xuất hiện cùng nhau (kể cả thành phần trong combo). Dữ liệu đơn chưa đủ
    // thì dự phòng bằng sản phẩm cùng loại, đánh dấu FromOrders = false.
    public async Task<List<RecommendationItem>> FrequentlyBoughtWithAsync(
        IReadOnlyCollection<int> seedProductIds, IReadOnlyCollection<int> excludeProductIds,
        int? fallbackCategoryId = null, int take = 4)
    {
        var exclude = excludeProductIds.Concat(seedProductIds).Distinct().ToHashSet();
        var result = new List<RecommendationItem>();
        if (seedProductIds.Count > 0)
        {
            // Các đơn có chứa ít nhất một sản phẩm gốc.
            var seedOrderIds = await _db.OrderDetails
                .Where(d => d.Order!.Status != OrderStatus.Cancelled && !d.IsGift
                    && ((d.ProductId != null && seedProductIds.Contains(d.ProductId.Value))
                        || d.Components.Any(c => seedProductIds.Contains(c.ProductId))))
                .Select(d => d.OrderId).Distinct().ToListAsync();
            if (seedOrderIds.Count > 0)
            {
                var lines = await _db.OrderDetails
                    .Where(d => seedOrderIds.Contains(d.OrderId) && !d.IsGift)
                    .Select(d => new
                    {
                        d.OrderId, d.ProductId,
                        ComponentIds = d.Components.Select(c => c.ProductId).ToList()
                    }).ToListAsync();
                var coCounts = new Dictionary<int, HashSet<int>>();
                foreach (var line in lines)
                {
                    var productIds = line.ComponentIds
                        .Concat(line.ProductId is null ? Enumerable.Empty<int>() : new[] { line.ProductId.Value })
                        .Distinct();
                    foreach (var pid in productIds)
                    {
                        if (exclude.Contains(pid)) continue;
                        if (!coCounts.TryGetValue(pid, out var orders)) coCounts[pid] = orders = new HashSet<int>();
                        orders.Add(line.OrderId);
                    }
                }
                var rankedIds = coCounts.OrderByDescending(kv => kv.Value.Count)
                    .ThenBy(kv => kv.Key).Select(kv => kv.Key).ToList();
                var products = await _db.Products.Include(p => p.Brand)
                    .Where(p => rankedIds.Contains(p.Id) && p.IsActive && p.Stock > 0).ToListAsync();
                foreach (var id in rankedIds)
                {
                    var product = products.FirstOrDefault(p => p.Id == id);
                    if (product is null) continue;
                    result.Add(new RecommendationItem
                    { Product = product, FromOrders = true, CoPurchaseOrders = coCounts[id].Count });
                    if (result.Count >= take) return result;
                }
            }
        }
        // Dự phòng: sản phẩm cùng loại (hoặc nổi bật nếu không có danh mục), ghi rõ là gợi ý cùng loại.
        var usedIds = exclude.Concat(result.Select(r => r.Product.Id)).ToList();
        var fallbackQuery = _db.Products.Include(p => p.Brand)
            .Where(p => p.IsActive && p.Stock > 0 && !usedIds.Contains(p.Id));
        if (fallbackCategoryId is > 0)
            fallbackQuery = fallbackQuery.Where(p => p.CategoryId == fallbackCategoryId);
        var fallback = await fallbackQuery
            .OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt)
            .Take(take - result.Count).ToListAsync();
        result.AddRange(fallback.Select(p => new RecommendationItem { Product = p, FromOrders = false }));
        return result;
    }
}

public interface IEmailService
{
    Task LogAsync(string to, string subject, string body);
}

// Khung v1: ghi nhật ký email vào bảng EmailLogs, chưa gửi thật.
// Khi có SMTP, thay thân hàm này bằng SmtpClient hoặc dịch vụ email giao dịch.
public class EmailService : IEmailService
{
    private readonly AppDbContext _db;
    private readonly ILogger<EmailService> _logger;
    public EmailService(AppDbContext db, ILogger<EmailService> logger) { _db = db; _logger = logger; }
    public async Task LogAsync(string to, string subject, string body)
    {
        _db.EmailLogs.Add(new EmailLog { To = to, Subject = subject, Body = body });
        await _db.SaveChangesAsync();
        _logger.LogInformation("Email (nhật ký, chưa gửi thật) tới {To}: {Subject}", to, subject);
    }
}

public interface IOrderService
{
    Task<(Order? Order, string? Error)> CreateOrderAsync(CheckoutRequest request, List<CartItem> items, string? userId);
}

public class CheckoutRequest
{
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string? Note { get; set; }
    public string? VoucherCode { get; set; }
    public string PaymentMethod { get; set; } = "COD";
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly IEmailService _email;
    public OrderService(AppDbContext db, IEmailService email) { _db = db; _email = email; }

    public async Task<(Order? Order, string? Error)> CreateOrderAsync(CheckoutRequest request, List<CartItem> items, string? userId)
    {
        if (items.Count == 0) return (null, "Giỏ hàng đang trống.");

        // Chốt giá và thành phần theo cơ sở dữ liệu, không tin giá từ trình duyệt.
        var comboIds = items.Where(i => i.IsCombo).Select(i => i.ComboId!.Value).Distinct().ToList();
        var combos = await _db.Combos.Include(c => c.Items).ThenInclude(i => i.Product)
            .Where(c => comboIds.Contains(c.Id) && c.IsActive).ToListAsync();
        foreach (var item in items.Where(i => i.IsCombo))
        {
            var combo = combos.FirstOrDefault(c => c.Id == item.ComboId);
            if (combo is null || combo.Items.Count == 0)
                return (null, $"Combo {item.Name} không còn kinh doanh.");
            item.Name = combo.Name;
            item.UnitPrice = combo.Price;
            item.Components = combo.Items.Select(i => new CartComponent
            {
                ProductId = i.ProductId, Name = i.Product?.Name ?? "",
                QuantityPerCombo = i.Quantity
            }).ToList();
        }

        // Quà tặng kèm chốt theo cấu hình hiện tại trong cơ sở dữ liệu:
        // mỗi chiếc sản phẩm lẻ tặng 1 chiếc quà, quà trừ tồn kho như sản phẩm thường.
        // Sản phẩm thành phần trong combo không phát sinh quà riêng.
        var looseIds = items.Where(i => !i.IsCombo).Select(i => i.ProductId).Distinct().ToList();
        var looseProducts = await _db.Products.Include(p => p.GiftProduct)
            .Where(p => looseIds.Contains(p.Id)).ToListAsync();
        foreach (var item in items.Where(i => !i.IsCombo))
        {
            var product = looseProducts.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is null || !product.IsActive)
                return (null, "Một sản phẩm trong giỏ không còn kinh doanh.");
            item.GiftProductId = product.GiftProduct is { IsActive: true } ? product.GiftProductId : null;
            item.GiftName = item.GiftProductId is null ? null : product.GiftProduct!.Name;
            item.UnitPrice = product.EffectivePrice;
        }

        var required = CartStockCalculator.RequiredUnits(items);
        var productIds = required.Keys.ToList();
        var products = await _db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
        foreach (var (productId, units) in required)
        {
            var product = products.FirstOrDefault(p => p.Id == productId);
            if (product is null || !product.IsActive)
                return (null, "Một sản phẩm trong giỏ không còn kinh doanh.");
            if (product.Stock < units)
                return (null, $"Sản phẩm {product.Name} chỉ còn {product.Stock} chiếc trong kho, giỏ hàng cần {units} chiếc (đã gồm quà tặng kèm nếu có).");
        }
        var subtotal = PricingCalculator.Subtotal(items);
        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(request.VoucherCode))
            voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == request.VoucherCode.Trim().ToUpper());
        var discount = PricingCalculator.Discount(voucher, subtotal, DateTime.UtcNow);
        // Khách nhập mã mà mã không dùng được thì báo rõ, không âm thầm bỏ giảm giá.
        if (!string.IsNullOrWhiteSpace(request.VoucherCode) && discount <= 0)
            return (null, "Mã giảm giá không hợp lệ hoặc chưa đủ điều kiện áp dụng. Vui lòng kiểm tra lại mã hoặc xóa mã để đặt hàng.");
        if (items.Any(i => i.Quantity <= 0))
            return (null, "Số lượng trong giỏ hàng chưa hợp lệ.");
        var order = new Order
        {
            Code = "HT" + DateTime.UtcNow.ToString("yyMMddHHmmss") + Random.Shared.Next(1000, 10000),
            UserId = userId, CustomerName = request.CustomerName, Email = request.Email,
            Phone = request.Phone, Address = request.Address, Note = request.Note,
            Subtotal = subtotal, DiscountAmount = discount,
            ShippingFee = PricingCalculator.ShippingFee(subtotal - discount),
            Total = PricingCalculator.Total(subtotal, discount),
            VoucherCode = discount > 0 ? voucher!.Code : null,
            PaymentMethod = request.PaymentMethod, Status = OrderStatus.Pending,
            Details = items.SelectMany(i =>
            {
                var lines = new List<OrderDetail>
                {
                    new()
                    {
                        ProductId = i.IsCombo ? null : i.ProductId,
                        ComboId = i.ComboId,
                        ProductName = i.Name, UnitPrice = i.UnitPrice, Quantity = i.Quantity,
                        Components = i.IsCombo
                            ? i.Components.Select(c => new OrderDetailComponent
                            {
                                ProductId = c.ProductId, ProductName = c.Name,
                                Quantity = c.QuantityPerCombo * i.Quantity
                            }).ToList()
                            : new List<OrderDetailComponent>()
                    }
                };
                // Dòng quà chụp tại thời điểm đặt: giá 0, hủy đơn hoàn tồn kho quà.
                if (!i.IsCombo && i.GiftProductId is > 0)
                    lines.Add(new OrderDetail
                    {
                        ProductId = i.GiftProductId, ProductName = i.GiftName ?? "Quà tặng kèm",
                        UnitPrice = 0, Quantity = i.Quantity, IsGift = true
                    });
                return lines;
            }).ToList()
        };
        // Trừ kho và lượt voucher bằng cập nhật có điều kiện trong một giao dịch:
        // hai khách đặt đồng thời không thể cùng lấy chiếc cuối cùng hay lượt mã cuối.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        foreach (var (productId, units) in required)
        {
            var changed = await _db.Products
                .Where(p => p.Id == productId && p.Stock >= units)
                .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock - units));
            if (changed == 0)
                return (null, "Một sản phẩm trong giỏ vừa hết hàng. Vui lòng kiểm tra lại giỏ hàng.");
            products.First(p => p.Id == productId).Stock -= units;
        }
        if (discount > 0 && voucher is not null)
        {
            var changed = await _db.Vouchers
                .Where(v => v.Id == voucher.Id && v.UsedCount < v.UsageLimit)
                .ExecuteUpdateAsync(set => set.SetProperty(v => v.UsedCount, v => v.UsedCount + 1));
            if (changed == 0)
                return (null, "Mã giảm giá vừa hết lượt sử dụng. Vui lòng xóa mã hoặc chọn mã khác.");
            voucher.UsedCount++;
        }
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        await _email.LogAsync(order.Email, "Hutech Store xác nhận đơn " + order.Code,
            $"Cảm ơn {order.CustomerName}. Đơn {order.Code} tổng {order.Total:N0} đồng, thanh toán {order.PaymentMethod}.");
        return (order, null);
    }
}
