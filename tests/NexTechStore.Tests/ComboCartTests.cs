using NexTechStore.Models;
using NexTechStore.Services;
using Xunit;

namespace NexTechStore.Tests;

public class ComboCartTests
{
    private static CartItem ComboLine(int quantity = 2) => new()
    {
        ComboId = 1,
        Name = "Combo Galaxy A55 bảo vệ toàn diện",
        UnitPrice = 9_990_000,
        Quantity = quantity,
        Components = new List<CartComponent>
        {
            new() { ProductId = 1, Name = "Galaxy A55", QuantityPerCombo = 1 },
            new() { ProductId = 19, Name = "Ốp lưng", QuantityPerCombo = 1 },
            new() { ProductId = 16, Name = "Sạc nhanh", QuantityPerCombo = 2 }
        }
    };

    [Fact]
    public void Subtotal_ComboLineUsesComboPriceNotComponentPrices()
    {
        var items = new List<CartItem> { ComboLine(2), new() { ProductId = 16, UnitPrice = 690_000, Quantity = 1 } };
        Assert.Equal(2 * 9_990_000 + 690_000, PricingCalculator.Subtotal(items));
    }

    [Fact]
    public void RequiredUnits_AggregatesComboComponentsAndLooseProducts()
    {
        var items = new List<CartItem> { ComboLine(2), new() { ProductId = 16, UnitPrice = 690_000, Quantity = 1 } };
        var required = CartStockCalculator.RequiredUnits(items);
        Assert.Equal(2, required[1]);
        Assert.Equal(2, required[19]);
        Assert.Equal(5, required[16]); // 2 sạc mỗi combo x 2 combo + 1 chiếc lẻ
    }

    [Fact]
    public void MaxComboQuantity_LimitedByScarcestComponentAndCart()
    {
        var combo = new Combo
        {
            Id = 1,
            Items = new List<ComboItem>
            {
                new() { ProductId = 1, Quantity = 1, Product = new Product { Id = 1, Stock = 10 } },
                new() { ProductId = 19, Quantity = 1, Product = new Product { Id = 19, Stock = 3 } },
                new() { ProductId = 16, Quantity = 2, Product = new Product { Id = 16, Stock = 9 } }
            }
        };
        Assert.Equal(3, CartStockCalculator.MaxComboQuantity(combo, new Dictionary<int, int>()));
        // Giỏ đã giữ 2 ốp lưng thì chỉ thêm được 1 combo nữa.
        Assert.Equal(1, CartStockCalculator.MaxComboQuantity(combo,
            new Dictionary<int, int> { [19] = 2 }));
    }

    [Fact]
    public void Discount_VoucherAppliesOnCartWithCombo()
    {
        var now = new DateTime(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc);
        var voucher = new Voucher
        {
            Code = "WELCOME10", DiscountType = DiscountType.Percent, Value = 10,
            MinOrderAmount = 500_000, MaxDiscountAmount = 300_000,
            StartAt = now.AddDays(-1), EndAt = now.AddDays(30), UsageLimit = 100
        };
        var subtotal = PricingCalculator.Subtotal(new List<CartItem> { ComboLine(1) });
        Assert.Equal(9_990_000, subtotal);
        Assert.Equal(300_000, PricingCalculator.Discount(voucher, subtotal, now));
    }
}
