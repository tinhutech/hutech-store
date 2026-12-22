using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;

namespace NexTechStore.Controllers;

// Thanh toán VNPay: tạo URL ký HMAC SHA512, nhận IPN và Return, kiểm chữ ký,
// số tiền và chống trùng trước khi đổi trạng thái thanh toán của đơn.
// Khi chưa cấu hình TmnCode/HashSecret của đối tác sandbox, hệ thống chạy
// chế độ mô phỏng nội bộ: trang cổng thanh toán giả lập ngay trong website,
// vẫn ký và kiểm chứng callback đúng thuật toán, không gọi VNPay thật.
public class PaymentController : Controller
{
    private readonly AppDbContext _db;
    private readonly IVnPayService _vnPay;
    public PaymentController(AppDbContext db, IVnPayService vnPay) { _db = db; _vnPay = vnPay; }

    private Dictionary<string, string> QueryParameters()
        => Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());

    // Thanh toán lại một đơn VNPay chưa thanh toán thành công.
    [Route("thanh-toan/vnpay/{code}")]
    public async Task<IActionResult> PayAgain(string code)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Code == code);
        if (order is null) return NotFound();
        if (order.PaymentStatus == PaymentStatus.Paid)
        {
            TempData["Success"] = $"Đơn {order.Code} đã thanh toán.";
            return Redirect($"/dat-hang-thanh-cong/{order.Code}");
        }
        if (order.Status == OrderStatus.Cancelled || order.PaymentMethod != "VNPay")
        {
            TempData["Error"] = "Đơn hàng này không còn chờ thanh toán VNPay.";
            return Redirect($"/dat-hang-thanh-cong/{order.Code}");
        }
        var returnUrl = $"{Request.Scheme}://{Request.Host}/thanh-toan/vnpay-return";
        var paymentUrl = await _vnPay.CreatePaymentUrlAsync(
            order, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", returnUrl);
        return Redirect(paymentUrl);
    }

    // IPN: VNPay gọi từ máy chủ tới máy chủ. Đây là kênh chính để cập nhật
    // trạng thái thanh toán, trả JSON RspCode/Message theo tài liệu VNPay.
    [Route("thanh-toan/vnpay-ipn")]
    public async Task<IActionResult> Ipn()
    {
        var (rspCode, message, _) = await _vnPay.ProcessCallbackAsync(QueryParameters());
        return Content($"{{\"RspCode\":\"{rspCode}\",\"Message\":\"{message}\"}}", "application/json");
    }

    // Return: trình duyệt khách quay về sau thanh toán. Hệ thống vẫn kiểm chữ ký
    // và xử lý chống trùng như IPN, nên chạy trên localhost (IPN không gọi vào
    // được) vẫn hoàn tất được; khi triển khai thật, IPN là kênh quyết định.
    [Route("thanh-toan/vnpay-return")]
    public async Task<IActionResult> Return()
    {
        var parameters = QueryParameters();
        var signatureValid = _vnPay.VerifySignature(parameters);
        var (rspCode, message, order) = await _vnPay.ProcessCallbackAsync(parameters);
        return View(new VnPayReturnViewModel
        {
            SignatureValid = signatureValid,
            Success = order?.PaymentStatus == PaymentStatus.Paid,
            IsDemoMode = _vnPay.IsDemoMode,
            RspCode = rspCode,
            Message = message,
            Order = order
        });
    }

    // Trang cổng thanh toán mô phỏng nội bộ, chỉ hoạt động khi chưa cấu hình
    // thông tin đối tác VNPay sandbox. Kiểm chữ ký của yêu cầu thanh toán
    // giống cổng thật trước khi hiển thị.
    [Route("thanh-toan/vnpay-demo")]
    public async Task<IActionResult> Demo()
    {
        if (!_vnPay.IsDemoMode) return NotFound();
        var parameters = QueryParameters();
        var txnRef = parameters.GetValueOrDefault("vnp_TxnRef") ?? "";
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.PaymentTxnRef == txnRef);
        ViewBag.SignatureValid = _vnPay.VerifySignature(parameters);
        ViewBag.Amount = parameters.GetValueOrDefault("vnp_Amount");
        return View(order);
    }

    // Khách bấm thanh toán hoặc hủy trên trang mô phỏng: hệ thống dựng callback
    // có chữ ký, xử lý như IPN từ máy chủ VNPay, rồi chuyển trình duyệt về
    // trang Return kèm tham số đã ký giống luồng thật.
    [HttpPost, Route("thanh-toan/vnpay-demo/confirm"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DemoConfirm(string txnRef, bool success)
    {
        if (!_vnPay.IsDemoMode) return NotFound();
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.PaymentTxnRef == txnRef);
        if (order is null) return NotFound();
        var callback = _vnPay.BuildDemoCallbackParameters(order, success);
        await _vnPay.ProcessCallbackAsync(callback); // mô phỏng IPN máy chủ-tới-máy chủ
        var query = string.Join("&", callback.Select(p =>
            $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
        return Redirect($"/thanh-toan/vnpay-return?{query}");
    }
}
