<div align="center">

# 🛒 HUTECH STORE

**Website bán điện thoại, laptop và phụ kiện, xây dựng bằng ASP.NET Core MVC cho đồ án môn Thực hành thiết kế Web.**

![Status](https://img.shields.io/badge/tr%E1%BA%A1ng%20th%C3%A1i-ho%C3%A0n%20th%C3%A0nh-brightgreen)
![License](https://img.shields.io/badge/license-MIT-blue)

[💻 Mã nguồn GitHub](https://github.com/tinhutech/hutech-store) · [📷 Ảnh chụp giao diện](screenshots-final/README-anh.md) · [🖼 Nguồn ảnh](CREDITS.md)

![Trang chủ Hutech Store](screenshots-final/01-trang-chu-desktop.png)

</div>

> **Đề tài:** Thiết kế website bán hàng thiết bị công nghệ · **Đồ án môn:** Thực hành thiết kế Web · **Giảng viên:** [chưa điền] · **Lớp:** [chưa điền] · **Học kỳ:** [chưa điền]

Sản phẩm, giá và đơn hàng là dữ liệu mẫu nạp sẵn để chạy thử. Ảnh sản phẩm lấy từ Pexels và Wikimedia Commons. Một số ảnh chỉ cùng loại, chưa đúng model. Nguồn từng ảnh ghi trong [CREDITS.md](CREDITS.md). Chữ HUTECH STORE trên giao diện được dựng riêng cho đồ án.

Tên project trong code vẫn là `NexTechStore`, đặt từ đầu đồ án. Đổi tên ở giai đoạn cuối dễ vỡ migration nên tên kỹ thuật được giữ nguyên. Tên hiển thị trên web là Hutech Store. Tài khoản demo còn đuôi `@nextech.local`.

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

MVC, Entity Framework, Identity, Ajax và API được học từng phần riêng trên lớp. Phần khó nằm ở bước ghép các kỹ thuật lại thành một website hoàn chỉnh. Khách cần mua được hàng. Kho cần trừ đúng số lượng. Phía quản trị cần sửa được dữ liệu.

Đồ án không kèm khảo sát người dùng. Chức năng bám chương trình môn học và bảng chức năng của đề tài website bán hàng.

## 💡 Giải pháp

Hutech Store là website bán hàng có đủ hai phía. Khách xem sản phẩm, bỏ giỏ và đặt hàng. Nhân viên và quản trị viên đăng nhập trang quản trị để thêm sản phẩm, xử lý đơn và xem báo cáo. Các phần dễ sai như tính tiền, combo và quà tặng kèm có test tự động kiểm tra.

| Trước đây | Với Hutech Store |
|---|---|
| Học từng kỹ thuật rời nhau | Ghép lại thành một website chạy được |
| Sản phẩm viết cứng trong HTML | Sản phẩm nằm trong database, quản trị sửa được |
| Sửa xong kiểm tra bằng tay | Có 26 test xUnit chạy lại để kiểm tra |
| Ảnh tự vẽ, nhìn chưa giống thật | Ảnh thật lấy từ nguồn mở, có ghi nguồn |

## ✨ Tính năng

| Tính năng | Mô tả | Trạng thái |
|---|---|---|
| Trang chủ và danh mục | Banner, danh mục có ảnh kèm số sản phẩm, sản phẩm nổi bật, bán chạy, hàng mới, combo, thương hiệu, bài viết | ✅ |
| Danh sách và chi tiết sản phẩm | Lọc theo danh mục, thương hiệu, khoảng giá; sắp xếp; gõ tìm kiếm có gợi ý; bấm tải thêm không cần tải lại trang | ✅ |
| Giỏ hàng | Thêm, sửa số lượng, xóa ngay trên trang. Mua quá số lượng trong kho thì website chặn lại | ✅ |
| Quà tặng kèm | Mua sản phẩm chính được tặng 1 món. Quà hiện trong giỏ với giá 0đ và vẫn trừ kho. Quà hết hàng thì không thêm được sản phẩm chính | ✅ |
| Combo | Xem combo, thêm vào giỏ hoặc mua ngay. Kho kiểm tra từng món trong combo. Hủy đơn thì kho được trả lại | ✅ |
| Gợi ý mua kèm | Lấy từ các đơn đã đặt trước đó. Chưa đủ dữ liệu thì gợi ý sản phẩm cùng loại, trên web có ghi rõ | ✅ |
| Voucher và thanh toán | Nhập mã giảm giá, kiểm tra ngay khi gõ. Thanh toán COD hoặc chuyển khoản VietQR. Đơn từ 500.000đ sau giảm giá được miễn phí ship | ✅ |
| Thanh toán VNPay | Code ký và kiểm tra kết quả đã viết theo tài liệu sandbox. Chưa có TmnCode và HashSecret nên website chạy trang mô phỏng, trên trang có ghi rõ | 🚧 |
| Tài khoản khách hàng | Đăng ký, đăng nhập, quên mật khẩu, sửa thông tin, xem lịch sử đơn | ✅ |
| Đánh giá sản phẩm | Đăng nhập rồi chấm sao, viết nhận xét. Gửi xong, đánh giá hiện luôn | ✅ |
| Kiểm duyệt bình luận | Chưa làm. Đánh giá không qua bước duyệt | ⛔ |
| Chat trực tuyến trong website | Chưa làm. Khách gửi tin qua biểu mẫu liên hệ; nút Facebook/Zalo chỉ để chia sẻ trang | ⛔ |
| Bài viết, liên hệ, bản đồ | Góc công nghệ, giới thiệu, chính sách, form liên hệ, bản đồ Google Maps, đăng ký nhận email khuyến mãi, chia sẻ Facebook/Zalo, sitemap.xml | ✅ |
| Quản trị dữ liệu | Trang tổng quan có số liệu và biểu đồ doanh thu 7 ngày. Thêm, sửa, xóa danh mục, thương hiệu, sản phẩm, banner, bài viết, voucher, combo. Tải ảnh lên được, chỉ nhận JPG/PNG/WebP tối đa 3 MB | ✅ |
| Quản trị đơn hàng và người dùng | Tìm và lọc đơn, xem chi tiết, đổi trạng thái, hủy đơn trả lại kho. Quản trị viên khóa tài khoản và cấp lại mật khẩu tạm được | ✅ |
| Báo cáo | Doanh thu và sản phẩm bán chạy theo khoảng ngày, danh sách hàng sắp hết | ✅ |
| RESTful API và Swagger | API cho gợi ý tìm kiếm, tải thêm sản phẩm, kiểm tra voucher. Mở `/swagger` để xem | ✅ |
| Gửi email thật | Chưa nối SMTP. Email chỉ ghi vào bảng EmailLogs để xem lại | ⛔ |
| Đối soát VietQR tự động | Chưa làm. Chuyển khoản xong vẫn xác nhận bằng tay | 🚧 |
| Giao diện điện thoại | Xem được ở 1440px, 820px và 390px. Trên điện thoại, bộ lọc thu lại thành nút bấm mở ra | ✅ |

## 🛠 Công nghệ và kiến trúc

| Phần | Công nghệ | Lý do chọn |
|---|---|---|
| Giao diện | Razor View, Layout, Partial View, View Component, Bootstrap 5.3.3, CSS tự viết tông navy/đỏ/trắng | Bám nội dung chương trình môn học |
| Tương tác | jQuery 3.7.1 và Ajax | Bám phần jQuery/Ajax trong chương trình |
| Xử lý | ASP.NET Core MVC trên .NET 10, Dependency Injection | Tách nghiệp vụ ra khỏi controller, dễ sửa |
| Dữ liệu | Entity Framework Core 10 Code First, LINQ, Migrations. Mặc định SQLite, đổi sang SQL Server bằng cấu hình | Chạy thử ngay, không cần cài SQL Server |
| Tài khoản | ASP.NET Core Identity trên .NET 10, 3 vai trò Admin/Staff/Customer | Có sẵn đăng nhập và phân quyền |
| API | RESTful API cho Ajax, kèm Swagger (Swashbuckle 10.3.1) | Bám bài API trong chương trình |
| Kiểm thử | xUnit, 26 test | Chạy lại nhanh sau mỗi lần sửa code |

```mermaid
flowchart LR
    U[Khách hàng / Quản trị] --> V[Razor View + jQuery Ajax]
    V --> C[Controller MVC và RESTful API]
    C --> S[Dịch vụ: sản phẩm, giỏ hàng, đơn hàng, VNPay, tải ảnh]
    S --> D[(EF Core - SQLite hoặc SQL Server)]
    C --> I[ASP.NET Core Identity]
```

Thư mục chính:

```text
HutechStore (thư mục mã nguồn)
  Chay-HutechStore.bat      File chạy nhanh trên Windows
  NexTechStore.sln          Solution (tên kỹ thuật giữ nguyên)
  CREDITS.md                Nguồn từng ảnh
  LICENSE                   Giấy phép MIT
  screenshots-final/        20 ảnh chụp giao diện
  src/NexTechStore/
    Areas/Admin/            Trang quản trị
    Controllers/            Controller mặt tiền, VNPay, API
    Data/                   DbContext, dữ liệu mẫu, Migrations
    Models/                 Entity và ViewModel
    Services/               ProductService, CartService, OrderService,
                            VnPayService, EmailService, ImageUploadService
    ViewComponents/         Menu danh mục
    Views/                  Razor View mặt tiền
    wwwroot/                CSS, JavaScript, ảnh
  tests/NexTechStore.Tests/ Test xUnit
```

Lần chạy đầu, website tự nạp dữ liệu mẫu: 13 danh mục, 8 thương hiệu, 24 sản phẩm, 3 banner, 4 bài viết, 3 mã voucher (WELCOME10, TECH200K, FREESHIP50), 2 combo, 6 đánh giá, 12 đơn hàng mẫu và 3 tài khoản demo. Galaxy A55 tặng ốp lưng. iPhone 15 tặng kính cường lực. Mã đơn mẫu dạng `HTDEMO001`, SKU dạng `HT-P001`.

Ảnh trong web gồm 24 ảnh sản phẩm, 3 banner, 5 ảnh danh mục, 4 ảnh bài viết, 2 ảnh combo, ảnh trang giới thiệu và ảnh trang liên hệ. Hầu hết ảnh lấy từ Pexels. Ảnh kính cường lực lấy từ Wikimedia Commons. Nguồn từng file ghi trong [CREDITS.md](CREDITS.md).

Migration có 4 bản: `InitialCreate`, `ComboOrderComponents`, `FinalPaymentAndGiftOrderLines` và `CategoryImageUrl`. Chạy SQLite thì migration tự áp dụng.

## ⚙️ Cài đặt

**Yêu cầu:** .NET 10 SDK. Không cần Visual Studio. Không cần SQL Server. Trên Windows, file chạy nhanh tự cài SDK bằng winget nếu máy chưa có. Lần chạy đầu cần có mạng để tải SDK (nếu máy chưa có) và các gói thư viện. Tải xong, các lần chạy sau dùng gói đã lưu trên máy.

Chạy trên Windows, cách dễ nhất:

1. Giải nén vào thư mục ngắn, không dấu, ví dụ `C:\HutechStore`.
2. Nhấp đúp `Chay-HutechStore.bat` ở thư mục gốc, cạnh file `NexTechStore.sln`.
3. Chờ một chút, trình duyệt tự mở `http://localhost:5000`. Lần đầu hơi lâu vì phải tải gói, biên dịch và tạo database.
4. Muốn tắt web thì bấm Ctrl+C trong cửa sổ đen.

Chạy bằng dòng lệnh từ gói mã nguồn đã giải nén: mở terminal trong thư mục gốc của mã nguồn, nơi có file `NexTechStore.sln`, rồi chạy:

```bash
dotnet run --project src/NexTechStore --urls http://localhost:5000
```

Hoặc lấy mã nguồn từ GitHub:

```bash
git clone https://github.com/tinhutech/hutech-store.git
cd hutech-store
dotnet run --project src/NexTechStore --urls http://localhost:5000
```

Mở `http://localhost:5000`. Trang API ở `/swagger`. Chạy test bằng `dotnet test`.

**Cổng 5000 đang bận:** tắt chương trình đang dùng cổng này rồi chạy lại. Cách khác là đổi cổng trong lệnh chạy, ví dụ `--urls http://localhost:5001`, rồi mở `http://localhost:5001`. File chạy nhanh trên Windows cũng báo rõ khi cổng 5000 đang bận.

**Máy đã chạy bản cũ, muốn nạp lại dữ liệu mẫu:** dữ liệu mẫu chỉ nạp khi database chưa có sản phẩm nào. Chạy bản mới trên database cũ thì dữ liệu cũ vẫn còn. Muốn làm lại từ đầu thì tắt web, xóa file `nextechstore.db` trong `src/NexTechStore` rồi chạy lại. Nếu còn hai file `nextechstore.db-wal` và `nextechstore.db-shm` thì xóa luôn cả hai file đó.

**Đổi sang SQL Server:** cách này cần máy đã có SQL Server LocalDB hoặc SQL Server. Mở `src/NexTechStore/appsettings.json`, đổi `"Database": { "Provider": "SqlServer" }`. Chuỗi kết nối nằm ở `ConnectionStrings:SqlServer` trong cùng file, mặc định trỏ tới `(localdb)\MSSQLLocalDB`. Máy dùng tên máy chủ khác thì sửa chuỗi kết nối cho đúng. Chạy lần đầu, website tự tạo bảng và nạp dữ liệu mẫu trên database mới. Muốn có migration riêng cho SQL Server thì cài công cụ EF Core trước, rồi mới tạo migration:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreateSqlServer --project src/NexTechStore --output-dir Data/MigrationsSqlServer
```

**Cấu hình VNPay:** điền vào mục `VnPay` trong `appsettings.json` hoặc biến môi trường `VnPay__TmnCode`, `VnPay__HashSecret`, `VnPay__Url`, `VnPay__ReturnUrl`. Không ghi khóa thật vào code rồi đẩy lên GitHub. TmnCode và HashSecret hiện để trống nên website chạy trang mô phỏng. Điền thông tin sandbox vào thì website chuyển sang cổng sandbox thật. Lưu ý: VNPay không gọi IPN vào `localhost` được. Muốn thử IPN phải có địa chỉ public chạy HTTPS.

**Máy chỉ có Visual Studio cũ:** code tránh dùng API chỉ có ở .NET 10 nên hạ xuống .NET 8 được. Đổi `net10.0` thành `net8.0` trong hai file `.csproj`. Hạ gói EF Core và Identity xuống bản 8.x. Hạ Swashbuckle xuống bản chạy với .NET 8. Sửa `Microsoft.OpenApi.OpenApiInfo` trong `Program.cs` thành `Microsoft.OpenApi.Models.OpenApiInfo`. Xóa `global.json`. Hạ `xunit.v3` trong project test. Xóa `bin`, `obj` và database demo rồi build lại. Cách này chỉ để dự phòng. .NET 8 hết hỗ trợ từ tháng 11/2026.

**Đóng gói bản phát hành:**

```powershell
dotnet publish src/NexTechStore -c Release -o publish
```

Vào thư mục `publish`, chạy `dotnet NexTechStore.dll --urls http://localhost:5000` rồi mở `http://localhost:5000`. Database SQLite được tạo ngay trong thư mục `publish`. Cấu hình chuỗi kết nối và VNPay qua biến môi trường.

## 📖 Hướng dẫn sử dụng

**Phía khách hàng:**

1. Vào trang chủ xem banner và danh mục, hoặc bấm Sản phẩm để lọc theo danh mục, thương hiệu, giá. Gõ vào ô tìm kiếm sẽ có gợi ý hiện ra.
2. Bấm Thêm vào giỏ ở thẻ sản phẩm hoặc trang chi tiết. Sản phẩm có quà tặng thì quà hiện luôn trong giỏ. Combo thêm ở trang Combo.
3. Vào giỏ kiểm tra số lượng. Sang thanh toán, điền thông tin, nhập thử mã `WELCOME10`, chọn COD, VietQR hoặc VNPay rồi đặt hàng.
4. Đăng nhập tài khoản khách demo để xem lại các đơn đã đặt.

**Phía quản trị:** đăng nhập tài khoản nhân viên hoặc quản trị viên để vào trang quản trị. Nhân viên thêm và sửa được dữ liệu, nhưng không xóa được và không vào được trang quản lý người dùng. Hai quyền đó chỉ quản trị viên có. Ảnh có thể dán đường dẫn hoặc tải file từ máy lên.

Tài khoản demo:

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@nextech.local | Admin@123 |
| Nhân viên | staff@nextech.local | Staff@123 |
| Khách hàng | customer@nextech.local | Customer@123 |

### Ảnh chụp từng chức năng

20 ảnh chụp từ website chạy thật ở 1440px, 820px và 390px. Danh sách đầy đủ nằm trong [screenshots-final/README-anh.md](screenshots-final/README-anh.md).

#### Trang chủ (1440px)

![Trang chủ Hutech Store](screenshots-final/01-trang-chu-desktop.png)

Banner, danh mục có ảnh kèm số sản phẩm, sản phẩm nổi bật.

#### Danh sách và lọc sản phẩm (1440px)

![Danh sách sản phẩm lọc theo danh mục](screenshots-final/02-danh-sach-loc-san-pham.png)

Đang lọc danh mục Điện thoại, sắp xếp giá tăng dần.

#### Chi tiết sản phẩm: quà tặng kèm và gợi ý mua cùng (1440px)

![Chi tiết sản phẩm Galaxy A55](screenshots-final/03-chi-tiet-san-pham-qua-tang-goi-y.png)

Galaxy A55 tặng ốp lưng. Phía dưới có đánh giá và gợi ý mua kèm.

#### Danh sách combo (1440px)

![Danh sách combo tiết kiệm](screenshots-final/04-danh-sach-combo.png)

Combo ghi rõ gồm món gì, giá combo và số tiền tiết kiệm.

#### Giỏ hàng: quà tặng kèm và combo (1440px)

![Giỏ hàng có quà tặng và combo](screenshots-final/05-gio-hang-qua-tang-combo.png)

Quà hiện thành dòng 0đ. Combo hiện kèm các món bên trong.

#### Thanh toán: voucher và chọn VNPay (1440px)

![Trang thanh toán áp mã WELCOME10](screenshots-final/06-thanh-toan-voucher-vnpay.png)

Mã WELCOME10 giảm 300.000đ. Đang chọn thanh toán VNPay.

#### Cổng VNPay mô phỏng nội bộ (1440px)

![Cổng thanh toán VNPay mô phỏng](screenshots-final/07-cong-vnpay-mo-phong.png)

Trang mô phỏng phục vụ chạy thử luồng thanh toán. Trên trang ghi rõ chưa nối VNPay thật.

#### Đăng nhập (1440px)

![Trang đăng nhập](screenshots-final/08-dang-nhap.png)

Đăng nhập bằng một trong ba tài khoản demo ở trên.

#### Lịch sử đơn hàng của khách (1440px)

![Lịch sử đơn hàng](screenshots-final/09-lich-su-don-hang-khach.png)

Xem lại đơn đã đặt, trạng thái giao hàng và thanh toán.

#### Bài viết Góc công nghệ (1440px)

![Danh sách bài viết](screenshots-final/10-bai-viet-goc-cong-nghe.png)

Danh sách bài viết kèm ảnh và ngày đăng.

#### Liên hệ và ảnh cửa hàng (1440px)

![Trang liên hệ](screenshots-final/11-lien-he-ban-do.png)

Form liên hệ. Phía dưới là bản đồ và nút chỉ đường.

#### Quản trị tổng quan (1440px)

![Quản trị tổng quan](screenshots-final/12-quan-tri-tong-quan.png)

Số liệu chung, biểu đồ doanh thu 7 ngày, đơn gần nhất.

#### Quản trị sản phẩm (1440px)

![Quản trị sản phẩm](screenshots-final/13-quan-tri-san-pham.png)

Tìm theo tên hoặc SKU. Xem tồn kho và quà tặng kèm của từng sản phẩm.

#### Quản trị combo (1440px)

![Quản trị combo](screenshots-final/14-quan-tri-combo.png)

Giá combo so với mua lẻ. Số combo còn đủ hàng.

#### Quản trị đơn hàng (1440px)

![Quản trị đơn hàng](screenshots-final/15-quan-tri-don-hang.png)

Lọc đơn theo trạng thái. Trạng thái thanh toán để riêng với trạng thái giao hàng.

#### Quản trị người dùng (1440px)

![Quản trị người dùng](screenshots-final/16-quan-tri-nguoi-dung.png)

Khóa tài khoản và cấp lại mật khẩu tạm ở trang này.

#### Báo cáo quản trị (1440px)

![Báo cáo thống kê](screenshots-final/17-bao-cao-quan-tri.png)

Doanh thu trong kỳ, sản phẩm bán chạy, hàng sắp hết.

#### Trang chủ điện thoại (390px)

![Trang chủ trên điện thoại](screenshots-final/18-trang-chu-dien-thoai-390.png)

Trên điện thoại, banner xếp dọc. Ô tìm kiếm nằm ngang hết chiều rộng.

#### Lọc sản phẩm trên điện thoại (390px)

![Bộ lọc sản phẩm trên điện thoại](screenshots-final/19-loc-san-pham-dien-thoai-390.png)

Bộ lọc thu lại. Bấm nút mới mở ra cho đỡ chật.

#### Quản trị trên máy tính bảng (820px)

![Quản trị tổng quan trên máy tính bảng](screenshots-final/20-quan-tri-may-tinh-bang-820.png)

Menu quản trị chuyển thành hàng cuộn ngang.

## ✅ Kiểm thử và kết quả

```powershell
dotnet build
dotnet test
```

| Trường hợp thử | Kết quả mong đợi | Kết quả thực tế |
|---|---|---|
| Build toàn bộ solution | Không cảnh báo, không lỗi | Đạt |
| Chạy 26 test xUnit: tính giá, giỏ hàng, combo, quà tặng, voucher sai, lọc theo giá khuyến mãi, callback VNPay gửi nhầm cho đơn COD | Tất cả test đều qua | Qua hết 26/26 |
| Chạy web với database mới, mở trang chủ, sản phẩm, chi tiết, combo, bài viết, giới thiệu, liên hệ | Trang mở được, ảnh hiện đủ | Đạt. Chưa đăng nhập mà vào trang quản trị thì bị chuyển về trang đăng nhập |
| Mở thẳng file ảnh sản phẩm, banner, danh mục, bài viết, combo, favicon, ảnh chia sẻ | Ảnh tải được | Đạt |
| Đặt hàng chọn VNPay, nhập mã WELCOME10 | Tạo đơn rồi chuyển sang trang mô phỏng | Đạt |
| Quản trị tạo danh mục, tải ảnh lên, rồi xóa danh mục | Ảnh lưu vào thư mục uploads. Xóa danh mục thì ảnh cũng bị xóa theo | Đạt |
| Xem web ở 1440px, 820px, 390px | Không tràn ngang, ảnh không méo | Đạt, xem 20 ảnh chụp ở trên |
| Kiểm tra trên website đang chạy | Luồng mua hàng, quản trị và phân quyền chạy đúng | Đạt 98 lượt kiểm tra; cài sạch ở thư mục trống, trang chủ mở được sau khoảng 35 giây trên máy kiểm tra |

Kết quả trên đến từ test tự động và kiểm tra trực tiếp trên website chạy thử. Chưa có người dùng thật dùng thử.

Phần chưa làm được ghi rõ tại đây. VNPay chưa nối sandbox thật vì thiếu TmnCode và HashSecret. Email chỉ ghi nhật ký vào bảng EmailLogs, không gửi đi. Đánh giá không có bước kiểm duyệt bình luận. VietQR chưa tự đối soát. Trang đặt hàng thành công mở bằng mã đơn, chưa bắt đăng nhập. Vận hành thật cần kiểm tra đúng chủ đơn mới cho xem. Mỗi sản phẩm gắn được một loại quà. Quà chỉ áp dụng khi mua lẻ. Bản đồ ở trang liên hệ cần có mạng mới tải được.

## 🧗 Khó khăn và bài học

| Khó khăn | Cách xử lý | Bài học |
|---|---|---|
| Combo và quà tặng làm kho dễ trừ sai, nhất là khi hủy đơn | Lúc đặt hàng, các món trong combo và dòng quà được lưu luôn vào đơn. Hủy đơn thì kho cộng lại theo đúng dữ liệu đã lưu | Đơn hàng cần lưu đủ thông tin tại thời điểm đặt, không tính lại từ dữ liệu hiện tại |
| VNPay ký sai một chỗ là cổng thanh toán trả lỗi. Callback còn có thể gửi nhầm sang đơn COD | Ký HMAC SHA512 theo tài liệu. Nhận kết quả về thì kiểm tra chữ ký, số tiền và trạng thái xử lý của đơn. Chưa có khóa thì chạy trang mô phỏng và ghi rõ | Phần tiền bạc cần kiểm tra ở server. Chưa nối thật thì ghi rõ chưa nối thật |
| Ảnh tự vẽ nhìn chưa giống thật. Lấy ảnh trên mạng thì lo bản quyền | Lấy ảnh từ Pexels và Wikimedia Commons. Ghi nguồn từng file vào CREDITS.md | Dùng ảnh của người khác thì cần biết ảnh lấy ở đâu, dùng theo giấy phép nào |
| Máy đã chạy bản cũ thì dữ liệu mẫu mới không tự nạp | Ghi cách xóa database cũ trong mục Cài đặt | Chỗ nào dễ gây rối khi chạy thử thì viết sẵn trong README |
| Trang quản trị nhiều bảng, mở trên điện thoại dễ tràn ngang | Menu chuyển thành hàng cuộn ngang. Bảng cho cuộn ngang trong khung | Trang quản trị cũng cần xem thử ở màn hình nhỏ, không chỉ trang bán hàng |

**Sử dụng AI:** AI hỗ trợ viết code và tài liệu trong quá trình làm đồ án. Kết quả được kiểm tra bằng 26 test tự động và chạy thử trực tiếp trên website.

## 🗺 Hướng phát triển

- [x] Bản cơ bản: bán hàng, giỏ hàng, combo, quà tặng, voucher, quản trị, báo cáo
- [ ] Nối VNPay sandbox thật khi có TmnCode và HashSecret
- [ ] Gửi email thật qua SMTP
- [ ] Duyệt đánh giá trước khi hiện lên web
- [ ] Tự đối soát chuyển khoản VietQR
- [ ] Bắt đăng nhập mới xem được trang đặt hàng thành công
- [ ] Thay ảnh cùng loại bằng ảnh đúng model

## 👥 Thành viên

| Số thành viên | Thông tin cá nhân | Vai trò | Đóng góp |
|---|---|---|---|
| 01 thành viên | Không ghi trong README công khai | Thực hiện toàn bộ đồ án | Thiết kế giao diện, xây dựng website, kiểm thử, viết báo cáo và chuẩn bị thuyết trình |

## 📚 Tham khảo

- Tài liệu ASP.NET Core: https://learn.microsoft.com/aspnet/core/
- Tài liệu Entity Framework Core: https://learn.microsoft.com/ef/core/
- Tài liệu VNPay sandbox 2.1.0: https://sandbox.vnpayment.vn/
- Giấy phép ảnh Pexels: https://www.pexels.com/license/
- Wikimedia Commons: https://commons.wikimedia.org/
- Bootstrap 5.3.3: https://getbootstrap.com/docs/5.3/
- jQuery 3.7.1: https://api.jquery.com/

## 📄 Giấy phép

Code dùng giấy phép MIT, xem file [LICENSE](LICENSE). Ảnh trong `wwwroot/images` theo giấy phép của từng nguồn, ghi trong [CREDITS.md](CREDITS.md).
