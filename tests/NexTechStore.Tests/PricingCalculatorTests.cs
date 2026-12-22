using NexTechStore.Models;
using NexTechStore.Services;
using Xunit;

namespace NexTechStore.Tests;

public class PricingCalculatorTests
{
    private static readonly DateTime Now = new(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Subtotal_SumsLineTotals()
    {
        var items = new List<CartItem>
        {
            new() { UnitPrice = 100_000, Quantity = 2 },
            new() { UnitPrice = 50_000, Quantity = 3 }
        };
        Assert.Equal(350_000, PricingCalculator.Subtotal(items));
    }

    [Fact]
    public void Discount_PercentWithCap_IsCapped()
    {
        var voucher = new Voucher
        {
            Code = "WELCOME10", DiscountType = DiscountType.Percent, Value = 10,
            MinOrderAmount = 500_000, MaxDiscountAmount = 300_000,
            StartAt = Now.AddDays(-1), EndAt = Now.AddDays(30), UsageLimit = 100
        };
        Assert.Equal(300_000, PricingCalculator.Discount(voucher, 10_000_000, Now));
    }

    [Fact]
    public void Discount_AmountVoucher_ReturnsFixedAmount()
    {
        var voucher = new Voucher
        {
            Code = "TECH200K", DiscountType = DiscountType.Amount, Value = 200_000,
            MinOrderAmount = 3_000_000, StartAt = Now.AddDays(-1), EndAt = Now.AddDays(30), UsageLimit = 100
        };
        Assert.Equal(200_000, PricingCalculator.Discount(voucher, 5_000_000, Now));
    }

    [Fact]
    public void Discount_BelowMinimumOrder_ReturnsZero()
    {
        var voucher = new Voucher
        {
            Code = "TECH200K", DiscountType = DiscountType.Amount, Value = 200_000,
            MinOrderAmount = 3_000_000, StartAt = Now.AddDays(-1), EndAt = Now.AddDays(30), UsageLimit = 100
        };
        Assert.Equal(0, PricingCalculator.Discount(voucher, 1_000_000, Now));
    }

    [Fact]
    public void Discount_ExpiredOrExhausted_ReturnsZero()
    {
        var expired = new Voucher
        {
            Code = "OLD", DiscountType = DiscountType.Percent, Value = 50,
            StartAt = Now.AddDays(-30), EndAt = Now.AddDays(-1), UsageLimit = 100
        };
        var exhausted = new Voucher
        {
            Code = "FULL", DiscountType = DiscountType.Percent, Value = 50,
            StartAt = Now.AddDays(-1), EndAt = Now.AddDays(30), UsageLimit = 10, UsedCount = 10
        };
        Assert.Equal(0, PricingCalculator.Discount(expired, 1_000_000, Now));
        Assert.Equal(0, PricingCalculator.Discount(exhausted, 1_000_000, Now));
    }

    [Fact]
    public void Shipping_FreeFromFiveHundredThousand()
    {
        Assert.Equal(30_000, PricingCalculator.ShippingFee(499_000));
        Assert.Equal(0, PricingCalculator.ShippingFee(500_000));
        Assert.Equal(0, PricingCalculator.ShippingFee(0));
    }

    [Fact]
    public void Total_AppliesDiscountAndShipping()
    {
        Assert.Equal(430_000, PricingCalculator.Total(400_000, 0));
        Assert.Equal(900_000, PricingCalculator.Total(1_000_000, 100_000));
    }
}
