using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NexTechStore.Data;
using NexTechStore.Models;

namespace NexTechStore.Services;

// Cấu hình VNPay đọc từ appsettings.json mục "VnPay" hoặc biến môi trường
// VnPay__TmnCode, VnPay__HashSecret, VnPay__Url, VnPay__ReturnUrl.
// Không ghi khóa thật vào mã nguồn.
public class VnPayOptions
{
    public string? TmnCode { get; set; }
    public string? HashSecret { get; set; }
    // URL cổng thanh toán. Mặc định là môi trường sandbox của VNPay.
    public string Url { get; set; } = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
    // Để trống thì hệ thống tự suy ra từ địa chỉ website hiện tại.
    public string? ReturnUrl { get; set; }
}

public interface IVnPayService
{
    // Đã có TmnCode và HashSecret của đối tác (sandbox hoặc thật) hay chưa.
    bool IsConfigured { get; }
    // Chưa cấu hình thì chạy chế độ mô phỏng nội bộ, không gọi VNPay thật.
    bool IsDemoMode { get; }
    string TmnCode { get; }
    // Tạo URL chuyển khách sang cổng thanh toán (VNPay sandbox hoặc trang mô phỏng nội bộ),
    // đồng thời ghi mã tham chiếu giao dịch vào đơn hàng.
    Task<string> CreatePaymentUrlAsync(Order order, string ipAddress, string returnUrl);
    bool VerifySignature(IReadOnlyDictionary<string, string> parameters);
    // Xử lý callback IPN/Return: kiểm chữ ký, mã website, số tiền và chống trùng.
    // Chỉ callback hợp lệ mới đổi trạng thái thanh toán của đơn.
    Task<(string RspCode, string Message, Order? Order)> ProcessCallbackAsync(
        IReadOnlyDictionary<string, string> parameters);
    // Dựng bộ tham số callback có chữ ký cho trang mô phỏng nội bộ.
    Dictionary<string, string> BuildDemoCallbackParameters(Order order, bool success);
}

// Tích hợp VNPay theo tài liệu sandbox chính thức (phiên bản 2.1.0, HMAC SHA512):
// tham số sắp xếp tăng dần theo tên, mã hóa URL, nối bằng dấu &, ký HMAC SHA512
// bằng HashSecret. Số tiền gửi sang nhân 100. IPN trả JSON RspCode/Message:
// 00 thành công, 01 không tìm thấy đơn, 02 đơn đã được xác nhận trước đó,
// 04 sai số tiền, 97 sai chữ ký, 99 lỗi khác.
public class VnPayService : IVnPayService
{
    private readonly AppDbContext _db;
    private readonly VnPayOptions _options;
    // Khóa của chế độ mô phỏng nội bộ sinh ngẫu nhiên mỗi lần khởi động,
    // không phải khóa VNPay và không ghi cứng trong mã nguồn.
    private static readonly string DemoHashSecret =
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private const string DemoTmnCode = "HUTECHDEMO";

    public VnPayService(AppDbContext db, IOptions<VnPayOptions> options)
    {
        _db = db;
        _options = options.Value;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_options.TmnCode) && !string.IsNullOrWhiteSpace(_options.HashSecret);
    public bool IsDemoMode => !IsConfigured;
    public string TmnCode => IsConfigured ? _options.TmnCode!.Trim() : DemoTmnCode;
    private string HashSecret => IsConfigured ? _options.HashSecret!.Trim() : DemoHashSecret;

    // Chuỗi dữ liệu ký: các tham số vnp_* (trừ vnp_SecureHash, vnp_SecureHashType)
    // sắp xếp theo tên, mã hóa URL từng cặp khóa=giá trị rồi nối bằng dấu &.
    public static string BuildSignData(IEnumerable<KeyValuePair<string, string>> parameters)
        => string.Join("&", parameters
            .Where(p => p.Key.StartsWith("vnp_", StringComparison.Ordinal)
                && p.Key != "vnp_SecureHash" && p.Key != "vnp_SecureHashType"
                && !string.IsNullOrEmpty(p.Value))
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => $"{WebUtility.UrlEncode(p.Key)}={WebUtility.UrlEncode(p.Value)}"));

    public static string Sign(IEnumerable<KeyValuePair<string, string>> parameters, string hashSecret)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(hashSecret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(BuildSignData(parameters)));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public bool VerifySignature(IReadOnlyDictionary<string, string> parameters)
    {
        if (!parameters.TryGetValue("vnp_SecureHash", out var received)
            || string.IsNullOrWhiteSpace(received))
            return false;
        var expected = Sign(parameters, HashSecret);
        // So sánh hằng thời gian để tránh lộ thông tin qua thời gian xử lý.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected.ToLowerInvariant()),
            Encoding.UTF8.GetBytes(received.Trim().ToLowerInvariant()));
    }

    public async Task<string> CreatePaymentUrlAsync(Order order, string ipAddress, string returnUrl)
    {
        // Mã tham chiếu duy nhất cho mỗi lần thanh toán để thanh toán lại không trùng
        // mã giao dịch trong ngày theo quy định của VNPay.
        var txnRef = $"{order.Code}-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        order.PaymentTxnRef = txnRef;
        await _db.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(_options.ReturnUrl))
            returnUrl = _options.ReturnUrl.Trim();
        var nowVn = DateTime.UtcNow.AddHours(7); // VNPay dùng giờ GMT+7
        var parameters = new Dictionary<string, string>
        {
            ["vnp_Version"] = "2.1.0",
            ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = TmnCode,
            ["vnp_Amount"] = ((long)Math.Round(order.Total * 100)).ToString(),
            ["vnp_CreateDate"] = nowVn.ToString("yyyyMMddHHmmss"),
            ["vnp_ExpireDate"] = nowVn.AddMinutes(15).ToString("yyyyMMddHHmmss"),
            ["vnp_CurrCode"] = "VND",
            ["vnp_IpAddr"] = string.IsNullOrWhiteSpace(ipAddress) ? "127.0.0.1" : ipAddress,
            ["vnp_Locale"] = "vn",
            ["vnp_OrderInfo"] = $"Thanh toan don hang {order.Code}",
            ["vnp_OrderType"] = "other",
            ["vnp_ReturnUrl"] = returnUrl,
            ["vnp_TxnRef"] = txnRef
        };
        var query = BuildSignData(parameters);
        var secureHash = Sign(parameters, HashSecret);
        // Chưa có thông tin đối tác sandbox thì chuyển sang trang mô phỏng nội bộ
        // của chính website, vẫn ký đúng thuật toán để kiểm chứng luồng callback.
        var baseUrl = IsDemoMode ? "/thanh-toan/vnpay-demo" : _options.Url;
        return $"{baseUrl}?{query}&vnp_SecureHash={secureHash}";
    }

    public Dictionary<string, string> BuildDemoCallbackParameters(Order order, bool success)
    {
        var nowVn = DateTime.UtcNow.AddHours(7);
        var parameters = new Dictionary<string, string>
        {
            ["vnp_Amount"] = ((long)Math.Round(order.Total * 100)).ToString(),
            ["vnp_BankCode"] = "NCB",
            ["vnp_BankTranNo"] = "VNP" + Random.Shared.Next(10000000, 99999999),
            ["vnp_CardType"] = "ATM",
            ["vnp_OrderInfo"] = $"Thanh toan don hang {order.Code}",
            ["vnp_PayDate"] = nowVn.ToString("yyyyMMddHHmmss"),
            ["vnp_ResponseCode"] = success ? "00" : "24",
            ["vnp_TmnCode"] = TmnCode,
            ["vnp_TransactionNo"] = Random.Shared.Next(10000000, 99999999).ToString(),
            ["vnp_TransactionStatus"] = success ? "00" : "02",
            ["vnp_TxnRef"] = order.PaymentTxnRef ?? order.Code
        };
        parameters["vnp_SecureHash"] = Sign(parameters, HashSecret);
        return parameters;
    }

    public async Task<(string RspCode, string Message, Order? Order)> ProcessCallbackAsync(
        IReadOnlyDictionary<string, string> parameters)
    {
        // 1. Kiểm chữ ký trước mọi xử lý khác.
        if (!VerifySignature(parameters))
            return ("97", "Invalid signature", null);
        // 2. Mã website phải khớp cấu hình của cửa hàng.
        if (!parameters.TryGetValue("vnp_TmnCode", out var tmnCode) || tmnCode != TmnCode)
            return ("97", "Invalid signature", null);
        // 3. Tìm đơn theo mã tham chiếu giao dịch, dự phòng theo mã đơn.
        var txnRef = parameters.GetValueOrDefault("vnp_TxnRef") ?? "";
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.PaymentTxnRef == txnRef)
            ?? await _db.Orders.FirstOrDefaultAsync(o => o.Code == txnRef);
        if (order is null)
            return ("01", "Order not found", null);
        // Chỉ đơn chọn thanh toán VNPay mới được callback đổi trạng thái thanh toán,
        // tránh callback ký đúng nhưng áp nhầm cho đơn COD/VietQR.
        if (order.PaymentMethod != "VNPay")
            return ("01", "Order not found", null);
        // 4. Số tiền callback phải khớp tổng tiền của đơn (đã nhân 100).
        var expectedAmount = (long)Math.Round(order.Total * 100);
        if (!long.TryParse(parameters.GetValueOrDefault("vnp_Amount"), out var amount)
            || amount != expectedAmount)
            return ("04", "Invalid amount", order);
        // 5. Chống trùng: đơn đã thanh toán thì không cập nhật lại lần nữa.
        // IPN và Return cùng về cũng chỉ lần đầu tiên đổi trạng thái.
        if (order.PaymentStatus == PaymentStatus.Paid)
            return ("02", "Order already confirmed", order);
        if (order.Status == OrderStatus.Cancelled)
            return ("02", "Order already confirmed", order);

        var success = parameters.GetValueOrDefault("vnp_ResponseCode") == "00"
            && parameters.GetValueOrDefault("vnp_TransactionStatus") == "00";
        if (!success && order.PaymentStatus == PaymentStatus.Failed)
            return ("02", "Order already confirmed", order);

        if (success)
        {
            order.PaymentStatus = PaymentStatus.Paid;
            order.PaidAt = DateTime.UtcNow;
            order.PaymentTransactionNo = parameters.GetValueOrDefault("vnp_TransactionNo");
            order.PaymentBankCode = parameters.GetValueOrDefault("vnp_BankCode");
        }
        else
        {
            // Thanh toán thất bại: đơn giữ nguyên chờ xử lý, khách thanh toán lại được.
            order.PaymentStatus = PaymentStatus.Failed;
        }
        await _db.SaveChangesAsync();
        return ("00", "Confirm Success", order);
    }
}
