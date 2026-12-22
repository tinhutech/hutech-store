using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Data;
using NexTechStore.Models;
using NexTechStore.Services;

var builder = WebApplication.CreateBuilder(args);

// Cơ sở dữ liệu: mặc định SQLite để chạy demo ngay; đổi Database:Provider
// thành SqlServer trong appsettings.json để dùng SQL Server LocalDB.
var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
    else
        options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/dang-nhap";
    options.AccessDeniedPath = "/dang-nhap";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

// Dependency Injection: dịch vụ nghiệp vụ tiêm vào Controller qua hàm khởi tạo.
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IImageUploadService, ImageUploadService>();
// Cấu hình VNPay từ appsettings mục VnPay hoặc biến môi trường VnPay__TmnCode,
// VnPay__HashSecret, VnPay__Url. Chưa cấu hình thì chạy mô phỏng nội bộ.
builder.Services.Configure<VnPayOptions>(builder.Configuration.GetSection("VnPay"));
builder.Services.AddScoped<IVnPayService, VnPayService>();
// Kiểm tra dấu bảo mật mỗi phút để khóa tài khoản, đổi vai trò, đặt lại mật khẩu
// có hiệu lực sớm với phiên đăng nhập đang mở.
builder.Services.Configure<Microsoft.AspNetCore.Identity.SecurityStampValidatorOptions>(
    options => options.ValidationInterval = TimeSpan.FromMinutes(1));
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Xuất tiếng Việt dạng UTF-8 thật trong HTML thay vì mã hóa thành thực thể số.
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(options =>
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(
        System.Text.Unicode.UnicodeRanges.All));
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Chỉ đưa RESTful API vào tài liệu Swagger, không quét các MVC Controller.
    options.DocInclusionPredicate((docName, api) =>
        api.RelativePath is not null && api.RelativePath.StartsWith("api/", StringComparison.OrdinalIgnoreCase));
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "NexTech Store API",
        Version = "v1",
        Description = "RESTful API phục vụ Ajax: gợi ý tìm kiếm, tải thêm sản phẩm, giỏ hàng và voucher."
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await SeedData.InitializeAsync(scope.ServiceProvider);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "NexTech Store API v1"));
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Ghi nhật ký lượt truy cập trang mặt tiền để dashboard có số liệu.
app.Use(async (context, next) =>
{
    await next();
    if (context.Request.Method == "GET" && context.Response.StatusCode == 200
        && context.Response.ContentType?.Contains("text/html") == true
        && !context.Request.Path.StartsWithSegments("/Admin"))
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.VisitLogs.Add(new VisitLog { Path = context.Request.Path.Value ?? "/" });
            await db.SaveChangesAsync();
        }
        catch { /* nhật ký truy cập không được làm hỏng trang */ }
    }
});

app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();

app.Run();
