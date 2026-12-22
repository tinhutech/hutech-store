using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;
using Xunit;

namespace NexTechStore.Tests;

// Test hồi quy cho các lỗi tìm thấy khi rà soát bản nâng cấp Hutech Store:
// mã giảm giá sai bị bỏ qua âm thầm, lọc giá không khớp giá hiệu lực và
// callback VNPay áp nhầm cho đơn COD.
public class AuditRegressionTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;

    private class FakeEmailService : IEmailService
    {
        public Task LogAsync(string to, string subject, string body) => Task.CompletedTask;
    }

    public AuditRegressionTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private async Task<Product> SeedProductAsync(decimal price, decimal? salePrice, int stock = 10)
    {
        var category = new Category { Name = "Phụ kiện", Slug = "phu-kien-" + Guid.NewGuid().ToString("N")[..6] };
        var brand = new Brand { Name = "Anker", Slug = "anker-" + Guid.NewGuid().ToString("N")[..6] };
        _db.Categories.Add(category);
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
        var product = new Product
        {
            Sku = "HT-TEST-" + Guid.NewGuid().ToString("N")[..6],
            Name = "Sạc nhanh kiểm thử", Slug = "sac-kiem-thu-" + Guid.NewGuid().ToString("N")[..6],
            CategoryId = category.Id, BrandId = brand.Id,
            Price = price, SalePrice = salePrice, Stock = stock, IsActive = true
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return product;
    }

    private static CheckoutRequest Request(string? voucherCode) => new()
    {
        CustomerName = "Khách kiểm thử", Email = "khach@example.local",
        Phone = "0900000000", Address = "Địa chỉ kiểm thử",
        VoucherCode = voucherCode, PaymentMethod = "COD"
    };

    [Fact]
    public async Task CreateOrder_InvalidVoucherCode_IsRejectedWithClearError()
    {
        var product = await SeedProductAsync(1_000_000, null);
        var service = new OrderService(_db, new FakeEmailService());
        var items = new List<CartItem>
        {
            new() { ProductId = product.Id, Name = product.Name, Quantity = 1 }
        };
        var (order, error) = await service.CreateOrderAsync(Request("SAIMA"), items, null);
        Assert.Null(order);
        Assert.NotNull(error);
        Assert.Contains("Mã giảm giá", error);
        Assert.Equal(0, await _db.Orders.CountAsync(TestContext.Current.CancellationToken));
        // Tồn kho không bị trừ khi đơn bị từ chối vì mã giảm giá.
        Assert.Equal(10, (await _db.Products.FindAsync([product.Id], TestContext.Current.CancellationToken))!.Stock);
    }

    [Fact]
    public async Task ProductQuery_PriceFilterUsesEffectivePrice()
    {
        // Giá khuyến mãi cao hơn giá gốc là dữ liệu sai: giá hiệu lực phải là
        // giá gốc 1.000.000, nên lọc "từ 1.500.000" không được trả sản phẩm.
        var product = await SeedProductAsync(1_000_000, 2_000_000);
        Assert.Equal(1_000_000, product.EffectivePrice);
        var service = new ProductService(_db);
        var filtered = await service.Query(null, null, null, 1_500_000, null, null)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotContain(filtered, p => p.Id == product.Id);
        var included = await service.Query(null, null, null, 900_000, 1_100_000, "price-asc")
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Contains(included, p => p.Id == product.Id);
    }

    [Fact]
    public async Task VnPayCallback_ForCodOrder_DoesNotMarkPaid()
    {
        var order = new Order
        {
            Code = "HTTESTCOD1", CustomerName = "Khách kiểm thử",
            Email = "khach@example.local", Phone = "0900000000",
            Address = "Địa chỉ kiểm thử", Subtotal = 1_000_000, Total = 1_000_000,
            PaymentMethod = "COD", PaymentTxnRef = "HTTESTCOD1-20261222120000000"
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
        var service = new VnPayService(_db, Options.Create(new VnPayOptions
        {
            TmnCode = "TESTCODE",
            HashSecret = "khoa-gia-lap-chi-dung-trong-test"
        }));
        var parameters = new Dictionary<string, string>
        {
            ["vnp_Amount"] = "100000000",
            ["vnp_BankCode"] = "NCB",
            ["vnp_OrderInfo"] = "Thanh toan don hang HTTESTCOD1",
            ["vnp_PayDate"] = "20261222120000",
            ["vnp_ResponseCode"] = "00",
            ["vnp_TmnCode"] = "TESTCODE",
            ["vnp_TransactionNo"] = "12345678",
            ["vnp_TransactionStatus"] = "00",
            ["vnp_TxnRef"] = order.PaymentTxnRef
        };
        parameters["vnp_SecureHash"] =
            VnPayService.Sign(parameters, "khoa-gia-lap-chi-dung-trong-test");
        var (rspCode, _, _) = await service.ProcessCallbackAsync(parameters);
        Assert.Equal("01", rspCode);
        var saved = await _db.Orders.FindAsync([order.Id], TestContext.Current.CancellationToken);
        Assert.Equal(PaymentStatus.Unpaid, saved!.PaymentStatus);
    }

    [Fact]
    public void Discount_PercentOver100_IsCappedAtSubtotal()
    {
        var now = DateTime.UtcNow;
        var voucher = new Voucher
        {
            Code = "SIEU500", DiscountType = DiscountType.Percent, Value = 500,
            StartAt = now.AddDays(-1), EndAt = now.AddDays(1), UsageLimit = 10, IsActive = true
        };
        Assert.Equal(1_000_000, PricingCalculator.Discount(voucher, 1_000_000, now));
    }
}
