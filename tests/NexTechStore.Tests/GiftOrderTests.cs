using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;
using Xunit;

namespace NexTechStore.Tests;

// Quà tặng kèm trừ tồn kho: mỗi sản phẩm chính tặng 1 quà, dòng quà trong đơn
// có giá 0 và chụp tại thời điểm đặt để hủy đơn hoàn đúng tồn kho.
public class GiftOrderTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;

    private class FakeEmailService : IEmailService
    {
        public Task LogAsync(string to, string subject, string body) => Task.CompletedTask;
    }

    public GiftOrderTests()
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

    private async Task<(Product Main, Product Gift)> SeedProductsAsync(int mainStock, int giftStock)
    {
        var category = new Category { Name = "Điện thoại", Slug = "dien-thoai" };
        var brand = new Brand { Name = "Samsung", Slug = "samsung" };
        _db.Categories.Add(category);
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync();
        var gift = new Product
        {
            Sku = "GIFT-1", Name = "Ốp lưng tặng kèm", Slug = "op-lung-tang",
            CategoryId = category.Id, BrandId = brand.Id,
            Price = 250_000, Stock = giftStock
        };
        var main = new Product
        {
            Sku = "MAIN-1", Name = "Điện thoại chính", Slug = "dien-thoai-chinh",
            CategoryId = category.Id, BrandId = brand.Id,
            Price = 10_000_000, Stock = mainStock, GiftProduct = gift
        };
        _db.Products.AddRange(main, gift);
        await _db.SaveChangesAsync();
        return (main, gift);
    }

    private static CheckoutRequest Request() => new()
    {
        CustomerName = "Khách test", Email = "test@example.local",
        Phone = "0900000000", Address = "Địa chỉ test", PaymentMethod = "COD"
    };

    [Fact]
    public void RequiredUnits_IncludesGiftPerMainProduct()
    {
        var items = new List<CartItem>
        {
            new() { ProductId = 1, Quantity = 3, GiftProductId = 2, GiftName = "Quà" },
            new() { ProductId = 2, Quantity = 1 }
        };
        var required = CartStockCalculator.RequiredUnits(items);
        Assert.Equal(3, required[1]);
        Assert.Equal(4, required[2]); // 3 quà + 1 chiếc mua lẻ
    }

    [Fact]
    public async Task CreateOrder_AddsZeroPriceGiftLineAndDeductsGiftStock()
    {
        var (main, gift) = await SeedProductsAsync(mainStock: 10, giftStock: 5);
        var service = new OrderService(_db, new FakeEmailService());
        var items = new List<CartItem>
        {
            new() { ProductId = main.Id, Name = main.Name, Quantity = 2 }
        };
        var (order, error) = await service.CreateOrderAsync(Request(), items, null);
        Assert.Null(error);
        Assert.NotNull(order);
        var giftLine = Assert.Single(order!.Details, d => d.IsGift);
        Assert.Equal(gift.Id, giftLine.ProductId);
        Assert.Equal(0, giftLine.UnitPrice);
        Assert.Equal(2, giftLine.Quantity);
        Assert.Equal(20_000_000, order.Subtotal); // quà không tính tiền
        Assert.Equal(8, (await _db.Products.FindAsync([main.Id], TestContext.Current.CancellationToken))!.Stock);
        Assert.Equal(3, (await _db.Products.FindAsync([gift.Id], TestContext.Current.CancellationToken))!.Stock);
    }

    [Fact]
    public async Task CreateOrder_InsufficientGiftStock_IsRejectedWithoutOrder()
    {
        var (main, gift) = await SeedProductsAsync(mainStock: 10, giftStock: 1);
        var service = new OrderService(_db, new FakeEmailService());
        var items = new List<CartItem>
        {
            new() { ProductId = main.Id, Name = main.Name, Quantity = 2 }
        };
        var (order, error) = await service.CreateOrderAsync(Request(), items, null);
        Assert.Null(order);
        Assert.NotNull(error);
        Assert.Contains("quà tặng kèm", error);
        Assert.Equal(0, await _db.Orders.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(1, (await _db.Products.FindAsync([gift.Id], TestContext.Current.CancellationToken))!.Stock);
    }

    [Fact]
    public void SlugHelper_RemovesVietnameseDiacritics()
    {
        Assert.Equal("combo-dien-thoai-tang-op-lung",
            SlugHelper.ToSlug("Combo Điện thoại tặng Ốp lưng!"));
    }
}
