using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;
using Xunit;

namespace NexTechStore.Tests;

// Kiểm thử luồng VNPay bằng khóa giả lập trong test, không phải khóa đối tác thật.
public class VnPayTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly VnPayService _service;

    public VnPayTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new VnPayService(_db, Options.Create(new VnPayOptions
        {
            TmnCode = "TESTCODE",
            HashSecret = "khoa-gia-lap-chi-dung-trong-test",
            Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html"
        }));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private async Task<Order> CreateOrderAsync(decimal total = 1_000_000)
    {
        var order = new Order
        {
            Code = "HTTEST" + Random.Shared.Next(100000, 999999),
            CustomerName = "Khách test", Email = "test@example.local",
            Phone = "0900000000", Address = "Địa chỉ test",
            Subtotal = total, Total = total, PaymentMethod = "VNPay"
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await _service.CreatePaymentUrlAsync(order, "127.0.0.1",
            "https://localhost/thanh-toan/vnpay-return");
        return order;
    }

    private Dictionary<string, string> Callback(Order order, bool success = true,
        string? amount = null, string? txnRef = null)
    {
        var parameters = new Dictionary<string, string>
        {
            ["vnp_Amount"] = amount ?? ((long)(order.Total * 100)).ToString(),
            ["vnp_BankCode"] = "NCB",
            ["vnp_OrderInfo"] = $"Thanh toan don hang {order.Code}",
            ["vnp_PayDate"] = "20261222120000",
            ["vnp_ResponseCode"] = success ? "00" : "24",
            ["vnp_TmnCode"] = "TESTCODE",
            ["vnp_TransactionNo"] = "12345678",
            ["vnp_TransactionStatus"] = success ? "00" : "02",
            ["vnp_TxnRef"] = txnRef ?? order.PaymentTxnRef!
        };
        parameters["vnp_SecureHash"] = VnPayService.Sign(parameters, "khoa-gia-lap-chi-dung-trong-test");
        return parameters;
    }

    [Fact]
    public async Task CreatePaymentUrl_SignsParametersAndMultipliesAmountBy100()
    {
        var order = await CreateOrderAsync(1_500_000);
        var url = await _service.CreatePaymentUrlAsync(order, "127.0.0.1",
            "https://localhost/thanh-toan/vnpay-return");
        Assert.StartsWith("https://sandbox.vnpayment.vn/paymentv2/vpcpay.html?", url);
        var query = url.Split('?', 2)[1].Split('&')
            .Select(p => p.Split('=', 2))
            .ToDictionary(p => Uri.UnescapeDataString(p[0]),
                p => Uri.UnescapeDataString(p[1].Replace("+", " ")));
        Assert.Equal("150000000", query["vnp_Amount"]);
        Assert.Equal("2.1.0", query["vnp_Version"]);
        Assert.True(_service.VerifySignature(query));
    }

    [Fact]
    public async Task Ipn_ValidSuccess_MarksPaidOnceAndDuplicateReturns02()
    {
        var order = await CreateOrderAsync();
        var callback = Callback(order);
        var first = await _service.ProcessCallbackAsync(callback);
        Assert.Equal("00", first.RspCode);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.NotNull(order.PaidAt);
        Assert.Equal("12345678", order.PaymentTransactionNo);
        var paidAt = order.PaidAt;

        var duplicate = await _service.ProcessCallbackAsync(callback);
        Assert.Equal("02", duplicate.RspCode);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Equal(paidAt, order.PaidAt);
    }

    [Fact]
    public async Task Ipn_WrongAmount_Returns04AndDoesNotMarkPaid()
    {
        var order = await CreateOrderAsync();
        var result = await _service.ProcessCallbackAsync(Callback(order, amount: "100"));
        Assert.Equal("04", result.RspCode);
        Assert.Equal(PaymentStatus.Unpaid, order.PaymentStatus);
    }

    [Fact]
    public async Task Ipn_WrongSignature_Returns97AndDoesNotMarkPaid()
    {
        var order = await CreateOrderAsync();
        var callback = Callback(order);
        callback["vnp_Amount"] = "100"; // sửa số tiền sau khi ký
        var result = await _service.ProcessCallbackAsync(callback);
        Assert.Equal("97", result.RspCode);
        Assert.Equal(PaymentStatus.Unpaid, order.PaymentStatus);
    }

    [Fact]
    public async Task Ipn_UnknownOrder_Returns01()
    {
        var order = await CreateOrderAsync();
        var result = await _service.ProcessCallbackAsync(Callback(order, txnRef: "KHONG-TON-TAI"));
        Assert.Equal("01", result.RspCode);
    }

    [Fact]
    public async Task Ipn_FailedThenSuccessRetry_MarksFailedThenPaid()
    {
        var order = await CreateOrderAsync();
        var failed = await _service.ProcessCallbackAsync(Callback(order, success: false));
        Assert.Equal("00", failed.RspCode);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
        Assert.Null(order.PaidAt);

        var retry = await _service.ProcessCallbackAsync(Callback(order, success: true));
        Assert.Equal("00", retry.RspCode);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
    }

    [Fact]
    public void DemoMode_WhenNotConfigured_UsesInternalDemoGateway()
    {
        var demo = new VnPayService(_db, Options.Create(new VnPayOptions()));
        Assert.True(demo.IsDemoMode);
        Assert.False(demo.IsConfigured);
    }
}
