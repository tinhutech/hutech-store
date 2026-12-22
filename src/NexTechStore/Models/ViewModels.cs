using System.ComponentModel.DataAnnotations;
using NexTechStore.Services;

namespace NexTechStore.Models;

public class HomeViewModel
{
    public List<Banner> Banners { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    // Số sản phẩm đang kinh doanh của từng danh mục gốc (gồm danh mục con), khóa là Id danh mục gốc.
    public Dictionary<int, int> CategoryCounts { get; set; } = new();
    public List<Brand> Brands { get; set; } = new();
    public List<Product> Featured { get; set; } = new();
    public List<Product> Newest { get; set; } = new();
    public List<Product> BestSellers { get; set; } = new();
    public List<Combo> Combos { get; set; } = new();
    public List<Article> Articles { get; set; } = new();
}

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Brand> Brands { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public int Total { get; set; }
    public bool HasMore => Page * PageSize < Total;
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
    [Display(Name = "Họ tên người nhận")] public string CustomerName { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email chưa đúng định dạng")]
    [Display(Name = "Email")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại"), Phone(ErrorMessage = "Số điện thoại chưa đúng định dạng")]
    [Display(Name = "Số điện thoại")] public string Phone { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng"), StringLength(300)]
    [Display(Name = "Địa chỉ giao hàng")] public string Address { get; set; } = "";
    [StringLength(500), Display(Name = "Ghi chú")] public string? Note { get; set; }
    [Display(Name = "Mã giảm giá")] public string? VoucherCode { get; set; }
    [Display(Name = "Phương thức thanh toán")] public string PaymentMethod { get; set; } = "COD";
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email chưa đúng định dạng")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu"), DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
    [Display(Name = "Họ tên")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email chưa đúng định dạng")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu"), DataType(DataType.Password), StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    [Display(Name = "Mật khẩu")] public string Password { get; set; } = "";
    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Mật khẩu nhập lại chưa khớp")]
    [Display(Name = "Nhập lại mật khẩu")] public string ConfirmPassword { get; set; } = "";
}

public class ContactViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
    [Display(Name = "Họ tên")] public string Name { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email chưa đúng định dạng")]
    public string Email { get; set; } = "";
    [Phone(ErrorMessage = "Số điện thoại chưa đúng định dạng"), Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập nội dung"), StringLength(2000)]
    [Display(Name = "Nội dung")] public string Message { get; set; } = "";
}

public class ReviewViewModel
{
    public int ProductId { get; set; }
    [Range(1, 5, ErrorMessage = "Vui lòng chọn từ 1 đến 5 sao")] public int Rating { get; set; } = 5;
    [Required(ErrorMessage = "Vui lòng nhập nhận xét"), StringLength(1000)]
    public string Comment { get; set; } = "";
}

public class AdminDashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int OrdersToday { get; set; }
    public int PendingOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int VisitsToday { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
    public List<string> RevenueLabels { get; set; } = new();
    public List<decimal> RevenueValues { get; set; } = new();
}

// Một gợi ý mua kèm: FromOrders = true khi suy ra từ đơn hàng thật,
// false khi dự phòng bằng sản phẩm cùng loại vì dữ liệu đơn chưa đủ.
public class RecommendationItem
{
    public Product Product { get; set; } = new();
    public bool FromOrders { get; set; }
    public int CoPurchaseOrders { get; set; }
}

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();
    public List<RecommendationItem> Recommendations { get; set; } = new();
}

// Form quản trị combo: chọn sản phẩm thành phần kèm số lượng trong một combo.
public class ComboFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tên combo"), StringLength(200)]
    [Display(Name = "Tên combo")] public string Name { get; set; } = "";
    [StringLength(220)]
    [Display(Name = "Đường dẫn rút gọn (slug, để trống để tự tạo)")] public string? Slug { get; set; }
    [Display(Name = "Mô tả")] public string Description { get; set; } = "";
    [Range(1, 1000000000, ErrorMessage = "Giá combo phải lớn hơn 0")]
    [Display(Name = "Giá combo (đồng)")] public decimal Price { get; set; }
    [StringLength(300)]
    [Display(Name = "Đường dẫn ảnh")] public string ImageUrl { get; set; } = "";
    [Display(Name = "Hiển thị ở mặt tiền")] public bool IsActive { get; set; } = true;
    public List<ComboItemForm> Items { get; set; } = new();
}

public class ComboItemForm
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal EffectivePrice { get; set; }
    public int Stock { get; set; }
    public bool Selected { get; set; }
    [Range(1, 100, ErrorMessage = "Số lượng mỗi thành phần từ 1 đến 100")]
    public int Quantity { get; set; } = 1;
}

// Form quản trị người dùng: tạo mới, sửa họ tên/email/vai trò.
public class AdminUserFormViewModel
{
    public string? Id { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
    [Display(Name = "Họ tên")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email chưa đúng định dạng")]
    [Display(Name = "Email")] public string Email { get; set; } = "";
    [StringLength(20)]
    [Display(Name = "Điện thoại")] public string? PhoneNumber { get; set; }
    [Required(ErrorMessage = "Vui lòng chọn vai trò")]
    [Display(Name = "Vai trò")] public string Role { get; set; } = "Customer";
    // Chỉ dùng khi tạo tài khoản mới.
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu ban đầu")] public string? Password { get; set; }
}

// Kết quả hiển thị ở trang Return của VNPay (hoặc mô phỏng nội bộ).
public class VnPayReturnViewModel
{
    public bool SignatureValid { get; set; }
    public bool Success { get; set; }
    public bool IsDemoMode { get; set; }
    public string RspCode { get; set; } = "";
    public string Message { get; set; } = "";
    public Order? Order { get; set; }
}
