using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NexTechStore.Models;
using NexTechStore.Services;

namespace NexTechStore.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly IEmailService _email;
    public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IEmailService email)
    { _users = users; _signIn = signIn; _email = email; }

    [Route("dang-nhap")]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, Route("dang-nhap"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await _signIn.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            var lockedUser = result.IsLockedOut ? await _users.FindByEmailAsync(model.Email) : null;
            var lockedByAdmin = lockedUser?.LockoutEnd is not null
                && lockedUser.LockoutEnd > DateTimeOffset.UtcNow.AddDays(1);
            ModelState.AddModelError("", lockedByAdmin
                ? "Tài khoản đã bị quản trị viên khóa. Vui lòng liên hệ cửa hàng để được hỗ trợ."
                : result.IsLockedOut
                    ? "Tài khoản tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau."
                    : "Email hoặc mật khẩu chưa đúng.");
            return View(model);
        }
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);
        var user = await _users.FindByEmailAsync(model.Email);
        if (user is not null && (await _users.IsInRoleAsync(user, "Admin") || await _users.IsInRoleAsync(user, "Staff")))
            return Redirect("/Admin");
        return RedirectToAction("Index", "Home");
    }

    [Route("dang-ky")] public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, Route("dang-ky"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FullName = model.FullName };
        var result = await _users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", IdentityErrorText(error));
            return View(model);
        }
        await _users.AddToRoleAsync(user, "Customer");
        await _email.LogAsync(model.Email, "Chào mừng bạn đến Hutech Store",
            $"Xin chào {model.FullName}, tài khoản của bạn đã được tạo thành công.");
        await _signIn.SignInAsync(user, isPersistent: false);
        TempData["Success"] = "Đăng ký tài khoản thành công.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize, Route("tai-khoan")]
    public async Task<IActionResult> Profile()
    {
        var user = await _users.GetUserAsync(User);
        return user is null ? NotFound() : View(user);
    }

    [Authorize, HttpPost, Route("tai-khoan"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(string fullName, string? phoneNumber, string? address)
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return NotFound();
        fullName = (fullName ?? "").Trim();
        if (fullName.Length == 0 || fullName.Length > 100
            || (phoneNumber?.Length ?? 0) > 20 || (address?.Length ?? 0) > 300)
        {
            TempData["Error"] = "Thông tin chưa hợp lệ: họ tên bắt buộc, tối đa 100 ký tự; điện thoại tối đa 20 ký tự; địa chỉ tối đa 300 ký tự.";
            return RedirectToAction(nameof(Profile));
        }
        user.FullName = fullName;
        user.PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
        user.Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
        var updateResult = await _users.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            TempData["Error"] = "Không cập nhật được thông tin tài khoản, vui lòng thử lại.";
            return RedirectToAction(nameof(Profile));
        }
        TempData["Success"] = "Đã cập nhật thông tin tài khoản.";
        return RedirectToAction(nameof(Profile));
    }

    [Route("quen-mat-khau")] public IActionResult ForgotPassword() => View();

    [HttpPost, Route("quen-mat-khau"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(string email)
    {
        var user = await _users.FindByEmailAsync(email ?? "");
        if (user is not null)
        {
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(ResetPassword), "Account", new { email, token }, Request.Scheme);
            await _email.LogAsync(email!, "Đặt lại mật khẩu Hutech Store",
                $"Liên kết đặt lại mật khẩu (ghi nhật ký demo, chưa gửi email thật): {link}");
        }
        TempData["Success"] = "Nếu email tồn tại, hệ thống đã tạo yêu cầu đặt lại mật khẩu. Hệ thống ghi nhật ký, không gửi email thật theo phạm vi đồ án.";
        return RedirectToAction(nameof(ForgotPassword));
    }

    [Route("dat-lai-mat-khau")]
    public IActionResult ResetPassword(string email, string token)
    { ViewBag.Email = email; ViewBag.Token = token; return View(); }

    [HttpPost, Route("dat-lai-mat-khau"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string email, string token, string password)
    {
        var user = await _users.FindByEmailAsync(email);
        if (user is null) { TempData["Error"] = "Không tìm thấy tài khoản."; return RedirectToAction(nameof(Login)); }
        var result = await _users.ResetPasswordAsync(user, token, password);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Đã đặt lại mật khẩu, vui lòng đăng nhập." : "Liên kết đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.";
        return RedirectToAction(nameof(Login));
    }

    // Dịch lỗi Identity thường gặp sang tiếng Việt cho người dùng.
    internal static string IdentityErrorText(IdentityError error) => error.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Email này đã được đăng ký. Vui lòng đăng nhập hoặc dùng email khác.",
        "InvalidEmail" => "Email chưa đúng định dạng.",
        "PasswordTooShort" => "Mật khẩu tối thiểu 6 ký tự.",
        "PasswordRequiresDigit" => "Mật khẩu cần có ít nhất một chữ số.",
        "PasswordRequiresUpper" => "Mật khẩu cần có ít nhất một chữ hoa.",
        "PasswordRequiresLower" => "Mật khẩu cần có ít nhất một chữ thường.",
        "PasswordRequiresNonAlphanumeric" => "Mật khẩu cần có ít nhất một ký tự đặc biệt.",
        _ => "Thông tin chưa hợp lệ, vui lòng kiểm tra lại."
    };
}
