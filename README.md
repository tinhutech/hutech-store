# NexTech Store — Đồ án Lập trình web (bản final)

Website bán thiết bị điện tử và phụ kiện công nghệ, xây dựng bằng ASP.NET Core MVC theo chương trình môn Lập trình web.


> NexTech Store là cửa hàng hư cấu. Toàn bộ sản phẩm, giá, đơn hàng và thông tin liên hệ trong hệ thống là dữ liệu mẫu phục vụ học tập, không phải hoạt động thương mại thật. Ảnh sản phẩm là ảnh minh họa tự tạo.

## Cách chạy đơn giản nhất trên Windows

Nhấp đúp file `Chay-NexTechStore.bat` ở thư mục gốc của project (cạnh file `NexTechStore.sln`). File này kiểm tra .NET 10 SDK, tự cài bằng winget nếu máy chưa có, khởi động website và tự mở trình duyệt tại `http://localhost:5000`. Lần chạy đầu hệ thống tự tạo cơ sở dữ liệu SQLite và nạp dữ liệu mẫu, có thể mất vài phút để tải gói và biên dịch. Muốn dừng website, bấm Ctrl+C trong cửa sổ dòng lệnh.

Cách khác:

1. Visual Studio bản hỗ trợ .NET 10, có workload ASP.NET and web development: mở `NexTechStore.sln`, đặt project `NexTechStore` làm project khởi động, bấm F5.
2. Dòng lệnh: cài .NET 10 SDK, mở terminal tại thư mục chứa `NexTechStore.sln` rồi chạy `dotnet run --project src/NexTechStore`, sau đó mở địa chỉ hiển thị trong terminal.

Trang tài liệu API ở đường dẫn `/swagger`. Kiểm thử tự động: `dotnet test` (22 test).

## Tài khoản demo

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@nextech.local | Admin@123 |
| Nhân viên | staff@nextech.local | Staff@123 |
| Khách hàng | customer@nextech.local | Customer@123 |

Nhân viên vào được trang quản trị, thêm và sửa dữ liệu (gồm combo và quà tặng kèm), nhưng không xóa được dữ liệu và không vào được trang quản lý người dùng. Chỉ quản trị viên mới có hai quyền đó.

## Công nghệ

- ASP.NET Core MVC trên .NET 10 LTS, Razor View, Layout, Partial View, View Component
- Entity Framework Core Code First, LINQ, Migrations
- SQL Server (LocalDB) hoặc SQLite, chuyển đổi bằng cấu hình
- ASP.NET Core Identity: đăng ký, đăng nhập, phân quyền Admin, Staff, Customer
- HTML, CSS, JavaScript, Bootstrap 5.3 tùy biến, jQuery và Ajax
- RESTful API phục vụ Ajax, tài liệu API bằng Swagger
- Dependency Injection cho các dịch vụ nghiệp vụ
- Kiểm thử tự động bằng xUnit

Hệ thống bám chương trình môn học (jQuery và Ajax) nên không dùng HTMX và SignalR.

## Cấu trúc thư mục

```text
NexTechStore/
  Chay-NexTechStore.bat   File chạy nhanh trên Windows
  NexTechStore.sln
  screenshots-final/      Ảnh chụp màn hình thật ba kích thước, dùng cho báo cáo và slide
  src/NexTechStore/
    Areas/Admin/          Khu vực quản trị
    Controllers/          Controller mặt tiền, thanh toán VNPay và RESTful API
    Data/                 DbContext, dữ liệu mẫu, Migrations
    Models/               Entity và ViewModel
    Services/             ProductService, CartService, OrderService, VnPayService, EmailService
    ViewComponents/       Menu danh mục cha con
    Views/                Razor View mặt tiền
    wwwroot/              CSS, JavaScript, thư viện, ảnh minh họa
  tests/NexTechStore.Tests/   Kiểm thử xUnit
```

## Dữ liệu mẫu

Lần chạy đầu hệ thống nạp: 13 danh mục (5 danh mục cha, 8 danh mục con), 8 thương hiệu, 24 sản phẩm, 3 banner, 4 bài viết, 3 mã voucher (WELCOME10, TECH200K, FREESHIP50), 2 combo (mỗi combo 3 thành phần), 6 đánh giá, 12 đơn hàng mẫu và 3 tài khoản demo. Hai sản phẩm có quà tặng kèm sẵn: Galaxy A55 tặng ốp lưng chống sốc, iPhone 15 tặng kính cường lực.

## Cơ sở dữ liệu

Mặc định hệ thống dùng SQLite, file `nextechstore.db` tự tạo khi chạy lần đầu, không cần cài thêm gì. Muốn làm lại dữ liệu mẫu từ đầu: dừng ứng dụng, xóa file `nextechstore.db` trong thư mục project web, rồi chạy lại.

Để dùng SQL Server LocalDB, mở `src/NexTechStore/appsettings.json` và đổi `"Database": { "Provider": "SqlServer" }`. Chuỗi kết nối SQL Server nằm ở khóa `ConnectionStrings:SqlServer` trong cùng file. Khi đổi nhà cung cấp cơ sở dữ liệu, dữ liệu mẫu được tạo lại từ đầu trên cơ sở dữ liệu mới.

Migration gồm `InitialCreate`, `ComboOrderComponents` (dòng combo và thành phần combo trong đơn) và `FinalPaymentAndGiftOrderLines` (trạng thái thanh toán, mã giao dịch VNPay, dòng quà tặng trong đơn, chỉ mục slug combo). Migration tạo với nhà cung cấp SQLite và áp dụng tự động khi chạy SQLite. Với SQL Server, hệ thống tạo bảng trực tiếp từ Model khi chạy lần đầu; nếu muốn có migration riêng cho SQL Server, chạy lệnh sau sau khi đã đổi cấu hình sang SqlServer:

```powershell
dotnet ef migrations add InitialCreateSqlServer --project src/NexTechStore --output-dir Data/MigrationsSqlServer
```

## Chức năng đã chạy được

Phía người dùng:

- Menu danh mục cha con, danh sách sản phẩm theo danh mục, chi tiết sản phẩm theo đường dẫn thân thiện
- Sản phẩm bán chạy (tính từ đơn hàng), mới, nổi bật, cùng loại
- Banner quảng cáo, bài viết và bài viết liên quan, danh sách thương hiệu
- Tìm kiếm có gợi ý khi gõ, lọc theo danh mục, thương hiệu, khoảng giá, sắp xếp, tải thêm bằng Ajax
- Giảm giá theo phần trăm và số tiền qua mã voucher
- Quà tặng kèm: hiển thị ở chi tiết sản phẩm, giỏ hàng và trang thanh toán. Mỗi chiếc sản phẩm chính tặng 1 chiếc quà, quà có trừ tồn kho khi đặt hàng, hoàn lại khi hủy đơn, và hiện thành dòng giá 0 trong đơn. Quà hết hàng thì không đặt được sản phẩm chính. Sản phẩm thành phần trong combo không phát sinh quà riêng
- Combo hiển thị ở trang chủ kèm thành phần; trang danh sách combo `/combo` và chi tiết combo `/combo/{slug}` có nút thêm combo vào giỏ và mua ngay
- Mua combo trực tiếp: giỏ hàng hiển thị combo là một dòng kèm thành phần, sửa số lượng và xóa được; giá combo chốt lại ở máy chủ; kiểm tra tồn kho từng thành phần khi thêm vào giỏ và khi đặt hàng; đơn hàng lưu dòng combo kèm thành phần chụp tại thời điểm đặt, hủy đơn hoàn tồn kho từng thành phần
- Gợi ý thường mua cùng nhau ở trang chi tiết sản phẩm và trang giỏ hàng, suy ra từ các đơn không bị hủy, có nút thêm nhanh vào giỏ; dữ liệu đơn chưa đủ thì dự phòng bằng gợi ý cùng loại và ghi rõ trên giao diện
- Đánh giá sao và bình luận bằng tài khoản hệ thống
- Bản đồ Google Maps nhúng và nút chỉ đường, nút chat Zalo, chia sẻ Facebook và Zalo
- Mua nhanh, giỏ hàng đầy đủ thêm, sửa số lượng, xóa bằng Ajax
- Đăng ký, đăng nhập, quên mật khẩu, xem và cập nhật thông tin cá nhân, lịch sử đơn hàng kèm trạng thái thanh toán
- Giới thiệu, điều khoản và chính sách, liên hệ lưu vào hệ thống, sitemap.xml
- Đăng ký email nhận khuyến mãi, thống kê lượt truy cập cho dashboard
- Thanh toán khi nhận hàng (COD), chuyển khoản VietQR ở mức ghi nhận phương thức và thanh toán VNPay (xem mục riêng bên dưới)

Phía quản trị:

- Dashboard số liệu thật: người dùng, đơn hôm nay, chờ xác nhận, đang xử lý, hoàn thành, đã hủy, doanh thu tháng, lượt truy cập, biểu đồ doanh thu 7 ngày
- Quản lý danh mục, thương hiệu, sản phẩm, banner, bài viết, voucher: danh sách, thêm, sửa, xóa, tìm kiếm sản phẩm
- Quản lý combo: danh sách, tìm kiếm, thêm, sửa, ẩn/hiện, xóa; chọn sản phẩm thành phần kèm số lượng, giá combo, trạng thái hiển thị, tải ảnh. Combo mới hoặc vừa sửa hiện ngay ở mặt tiền và mua được. Combo đã có trong đơn hàng cũ bị chặn xóa để giữ lịch sử đơn, quản trị viên ẩn combo thay thế; chỉ quản trị viên mới xóa, nhân viên thêm và sửa được
- Quản lý quà tặng kèm: gán hoặc bỏ quà cho từng sản phẩm ngay trong form sản phẩm, danh sách sản phẩm hiện cột quà tặng kèm. Sản phẩm không thể là quà của chính nó, quà phải đang kinh doanh
- Tải ảnh từ máy lên trong form sản phẩm, banner, bài viết và combo: xem trước trước khi lưu, chỉ nhận JPG, PNG, WebP tối đa 3 MB, kiểm tra ở máy chủ, lưu vào `wwwroot/uploads` theo nhóm; vẫn nhập đường dẫn ảnh bằng tay được
- Quản lý đơn hàng: danh sách, tìm kiếm, lọc trạng thái, chi tiết dạng hóa đơn gồm dòng combo, thành phần và dòng quà, trạng thái thanh toán và mã giao dịch VNPay, cập nhật trạng thái, hủy đơn hoàn tồn kho gồm cả quà và thành phần combo
- Quản lý người dùng (chỉ quản trị viên): danh sách, tìm kiếm, tạo tài khoản kèm vai trò, sửa họ tên, email, điện thoại và vai trò, khóa và mở khóa đăng nhập, đặt lại mật khẩu tạm (hệ thống sinh mật khẩu ngẫu nhiên mạnh, hiển thị đúng một lần). Tài khoản đã khóa không đăng nhập được. Hệ thống chặn tự khóa, tự đổi vai trò của chính mình và khóa hay hạ quyền quản trị viên cuối cùng còn hoạt động. Nhân viên không vào được trang này
- Báo cáo doanh thu và sản phẩm bán chạy theo khoảng thời gian, danh sách tồn kho thấp

## Thanh toán VNPay

Luồng thanh toán VNPay triển khai theo tài liệu sandbox chính thức của VNPay, phiên bản 2.1.0, chữ ký HMAC SHA512:

- Tạo URL thanh toán ký HMAC SHA512: tham số sắp xếp theo tên, mã hóa URL, số tiền nhân 100, giờ tạo và hết hạn theo GMT+7, mã tham chiếu giao dịch duy nhất cho mỗi lần thanh toán
- Nhận IPN tại `/thanh-toan/vnpay-ipn` và Return tại `/thanh-toan/vnpay-return`. Cả hai đều kiểm chữ ký, mã website, số tiền và chống trùng trước khi đổi trạng thái thanh toán; chỉ callback hợp lệ mới ghi nhận đã thanh toán. IPN trả JSON `RspCode`/`Message` theo tài liệu: 00 thành công, 01 không tìm thấy đơn, 02 đơn đã được xác nhận trước đó, 04 sai số tiền, 97 sai chữ ký
- Thanh toán thất bại thì đơn giữ ở trạng thái chờ, khách bấm thanh toán lại được từ trang kết quả, trang đặt hàng thành công hoặc lịch sử đơn hàng
- Trạng thái thanh toán (chưa thanh toán, đã thanh toán, thanh toán thất bại) tách khỏi trạng thái giao hàng và hiển thị ở mặt tiền lẫn quản trị

Cấu hình tại mục `VnPay` trong `src/NexTechStore/appsettings.json` hoặc biến môi trường `VnPay__TmnCode`, `VnPay__HashSecret`, `VnPay__Url`, `VnPay__ReturnUrl`. Không ghi khóa thật vào mã nguồn.

**Trạng thái hiện tại: chưa nối VNPay sandbox thật vì chưa có thông tin đối tác** (mã website TmnCode và khóa bí mật HashSecret do VNPay cấp khi đăng ký sandbox). Khi hai thông tin này để trống, hệ thống tự chạy chế độ mô phỏng nội bộ: khách được chuyển tới trang cổng thanh toán giả lập ngay trong website, ghi rõ là mô phỏng, không phải trang của VNPay và không có giao dịch tiền thật. Trang mô phỏng vẫn ký yêu cầu, dựng callback có chữ ký, xử lý như IPN rồi chuyển về trang Return đúng thuật toán để kiểm chứng toàn bộ luồng. Khi có thông tin sandbox, chỉ cần điền cấu hình, hệ thống sẽ chuyển khách sang `https://sandbox.vnpayment.vn/paymentv2/vpcpay.html` thật; lưu ý IPN của VNPay không gọi vào được `localhost`, cần địa chỉ public có HTTPS để nhận IPN khi thử sandbox thật.

## Phạm vi cắt và giới hạn thật

- Kiểm duyệt bình luận: không thuộc phạm vi đồ án theo chốt của sinh viên ngày 22/12/2026. Đánh giá bằng tài khoản hệ thống giữ nguyên, hiển thị ngay sau khi gửi
- Gửi email thật: không thuộc phạm vi đồ án theo chốt của sinh viên ngày 22/12/2026. Hệ thống ghi nhật ký email vào bảng EmailLogs để kiểm chứng luồng thông báo, không cấu hình SMTP. Liên kết đặt lại mật khẩu nằm trong nhật ký đó
- Bình luận bằng Facebook hoặc Google, hộp thích trang Facebook: không làm vì dịch vụ đã cũ và cần ứng dụng Meta đã duyệt, thay bằng đánh giá tài khoản hệ thống và nút chia sẻ
- Chat trực tiếp trong website bằng SignalR và HTMX: không đưa vào để bám chương trình môn học dạy jQuery và Ajax
- VietQR chỉ ghi nhận phương thức thanh toán, chưa đối soát tự động. COD và VietQR ở trạng thái chưa thanh toán cho tới khi cửa hàng xác nhận thủ công ngoài hệ thống
- VNPay chưa nối sandbox thật vì thiếu thông tin đối tác, đang chạy mô phỏng nội bộ như đã ghi rõ ở trên
- Quà tặng kèm áp dụng cho sản phẩm mua lẻ, mỗi sản phẩm tặng 1 quà; thành phần trong combo không phát sinh quà riêng. Mỗi sản phẩm chỉ gắn được một loại quà
- Trang đặt hàng thành công và thanh toán lại truy cập bằng mã đơn hàng, chưa yêu cầu đăng nhập; phù hợp phạm vi đồ án, khi triển khai thật cần thêm xác thực chủ đơn
- Ảnh sản phẩm và banner là ảnh minh họa tự tạo, không phải ảnh thật

## Ảnh chụp màn hình

Thư mục `screenshots-final/` chứa 15 ảnh PNG chụp từ ứng dụng chạy thật ở ba kích thước 390px, 820px và 1440px, kèm file `README-anh.md` ghi danh sách ảnh và kích thước. Giao diện đã rà soát tràn và chồng chữ ở ba kích thước này; menu quản trị trên điện thoại chuyển thành hàng cuộn ngang, bảng giỏ hàng ẩn cột đơn giá trên màn hình nhỏ.

## Dự phòng khi máy chấm dùng Visual Studio cũ

Mã nguồn tránh dùng API chỉ có ở .NET 10. Nếu máy chấm chỉ có Visual Studio cũ không hỗ trợ .NET 10, hạ phiên bản đích xuống .NET 8 như sau:

1. Trong hai file `.csproj`, đổi `net10.0` thành `net8.0`.
2. Hạ các gói Entity Framework Core và Identity từ bản 10.x xuống bản 8.x mới nhất.
3. Hạ gói Swashbuckle.AspNetCore xuống bản hỗ trợ .NET 8 và đổi `Microsoft.OpenApi.OpenApiInfo` trong `Program.cs` thành `Microsoft.OpenApi.Models.OpenApiInfo`.
4. Xóa file `global.json` ở thư mục gốc và hạ gói `xunit.v3` trong project kiểm thử xuống bản hỗ trợ .NET 8.
5. Xóa thư mục `bin`, `obj` và file cơ sở dữ liệu demo, rồi biên dịch lại.

Chức năng giữ nguyên sau khi hạ phiên bản. Lưu ý .NET 8 đã hết hỗ trợ từ tháng 11/2026, đây chỉ là phương án dự phòng cho máy cũ.

## Triển khai

Đóng gói bản phát hành:

```powershell
dotnet publish src/NexTechStore -c Release -o publish
```

Thư mục `publish` chạy được bằng `dotnet NexTechStore.dll` sau khi cấu hình chuỗi kết nối và thông tin VNPay qua biến môi trường hoặc `appsettings.json`. Không đưa khóa bí mật của cổng thanh toán và email vào mã nguồn.
