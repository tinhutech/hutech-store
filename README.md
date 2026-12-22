<div align="center">

# 🛒 HUTECH STORE

**Website bán thiết bị điện tử hư cấu giúp thực hành trọn luồng thương mại điện tử — xem sản phẩm, giỏ hàng, thanh toán và quản trị — bằng ASP.NET Core MVC.**

![Status](https://img.shields.io/badge/tr%E1%BA%A1ng%20th%C3%A1i-ho%C3%A0n%20th%C3%A0nh-brightgreen)
![License](https://img.shields.io/badge/license-MIT-blue)

[💻 Mã nguồn GitHub](https://github.com/tinhutech/hutech-store) · [📷 Ảnh chụp giao diện](screenshots-final/README-anh.md) · [🖼 Nguồn và giấy phép ảnh](CREDITS.md)

![Ảnh giao diện chính Hutech Store](screenshots-final/01-trang-chu-desktop.png)

</div>

> **Đồ án môn:** Lập trình web · **Giảng viên và lớp:** thông tin nằm trong báo cáo nộp kèm đồ án · **Học kỳ:** —

Hutech Store là cửa hàng hư cấu: toàn bộ sản phẩm, giá, đơn hàng và thông tin liên hệ trong hệ thống là dữ liệu mẫu phục vụ học tập, không phải hoạt động thương mại thật. Ảnh sản phẩm là ảnh minh họa cùng loại lấy từ nguồn mở, không nhất thiết đúng model; nguồn và giấy phép từng ảnh ghi trong [CREDITS.md](CREDITS.md). Wordmark "HUTECH STORE" trên giao diện là chữ tự dựng cho đồ án, không phải logo chính thức của trường.

Tên project, namespace và assembly kỹ thuật vẫn giữ là `NexTechStore` để không phá vỡ mã nguồn và migration đã có; tên hiển thị cho người dùng ở mọi nơi là Hutech Store. Tài khoản demo hệ thống giữ nguyên đuôi `@nextech.local`.

## 📑 Mục lục
- [Vấn đề](#-vấn-đề)
- [Giải pháp](#-giải-pháp)
- [Tính năng](#-tính-năng)
- [Công nghệ và kiến trúc](#-công-nghệ-và-kiến-trúc)
- [Cài đặt](#-cài-đặt)
- [Hướng dẫn sử dụng](#-hướng-dẫn-sử-dụng)
- [Kiểm thử và kết quả](#-kiểm-thử-và-kết-quả)
- [Khó khăn và bài học](#-khó-khăn-và-bài-học)
- [Hướng phát triển](#-hướng-phát-triển)
- [Thành viên](#-thành-viên)
- [Tham khảo](#-tham-khảo)
- [Giấy phép](#-giấy-phép)

## 😣 Vấn đề

Khi học Lập trình web, các kỹ thuật như MVC, Entity Framework, Identity, Ajax và RESTful API thường được học từng phần riêng lẻ. Đến lúc làm đồ án, khó nhất là ghép chúng thành một website chạy được trọn luồng: khách xem và mua hàng, hệ thống trừ tồn kho đúng, quản trị viên quản lý được dữ liệu phía sau. Đồ án này không khảo sát người dùng thật; yêu cầu chức năng lấy từ chương trình môn Lập trình web và bảng chức năng của đề tài website buôn bán.

## 💡 Giải pháp

Hutech Store dựng một cửa hàng điện tử hoàn chỉnh theo đúng chương trình môn học: mặt tiền cho khách hàng, khu vực quản trị cho nhân viên và quản trị viên, dữ liệu thật trong cơ sở dữ liệu và kiểm thử tự động cho các luồng dễ sai nhất như giỏ hàng, combo, quà tặng kèm và thanh toán.

| Trước đây | Với Hutech Store |
|---|---|
| Học từng kỹ thuật MVC, EF Core, Identity, Ajax rời rạc | Một website chạy thật ghép đủ các kỹ thuật theo chương trình môn |
| Dữ liệu sản phẩm viết cứng trong HTML | Dữ liệu trong cơ sở dữ liệu, quản trị thêm/sửa/xóa và tải ảnh lên được |
| Kiểm tra chức năng bằng cách bấm thử thủ công | 26 test tự động bằng xUnit cho giá, giỏ hàng, combo, quà tặng và VNPay |
| Ảnh minh họa tự vẽ, không rõ nguồn | Ảnh minh họa cùng loại từ nguồn mở, ghi rõ nguồn và giấy phép trong CREDITS.md |

## ✨ Tính năng

| Tính năng | Mô tả | Trạng thái |
|---|---|---|
| Trang chủ và danh mục | Banner, thẻ danh mục có ảnh thật kèm số sản phẩm, sản phẩm nổi bật/bán chạy/mới, combo, thương hiệu, bài viết | ✅ |
| Danh sách và chi tiết sản phẩm | Menu danh mục cha con, lọc theo danh mục/thương hiệu/khoảng giá, sắp xếp, tìm kiếm có gợi ý khi gõ, tải thêm bằng Ajax qua RESTful API | ✅ |
| Giỏ hàng Ajax | Thêm, sửa số lượng (chặn vượt tồn kho), xóa; giá và quà tặng được máy chủ làm mới theo dữ liệu hiện tại | ✅ |
| Quà tặng kèm | Mỗi sản phẩm chính tặng 1 quà; quà trừ tồn kho khi đặt, hoàn lại khi hủy, hiện thành dòng giá 0 trong đơn; quà hết hàng thì không thêm được sản phẩm chính | ✅ |
| Combo tiết kiệm | Danh sách và chi tiết combo, thêm vào giỏ/mua ngay, kiểm tra tồn kho từng thành phần, hủy đơn hoàn tồn kho từng thành phần | ✅ |
| Gợi ý thường mua cùng nhau | Suy ra từ các đơn không bị hủy ở chi tiết sản phẩm và giỏ hàng; dữ liệu chưa đủ thì dự phòng gợi ý cùng loại và ghi rõ trên giao diện | ✅ |
| Voucher và thanh toán | Mã giảm theo phần trăm/số tiền kiểm tra bằng Ajax; COD và chuyển khoản VietQR ghi nhận phương thức; miễn phí vận chuyển từ 500.000đ sau giảm giá | ✅ |
| Thanh toán VNPay | Đủ luồng ký HMAC SHA512, IPN và Return theo tài liệu sandbox 2.1.0, nhưng chưa nối sandbox thật vì thiếu TmnCode/HashSecret nên đang chạy cổng mô phỏng nội bộ ghi rõ trên trang | 🚧 |
| Tài khoản khách hàng | Đăng ký, đăng nhập, quên mật khẩu, cập nhật thông tin, lịch sử đơn kèm trạng thái đơn và trạng thái thanh toán | ✅ |
| Đánh giá sản phẩm | Đánh giá sao và nhận xét bằng tài khoản hệ thống, hiển thị ngay sau khi gửi | ✅ |
| Kiểm duyệt bình luận | Ngoài phạm vi đồ án, hệ thống không có hàng chờ duyệt đánh giá | ⛔ |
| Bài viết, liên hệ, bản đồ | Góc công nghệ và bài liên quan, giới thiệu, chính sách, liên hệ lưu vào hệ thống, Google Maps nhúng và nút chỉ đường, đăng ký email khuyến mãi, chia sẻ Facebook/Zalo, sitemap.xml | ✅ |
| Quản trị dữ liệu | Tổng quan số liệu thật và biểu đồ doanh thu 7 ngày; quản lý danh mục (kèm ảnh), thương hiệu, sản phẩm, banner, bài viết, voucher, combo và quà tặng kèm; tải ảnh JPG/PNG/WebP tối đa 3 MB có kiểm tra chữ ký file | ✅ |
| Quản trị đơn hàng và người dùng | Lọc/tìm đơn, chi tiết dạng hóa đơn, cập nhật trạng thái, hủy đơn hoàn tồn kho; quản lý người dùng theo vai trò, khóa tài khoản, đặt lại mật khẩu tạm (chỉ quản trị viên) | ✅ |
| Báo cáo | Doanh thu và sản phẩm bán chạy theo khoảng ngày (giờ Việt Nam), danh sách tồn kho thấp | ✅ |
| RESTful API và Swagger | API gợi ý tìm kiếm, tải thêm sản phẩm, kiểm tra voucher; tài liệu API tại `/swagger` | ✅ |
| Gửi email thật | Ngoài phạm vi đồ án; hệ thống ghi nhật ký email vào bảng EmailLogs để kiểm chứng luồng thông báo, không cấu hình SMTP | ⛔ |
| Đối soát VietQR tự động | Chưa làm; VietQR chỉ ghi nhận phương thức, cửa hàng xác nhận thủ công ngoài hệ thống | 🚧 |
| Giao diện đáp ứng | Dùng được ở 1440px, 820px và 390px; bộ lọc trên điện thoại thu thành khối gập mở | ✅ |

## 🛠 Công nghệ và kiến trúc

| Phần | Công nghệ | Lý do chọn |
|---|---|---|
| Giao diện | Razor View, Layout, Partial View, View Component, Bootstrap 5.3, CSS tự viết hệ navy/đỏ/trắng | Đúng chương trình môn học, không phụ thuộc thư viện giao diện ngoài |
| Tương tác | jQuery và Ajax | Chương trình môn dạy jQuery/Ajax; không dùng HTMX và SignalR |
| Xử lý | ASP.NET Core MVC trên .NET 10 LTS, Dependency Injection | Khung MVC của môn học, tách dịch vụ nghiệp vụ khỏi controller |
| Dữ liệu | Entity Framework Core Code First, LINQ, Migrations; SQLite mặc định, SQL Server (LocalDB) chuyển bằng cấu hình | Chạy demo ngay không cần cài thêm, vẫn đổi được sang SQL Server |
| Tài khoản | ASP.NET Core Identity, vai trò Admin/Staff/Customer | Phân quyền sẵn của ASP.NET Core, khóa tài khoản và đặt lại mật khẩu |
| API | RESTful API phục vụ Ajax, tài liệu Swagger | Đúng phần API trong chương trình, kiểm chứng được bằng trang Swagger |
| Kiểm thử | xUnit, 26 test | Kiểm chứng tự động các luồng giá, giỏ, combo, quà tặng, VNPay |

```mermaid
flowchart LR
    U[Khách hàng / Quản trị] --> V[Razor View + jQuery Ajax]
    V --> C[Controller MVC và RESTful API]
    C --> S[Dịch vụ nghiệp vụ: sản phẩm, giỏ hàng, đơn hàng, VNPay, tải ảnh]
    S --> D[(EF Core - SQLite hoặc SQL Server)]
    C --> I[ASP.NET Core Identity]
```

Cấu trúc thư mục:

```text
HutechStore (thư mục mã nguồn)
  Chay-HutechStore.bat      File chạy nhanh trên Windows
  NexTechStore.sln          Solution (tên kỹ thuật giữ nguyên)
  CREDITS.md                Nguồn và giấy phép từng ảnh minh họa
  LICENSE                   Giấy phép MIT của mã nguồn
  screenshots-final/        20 ảnh chụp giao diện từng chức năng
  src/NexTechStore/
    Areas/Admin/            Khu vực quản trị
    Controllers/            Controller mặt tiền, thanh toán VNPay, RESTful API
    Data/                   DbContext, dữ liệu mẫu, Migrations
    Models/                 Entity và ViewModel
    Services/               ProductService, CartService, OrderService,
                            VnPayService, EmailService, ImageUploadService
    ViewComponents/         Menu danh mục cha con
    Views/                  Razor View mặt tiền
    wwwroot/                CSS, JavaScript, thư viện, ảnh minh họa
  tests/NexTechStore.Tests/ Kiểm thử xUnit
```

Dữ liệu mẫu nạp ở lần chạy đầu: 13 danh mục (5 danh mục cha có ảnh, 8 danh mục con), 8 thương hiệu, 24 sản phẩm, 3 banner, 4 bài viết, 3 mã voucher (WELCOME10, TECH200K, FREESHIP50), 2 combo (mỗi combo 3 thành phần), 6 đánh giá, 12 đơn hàng mẫu và 3 tài khoản demo. Hai sản phẩm có quà tặng kèm sẵn: Galaxy A55 tặng ốp lưng chống sốc, iPhone 15 tặng kính cường lực. Mã đơn mẫu có dạng `HTDEMO001`, mã SKU có dạng `HT-P001`.

Hình ảnh: 24 ảnh sản phẩm, 3 banner, 5 ảnh danh mục, 4 ảnh bài viết, 2 ảnh combo và ảnh trang giới thiệu/liên hệ đều là ảnh minh họa cùng loại từ Pexels (một ảnh kính cường lực từ Wikimedia Commons, Public domain), ghi từng file trong [CREDITS.md](CREDITS.md). Ảnh chờ `placeholder.svg`, favicon và ảnh chia sẻ `og-image.jpg` tự tạo trong đồ án. Sản phẩm và giá vẫn là dữ liệu mẫu, ảnh không nhất thiết đúng model.

Migration gồm `InitialCreate`, `ComboOrderComponents`, `FinalPaymentAndGiftOrderLines` và `CategoryImageUrl` (thêm cột ảnh cho danh mục), tạo với nhà cung cấp SQLite và áp dụng tự động khi chạy SQLite.

## ⚙️ Cài đặt

**Yêu cầu:** .NET 10 SDK. Không cần Visual Studio, không cần SQL Server (mặc định dùng SQLite). Trên Windows, file chạy nhanh tự kiểm tra và cài .NET 10 SDK bằng winget nếu máy chưa có.

Cách chạy đơn giản nhất trên Windows:

1. Giải nén mã nguồn vào một thư mục ngắn, không dấu tiếng Việt, ví dụ `C:\HutechStore`. Tránh để trong thư mục có đường dẫn quá dài hoặc có dấu.
2. Nhấp đúp file `Chay-HutechStore.bat` ở thư mục gốc của mã nguồn (cạnh file `NexTechStore.sln`).
3. File này kiểm tra .NET 10 SDK, tự cài bằng winget nếu máy chưa có, khởi động website và tự mở trình duyệt tại `http://localhost:5000`. Lần chạy đầu hệ thống tự tạo cơ sở dữ liệu SQLite và nạp dữ liệu mẫu, có thể mất vài phút để tải gói và biên dịch.
4. Muốn dừng website, bấm Ctrl+C trong cửa sổ dòng lệnh.

Cách chạy bằng dòng lệnh (đã có .NET 10 SDK):

```bash
git clone https://github.com/tinhutech/hutech-store.git
cd hutech-store
dotnet run --project src/NexTechStore --urls http://localhost:5000
```

Sau đó mở `http://localhost:5000`. Trang tài liệu API ở đường dẫn `/swagger`. Kiểm thử tự động: `dotnet test`.

**Làm mới dữ liệu mẫu khi máy đã có cơ sở dữ liệu cũ:** dữ liệu mẫu chỉ nạp khi chưa có sản phẩm nào, nên máy đã chạy bản cũ sẽ giữ dữ liệu cũ (kể cả đường dẫn ảnh cũ). Muốn nạp lại từ đầu: dừng ứng dụng, xóa file `nextechstore.db` trong thư mục `src/NexTechStore`, rồi chạy lại. Migration mới vẫn áp dụng tự động lên cơ sở dữ liệu cũ, nhưng nội dung dữ liệu mẫu không tự cập nhật.

**Đổi sang SQL Server LocalDB:** mở `src/NexTechStore/appsettings.json` và đổi `"Database": { "Provider": "SqlServer" }`. Chuỗi kết nối SQL Server nằm ở khóa `ConnectionStrings:SqlServer` trong cùng file. Khi đổi nhà cung cấp cơ sở dữ liệu, dữ liệu mẫu được tạo lại từ đầu trên cơ sở dữ liệu mới. Với SQL Server, hệ thống tạo bảng trực tiếp từ Model khi chạy lần đầu; nếu muốn có migration riêng cho SQL Server, chạy lệnh sau sau khi đã đổi cấu hình sang SqlServer:

```powershell
dotnet ef migrations add InitialCreateSqlServer --project src/NexTechStore --output-dir Data/MigrationsSqlServer
```

**Cấu hình VNPay:** mục `VnPay` trong `src/NexTechStore/appsettings.json` hoặc biến môi trường `VnPay__TmnCode`, `VnPay__HashSecret`, `VnPay__Url`, `VnPay__ReturnUrl`. Không ghi khóa thật vào mã nguồn. Hiện hai thông tin TmnCode và HashSecret để trống nên hệ thống chạy cổng thanh toán mô phỏng nội bộ; điền thông tin sandbox thật vào thì hệ thống chuyển khách sang cổng sandbox của VNPay. Lưu ý IPN của VNPay không gọi vào được `localhost`, cần địa chỉ public có HTTPS để nhận IPN khi thử sandbox thật.

**Dự phòng khi máy chấm dùng Visual Studio cũ:** mã nguồn tránh dùng API chỉ có ở .NET 10. Nếu máy chỉ có Visual Studio cũ không hỗ trợ .NET 10, hạ phiên bản đích xuống .NET 8: đổi `net10.0` thành `net8.0` trong hai file `.csproj`; hạ các gói Entity Framework Core và Identity từ bản 10.x xuống bản 8.x mới nhất; hạ gói Swashbuckle.AspNetCore xuống bản hỗ trợ .NET 8 và đổi `Microsoft.OpenApi.OpenApiInfo` trong `Program.cs` thành `Microsoft.OpenApi.Models.OpenApiInfo`; xóa file `global.json` ở thư mục gốc và hạ gói `xunit.v3` trong project kiểm thử xuống bản hỗ trợ .NET 8; xóa thư mục `bin`, `obj` và file cơ sở dữ liệu demo rồi biên dịch lại. Chức năng giữ nguyên sau khi hạ phiên bản. Lưu ý .NET 8 đã hết hỗ trợ từ tháng 11/2026, đây chỉ là phương án dự phòng cho máy cũ.

**Đóng gói bản phát hành:**

```powershell
dotnet publish src/NexTechStore -c Release -o publish
```

Thư mục `publish` chạy được bằng `dotnet NexTechStore.dll` sau khi cấu hình chuỗi kết nối và thông tin VNPay qua biến môi trường hoặc `appsettings.json`. Không đưa khóa bí mật của cổng thanh toán và email vào mã nguồn.

## 📖 Hướng dẫn sử dụng

**Phía khách hàng:**

1. **Xem và tìm sản phẩm:** trang chủ có banner, thẻ danh mục kèm ảnh và số sản phẩm; vào Sản phẩm để lọc theo danh mục, thương hiệu, khoảng giá, sắp xếp, hoặc gõ tìm kiếm để nhận gợi ý.
2. **Thêm vào giỏ:** bấm Thêm vào giỏ ở thẻ sản phẩm hoặc trang chi tiết; sản phẩm có quà tặng kèm sẽ hiện quà trong giỏ. Combo thêm từ trang Combo.
3. **Thanh toán:** vào Giỏ hàng kiểm tra số lượng, sang Thanh toán nhập thông tin, áp mã voucher (thử `WELCOME10`), chọn COD, VietQR hoặc VNPay (mô phỏng nội bộ) rồi đặt hàng.
4. **Theo dõi đơn:** đăng nhập tài khoản khách demo để xem lịch sử đơn hàng, trạng thái đơn và trạng thái thanh toán.

**Phía quản trị:** đăng nhập tài khoản nhân viên hoặc quản trị viên, hệ thống chuyển vào trang quản trị. Nhân viên thêm và sửa được dữ liệu (gồm combo, quà tặng kèm và ảnh danh mục) nhưng không xóa được dữ liệu và không vào được trang quản lý người dùng; chỉ quản trị viên mới có hai quyền đó. Ảnh sản phẩm, banner, bài viết, combo và danh mục đều nhập đường dẫn bằng tay hoặc tải file từ máy lên được.

Tài khoản dùng thử (tài khoản giả, chỉ để demo):

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@nextech.local | Admin@123 |
| Nhân viên | staff@nextech.local | Staff@123 |
| Khách hàng | customer@nextech.local | Customer@123 |

### Ảnh chụp từng chức năng

20 ảnh chụp từ ứng dụng chạy thật với dữ liệu mẫu, ở ba kích thước 1440px, 820px và 390px. Danh sách chi tiết trong [screenshots-final/README-anh.md](screenshots-final/README-anh.md).

#### Trang chủ (1440px)

![Trang chủ Hutech Store](screenshots-final/01-trang-chu-desktop.png)

Banner chia đôi chữ và ảnh thật, thẻ danh mục có ảnh kèm số sản phẩm, sản phẩm nổi bật.

#### Danh sách và lọc sản phẩm (1440px)

![Danh sách sản phẩm lọc theo danh mục](screenshots-final/02-danh-sach-loc-san-pham.png)

Lọc theo danh mục Điện thoại, sắp xếp giá tăng dần; giá khuyến mãi đỏ, nhãn giảm giá góc vuông.

#### Chi tiết sản phẩm: quà tặng kèm và gợi ý mua cùng (1440px)

![Chi tiết sản phẩm Galaxy A55](screenshots-final/03-chi-tiet-san-pham-qua-tang-goi-y.png)

Quà tặng kèm ốp lưng, đánh giá của khách, gợi ý thường mua cùng nhau suy ra từ đơn hàng.

#### Danh sách combo (1440px)

![Danh sách combo tiết kiệm](screenshots-final/04-danh-sach-combo.png)

Combo kèm ảnh minh họa riêng, thành phần, giá combo, số tiền tiết kiệm và số combo còn đủ hàng.

#### Giỏ hàng: quà tặng kèm và combo (1440px)

![Giỏ hàng có quà tặng và combo](screenshots-final/05-gio-hang-qua-tang-combo.png)

Dòng sản phẩm lẻ kèm quà miễn phí, dòng combo kèm thành phần, gợi ý mua kèm dưới giỏ.

#### Thanh toán: voucher và chọn VNPay (1440px)

![Trang thanh toán áp mã WELCOME10](screenshots-final/06-thanh-toan-voucher-vnpay.png)

Áp mã WELCOME10 giảm 300.000đ, chọn thanh toán VNPay mô phỏng nội bộ.

#### Cổng VNPay mô phỏng nội bộ (1440px)

![Cổng thanh toán VNPay mô phỏng](screenshots-final/07-cong-vnpay-mo-phong.png)

Trang ghi rõ là mô phỏng nội bộ vì chưa cấu hình TmnCode và HashSecret của đối tác sandbox, không phải trang của VNPay.

#### Đăng nhập (1440px)

![Trang đăng nhập](screenshots-final/08-dang-nhap.png)

Đăng nhập bằng tài khoản demo khách, nhân viên hoặc quản trị viên.

#### Lịch sử đơn hàng của khách (1440px)

![Lịch sử đơn hàng](screenshots-final/09-lich-su-don-hang-khach.png)

Mã đơn, ngày đặt, sản phẩm, tổng tiền, trạng thái thanh toán và trạng thái đơn bằng tiếng Việt.

#### Bài viết Góc công nghệ (1440px)

![Danh sách bài viết](screenshots-final/10-bai-viet-goc-cong-nghe.png)

Bài viết công nghệ kèm ảnh minh họa, ngày đăng và tóm tắt.

#### Liên hệ và ảnh cửa hàng (1440px)

![Trang liên hệ](screenshots-final/11-lien-he-ban-do.png)

Biểu mẫu liên hệ và ảnh minh họa cửa hàng demo; bản đồ Google Maps nhúng và nút chỉ đường nằm ngay dưới ảnh.

#### Quản trị tổng quan (1440px)

![Quản trị tổng quan](screenshots-final/12-quan-tri-tong-quan.png)

Số liệu hệ thống, biểu đồ doanh thu 7 ngày và đơn hàng gần nhất.

#### Quản trị sản phẩm (1440px)

![Quản trị sản phẩm](screenshots-final/13-quan-tri-san-pham.png)

Ảnh thu nhỏ thật của từng sản phẩm, tìm kiếm theo tên hoặc SKU, cột quà tặng kèm, tồn kho và trạng thái hiển thị.

#### Quản trị combo (1440px)

![Quản trị combo](screenshots-final/14-quan-tri-combo.png)

Thành phần, giá combo so với giá lẻ cộng lại, số combo đủ hàng, ẩn/hiện và xóa.

#### Quản trị đơn hàng (1440px)

![Quản trị đơn hàng](screenshots-final/15-quan-tri-don-hang.png)

Tìm kiếm, lọc trạng thái, trạng thái thanh toán tách khỏi trạng thái giao hàng.

#### Quản trị người dùng (1440px)

![Quản trị người dùng](screenshots-final/16-quan-tri-nguoi-dung.png)

Vai trò Admin, Staff, Customer; khóa tài khoản và đặt lại mật khẩu tạm.

#### Báo cáo quản trị (1440px)

![Báo cáo thống kê](screenshots-final/17-bao-cao-quan-tri.png)

Doanh thu trong kỳ, sản phẩm bán chạy và tồn kho thấp.

#### Trang chủ điện thoại (390px)

![Trang chủ trên điện thoại](screenshots-final/18-trang-chu-dien-thoai-390.png)

Đầu trang thu gọn, tìm kiếm toàn chiều ngang, banner xếp dọc, không tràn ngang.

#### Lọc sản phẩm trên điện thoại (390px)

![Bộ lọc sản phẩm trên điện thoại](screenshots-final/19-loc-san-pham-dien-thoai-390.png)

Bộ lọc dạng khối gập mở bằng nút, trường nhập đủ lớn để chạm.

#### Quản trị trên máy tính bảng (820px)

![Quản trị tổng quan trên máy tính bảng](screenshots-final/20-quan-tri-may-tinh-bang-820.png)

Menu quản trị chuyển thành hàng cuộn ngang, thẻ số liệu hai cột.

## ✅ Kiểm thử và kết quả

```powershell
dotnet build
dotnet test
```

| Trường hợp thử | Kết quả mong đợi | Kết quả thực tế |
|---|---|---|
| Biên dịch toàn bộ solution | 0 cảnh báo, 0 lỗi | Đạt, 0 cảnh báo và 0 lỗi |
| Kiểm thử tự động xUnit (giá, giỏ hàng, combo, quà tặng, voucher sai bị từ chối, lọc giá theo giá hiệu lực, callback VNPay không áp cho đơn COD) | Toàn bộ test đạt | Đạt 26/26 test |
| Chạy ứng dụng với cơ sở dữ liệu mới, mở trang chủ, sản phẩm, chi tiết, combo, bài viết, giới thiệu, liên hệ | Các trang trả HTTP 200, ảnh minh họa hiển thị | Đạt; trang quản trị khi chưa đăng nhập chuyển về trang đăng nhập đúng phân quyền |
| Mở trực tiếp file ảnh sản phẩm, banner, danh mục, bài viết, combo, ảnh cửa hàng, favicon, ảnh chia sẻ | Trả HTTP 200 đúng loại nội dung | Đạt |
| Đặt hàng thanh toán VNPay mô phỏng kèm mã WELCOME10 | Tạo đơn, sang cổng mô phỏng ghi rõ chưa nối sandbox thật | Đạt |
| Quản trị tạo danh mục kèm tải ảnh từ máy lên, rồi xóa danh mục | Ảnh lưu vào thư mục uploads theo nhóm, danh sách hiện ảnh thu nhỏ, xóa danh mục thì ảnh tải lên bị xóa theo | Đạt |
| Xem giao diện ở 1440px, 820px và 390px | Không tràn ngang, ảnh không méo, không ô ảnh trống | Đạt qua 20 ảnh chụp trong `screenshots-final/` |

Chưa có phản hồi người dùng thật vì đây là đồ án học tập với dữ liệu mẫu; kết quả trên là kiểm chứng bằng test tự động và chạy thử ứng dụng thật.

Giới hạn thật còn lại: VNPay chưa nối sandbox thật vì thiếu TmnCode và HashSecret; email chỉ ghi nhật ký, không gửi thật; không kiểm duyệt bình luận; VietQR chưa đối soát tự động; trang đặt hàng thành công và thanh toán lại truy cập bằng mã đơn hàng, chưa yêu cầu đăng nhập (phù hợp phạm vi đồ án, triển khai thật cần thêm xác thực chủ đơn); quà tặng kèm áp dụng cho sản phẩm mua lẻ, mỗi sản phẩm chỉ gắn được một loại quà; bản đồ liên hệ là Google Maps nhúng, cần kết nối Internet để tải.

## 🧗 Khó khăn và bài học

| Khó khăn | Cách xử lý | Bài học |
|---|---|---|
| Combo và quà tặng kèm làm tồn kho dễ sai khi hủy đơn hoặc sửa combo sau khi đã có đơn | Đơn lưu dòng combo kèm thành phần chụp tại thời điểm đặt và dòng quà giá 0; hủy đơn hoàn tồn kho theo dữ liệu đã chụp | Dữ liệu lịch sử đơn phải tự chứa đủ thông tin, không suy lại từ dữ liệu hiện tại |
| Thanh toán VNPay cần chữ ký đúng và callback không được áp nhầm cho đơn COD | Ký HMAC SHA512 theo tài liệu sandbox, IPN và Return đều kiểm chữ ký, mã website, số tiền và chống trùng; thiếu khóa thì chạy cổng mô phỏng ghi rõ | Luồng tiền phải kiểm chứng ở máy chủ và trạng thái mô phỏng phải nói rõ, không giả vờ đã nối thật |
| Ảnh sản phẩm tự vẽ trông giả, còn ảnh thật trên mạng không rõ quyền dùng | Dùng ảnh minh họa cùng loại từ Pexels và Wikimedia Commons, ghi từng file vào CREDITS.md, ghi rõ ảnh không nhất thiết đúng model | Dùng ảnh của người khác thì phải truy được nguồn và giấy phép cho từng file |
| Máy đã có cơ sở dữ liệu cũ thì dữ liệu mẫu mới không tự nạp lại | Ghi rõ cách làm mới dữ liệu mẫu trong mục Cài đặt: xóa file cơ sở dữ liệu SQLite rồi chạy lại | Dữ liệu mẫu chỉ nạp một lần là hành vi cần tài liệu hóa, không để người chạy tự đoán |
| Quản trị nhiều bảng dữ liệu dễ tràn ngang trên máy tính bảng và điện thoại | Menu quản trị chuyển thành hàng cuộn ngang, bảng cuộn ngang trong khung, kiểm chứng bằng ảnh chụp 820px và 390px | Giao diện quản trị cũng cần kiểm tra ở kích thước nhỏ, không chỉ mặt tiền |

## 🗺 Hướng phát triển

- [x] Phiên bản cơ bản: mặt tiền, giỏ hàng, combo, quà tặng kèm, voucher, quản trị và báo cáo
- [ ] Nối VNPay sandbox thật khi có TmnCode và HashSecret, kiểm chứng IPN qua địa chỉ public có HTTPS
- [ ] Gửi email thật qua SMTP thay cho ghi nhật ký email
- [ ] Kiểm duyệt đánh giá trước khi hiển thị
- [ ] Đối soát tự động cho chuyển khoản VietQR
- [ ] Xác thực chủ đơn ở trang đặt hàng thành công và thanh toán lại
- [ ] Thay ảnh minh họa cùng loại bằng ảnh đúng model khi có quyền sử dụng ảnh sản phẩm thật

## 👥 Thành viên

| Họ tên | MSSV | Vai trò | Đóng góp |
|---|---|---|---|
| — | — | — | Thông tin thành viên nằm trong báo cáo nộp kèm đồ án |

## 📚 Tham khảo

- Tài liệu ASP.NET Core: https://learn.microsoft.com/aspnet/core/
- Tài liệu Entity Framework Core: https://learn.microsoft.com/ef/core/
- Tài liệu thanh toán VNPay sandbox, phiên bản 2.1.0 (cổng sandbox: https://sandbox.vnpayment.vn/)
- Giấy phép ảnh Pexels: https://www.pexels.com/license/
- Wikimedia Commons: https://commons.wikimedia.org/
- Bootstrap 5.3 và jQuery (thư viện giao diện và Ajax dùng trong project)

## 📄 Giấy phép

Mã nguồn phát hành theo giấy phép MIT, xem file [LICENSE](LICENSE). Ảnh minh họa trong `wwwroot/images` thuộc giấy phép riêng của từng nguồn (Pexels License, Public domain), ghi chi tiết trong [CREDITS.md](CREDITS.md); giấy phép MIT của mã nguồn không thay thế giấy phép của các ảnh đó.
