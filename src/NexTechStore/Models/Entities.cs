using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace NexTechStore.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)] public string FullName { get; set; } = "";
    [StringLength(300)] public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(120)] public string Slug { get; set; } = "";
    [StringLength(300)] public string ImageUrl { get; set; } = "";
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public List<Category> Children { get; set; } = new();
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public List<Product> Products { get; set; } = new();
}

public class Brand
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(120)] public string Slug { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Sku { get; set; } = "";
    [Required, StringLength(200)] public string Name { get; set; } = "";
    [Required, StringLength(220)] public string Slug { get; set; } = "";
    [StringLength(500)] public string ShortDescription { get; set; } = "";
    public string Description { get; set; } = "";
    [Range(0, 1000000000)] public decimal Price { get; set; }
    [Range(0, 1000000000)] public decimal? SalePrice { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
    [StringLength(300)] public string ImageUrl { get; set; } = "/images/products/placeholder.svg";
    public int BrandId { get; set; } public Brand? Brand { get; set; }
    public int CategoryId { get; set; } public Category? Category { get; set; }
    public int? GiftProductId { get; set; } public Product? GiftProduct { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsNew { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Review> Reviews { get; set; } = new();
    [NotMapped] public decimal EffectivePrice => SalePrice is > 0 && SalePrice < Price ? SalePrice.Value : Price;
    [NotMapped] public int DiscountPercent => Price > 0 && EffectivePrice < Price ? (int)Math.Round((1 - EffectivePrice / Price) * 100) : 0;
}

public class Banner
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [StringLength(300)] public string Subtitle { get; set; } = "";
    [StringLength(300)] public string ImageUrl { get; set; } = "";
    [StringLength(300)] public string LinkUrl { get; set; } = "/san-pham";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Article
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [Required, StringLength(220)] public string Slug { get; set; } = "";
    [StringLength(500)] public string Summary { get; set; } = "";
    public string Content { get; set; } = "";
    [StringLength(300)] public string ImageUrl { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum DiscountType { Percent = 1, Amount = 2 }

public class Voucher
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Code { get; set; } = "";
    public DiscountType DiscountType { get; set; } = DiscountType.Percent;
    [Range(0, 1000000000)] public decimal Value { get; set; }
    public decimal MinOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime StartAt { get; set; } = DateTime.UtcNow;
    public DateTime EndAt { get; set; } = DateTime.UtcNow.AddMonths(1);
    public int UsageLimit { get; set; } = 100;
    public int UsedCount { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Combo
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = "";
    [Required, StringLength(220)] public string Slug { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    [StringLength(300)] public string ImageUrl { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<ComboItem> Items { get; set; } = new();
    // Tổng giá lẻ các thành phần và số combo tối đa còn đủ tồn kho.
    [NotMapped] public decimal ComponentsTotal => Items.Sum(i => (i.Product?.EffectivePrice ?? 0) * i.Quantity);
    [NotMapped] public int AvailableQuantity => Items.Count == 0 ? 0
        : Items.Min(i => i.Quantity <= 0 ? 0 : (i.Product?.Stock ?? 0) / i.Quantity);
}

public class ComboItem
{
    public int Id { get; set; }
    public int ComboId { get; set; } public Combo? Combo { get; set; }
    public int ProductId { get; set; } public Product? Product { get; set; }
    public int Quantity { get; set; } = 1;
}

public enum OrderStatus { Pending = 1, Processing = 2, Shipping = 3, Completed = 4, Cancelled = 5 }

// Trạng thái thanh toán tách khỏi trạng thái giao hàng của đơn.
// COD và VietQR ghi nhận ở mức Chưa thanh toán cho tới khi quản trị xác nhận thủ công;
// VNPay chuyển sang Đã thanh toán chỉ khi callback (IPN/Return) hợp lệ chữ ký và số tiền.
public enum PaymentStatus { Unpaid = 0, Paid = 1, Failed = 2 }

public class Order
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string Code { get; set; } = "";
    public string? UserId { get; set; }
    [Required, StringLength(100)] public string CustomerName { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, StringLength(20)] public string Phone { get; set; } = "";
    [Required, StringLength(300)] public string Address { get; set; } = "";
    [StringLength(500)] public string? Note { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Total { get; set; }
    [StringLength(50)] public string? VoucherCode { get; set; }
    [StringLength(50)] public string PaymentMethod { get; set; } = "COD";
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public DateTime? PaidAt { get; set; }
    // Mã tham chiếu giao dịch gửi sang VNPay (vnp_TxnRef) của lần thanh toán gần nhất,
    // mã giao dịch tại VNPay (vnp_TransactionNo) và mã ngân hàng khi thanh toán thành công.
    [StringLength(120)] public string? PaymentTxnRef { get; set; }
    [StringLength(50)] public string? PaymentTransactionNo { get; set; }
    [StringLength(30)] public string? PaymentBankCode { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<OrderDetail> Details { get; set; } = new();
    [NotMapped] public string StatusText => Status switch
    {
        OrderStatus.Pending => "Chờ xác nhận",
        OrderStatus.Processing => "Đang xử lý",
        OrderStatus.Shipping => "Đang giao hàng",
        OrderStatus.Completed => "Hoàn thành",
        OrderStatus.Cancelled => "Đã hủy",
        _ => "Không xác định"
    };
    [NotMapped] public string PaymentStatusText => PaymentStatus switch
    {
        PaymentStatus.Paid => "Đã thanh toán",
        PaymentStatus.Failed => "Thanh toán thất bại",
        _ => "Chưa thanh toán"
    };
}

public class OrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; } public Order? Order { get; set; }
    // Dòng sản phẩm lẻ có ProductId; dòng combo có ComboId và danh sách thành phần bên dưới.
    public int? ProductId { get; set; } public Product? Product { get; set; }
    public int? ComboId { get; set; } public Combo? Combo { get; set; }
    [StringLength(200)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    // Dòng quà tặng kèm: UnitPrice = 0, vẫn trừ tồn kho khi đặt và hoàn khi hủy đơn.
    public bool IsGift { get; set; }
    public List<OrderDetailComponent> Components { get; set; } = new();
    [NotMapped] public bool IsCombo => ComboId is not null;
}

// Thành phần của một dòng combo trong đơn, chụp lại tại thời điểm đặt hàng.
// Quantity là tổng số chiếc của thành phần trong dòng đơn (số lượng mỗi combo nhân số combo).
// Nhờ bảng này, hủy đơn hoàn tồn kho đúng kể cả khi combo bị sửa sau đó.
public class OrderDetailComponent
{
    public int Id { get; set; }
    public int OrderDetailId { get; set; } public OrderDetail? OrderDetail { get; set; }
    public int ProductId { get; set; } public Product? Product { get; set; }
    [StringLength(200)] public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; } public Product? Product { get; set; }
    public string? UserId { get; set; }
    [StringLength(100)] public string UserName { get; set; } = "";
    [Range(1, 5)] public int Rating { get; set; } = 5;
    [StringLength(1000)] public string Comment { get; set; } = "";
    public bool IsApproved { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ContactMessage
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [StringLength(20)] public string? Phone { get; set; }
    [Required, StringLength(2000)] public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class NewsletterSubscriber
{
    public int Id { get; set; }
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class VisitLog
{
    public int Id { get; set; }
    [StringLength(300)] public string Path { get; set; } = "";
    public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
}

// Nhật ký email: hệ thống chỉ ghi nhật ký, không gửi email thật theo phạm vi đồ án.
public class EmailLog
{
    public int Id { get; set; }
    [StringLength(150)] public string To { get; set; } = "";
    [StringLength(300)] public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
