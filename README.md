# Hutech Store — Đồ án Lập trình web

Website bán thiết bị điện tử và phụ kiện công nghệ, xây dựng bằng ASP.NET Core MVC theo chương trình môn Lập trình web. Hutech Store là cửa hàng hư cấu: toàn bộ sản phẩm, giá, đơn hàng và thông tin liên hệ trong hệ thống là dữ liệu mẫu phục vụ học tập, không phải hoạt động thương mại thật. Ảnh sản phẩm là ảnh minh họa tự tạo. Wordmark "HUTECH STORE" trên giao diện là chữ tự dựng cho đồ án, không phải logo chính thức của trường.

Tên project, namespace và assembly kỹ thuật vẫn giữ là `NexTechStore` để không phá vỡ mã nguồn và migration đã có; tên hiển thị cho người dùng ở mọi nơi là Hutech Store. Tài khoản demo hệ thống giữ nguyên đuôi `@nextech.local`.

## Cách chạy đơn giản nhất trên Windows

1. Giải nén mã nguồn vào một thư mục ngắn, không dấu tiếng Việt, ví dụ `C:\HutechStore`. Tránh để trong thư mục có đường dẫn quá dài hoặc có dấu.
2. Nhấp đúp file `Chay-HutechStore.bat` ở thư mục gốc của mã nguồn (cạnh file `NexTechStore.sln`).
3. File này kiểm tra .NET 10 SDK, tự cài bằng winget nếu máy chưa có, khởi động website và tự mở trình duyệt tại `http://localhost:5000`. Không cần Visual Studio, không cần SQL Server. Lần chạy đầu hệ thống tự tạo cơ sở dữ liệu SQLite và nạp dữ liệu mẫu, có thể mất vài phút để tải gói và biên dịch.
4. Muốn dừng website, bấm Ctrl+C trong cửa sổ dòng lệnh.

Cách chạy bằng dòng lệnh (đã có .NET 10 SDK):

```powershell
dotnet run --project src/NexTechStore --urls http://localhost:5000
```

Sau đó mở `http://localhost:5000`. Trang tài liệu API ở đường dẫn `/swagger`. Kiểm thử tự động: `dotnet test`.

Muốn làm lại dữ liệu mẫu từ đầu: dừng ứng dụng, xóa file `nextechstore.db` trong thư mục `src/NexTechStore`, rồi chạy lại.

## Tài khoản demo

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@nextech.local | Admin@123 |
| Nhân viên | staff@nextech.local | Staff@123 |
| Khách hàng | customer@nextech.local | Customer@123 |

Nhân viên vào được trang quản trị, thêm và sửa dữ liệu (gồm combo và quà tặng kèm), nhưng không xóa được dữ liệu và không vào được trang quản lý người dùng. Chỉ quản trị viên mới có hai quyền đó.

## Chức năng phía khách hàng

- Trang chủ: banner, danh mục, sản phẩm nổi bật, bán chạy (tính từ đơn hàng), sản phẩm mới, combo, thương hiệu, bài viết.
- Menu danh mục cha con; danh sách sản phẩm theo danh mục; chi tiết sản phẩm theo đường dẫn thân thiện.
- Tìm kiếm có gợi ý khi gõ; lọc theo danh mục, thương hiệu, khoảng giá; sắp xếp; tải thêm sản phẩm bằng Ajax gọi RESTful API. Trên điện thoại bộ lọc thu thành khối gập mở bằng nút.
- Quà tặng kèm: hiển thị ở chi tiết sản phẩm, giỏ hàng và trang thanh toán. Mỗi chiếc sản phẩm chính tặng 1 chiếc quà; quà trừ tồn kho khi đặt hàng, hoàn lại khi hủy đơn, hiện thành dòng giá 0 trong đơn. Quà hết hàng thì không thêm được sản phẩm chính vào giỏ. Sản phẩm thành phần trong combo không phát sinh quà riêng.
- Combo: trang danh sách `/combo` và chi tiết `/combo/{slug}`, thêm combo vào giỏ và mua ngay. Giỏ hiển thị combo là một dòng kèm thành phần, sửa số lượng và xóa được; giá combo chốt lại ở máy chủ; kiểm tra tồn kho từng thành phần khi thêm vào giỏ, khi sửa số lượng và khi đặt hàng; đơn lưu dòng combo kèm thành phần chụp tại thời điểm đặt, hủy đơn hoàn tồn kho từng thành phần.
- Gợi ý thường mua cùng nhau ở chi tiết sản phẩm và giỏ hàng, suy ra từ các đơn không bị hủy, có nút thêm nhanh vào giỏ; dữ liệu đơn chưa đủ thì dự phòng bằng gợi ý cùng loại và ghi rõ trên giao diện.
- Giỏ hàng Ajax: thêm, sửa số lượng (chặn vượt tồn kho ngay tại giỏ, kèm thông báo), xóa. Giá và quà tặng trong giỏ được máy chủ làm mới theo dữ liệu hiện tại.
- Voucher giảm theo phần trăm hoặc số tiền; kiểm tra mã bằng Ajax trước khi đặt; nhập mã sai thì hệ thống báo rõ và không tạo đơn.
- Thanh toán COD, chuyển khoản VietQR (ghi nhận phương thức) và VNPay (xem mục riêng bên dưới). Miễn phí vận chuyển cho đơn từ 500.000đ sau giảm giá, dưới mức này phí 30.000đ.
- Đăng ký, đăng nhập, quên mật khẩu, cập nhật thông tin cá nhân, lịch sử đơn hàng kèm trạng thái đơn và trạng thái thanh toán.
- Đánh giá sao và nhận xét bằng tài khoản hệ thống, hiển thị họ tên người đánh giá.
- Bài viết Góc công nghệ và bài liên quan; giới thiệu; điều khoản và chính sách; liên hệ lưu vào hệ thống, bản đồ Google Maps nhúng, nút chỉ đường; đăng ký email nhận khuyến mãi; chia sẻ Facebook và Zalo; sitemap.xml.

## Chức năng phía quản trị

- Tổng quan số liệu thật: tài khoản người dùng, đơn hôm nay, chờ xác nhận, đang xử lý, hoàn thành, đã hủy, doanh thu tháng, lượt truy cập hôm nay, biểu đồ doanh thu 7 ngày, đơn gần nhất. Mốc ngày tính theo giờ Việt Nam.
- Quản lý danh mục, thương hiệu, sản phẩm, banner, bài viết, voucher: danh sách, thêm, sửa, xóa. Đường dẫn rút gọn (slug) tự tạo từ tên nếu để trống và không được trùng; mã SKU và mã voucher không trùng; danh mục không tự làm cha của chính mình; xóa danh mục hoặc thương hiệu đang có sản phẩm sẽ bị chặn kèm hướng dẫn thay vì lỗi máy chủ.
- Quản lý combo: danh sách, tìm kiếm, thêm, sửa, ẩn/hiện, xóa; chọn sản phẩm thành phần kèm số lượng, giá combo, trạng thái hiển thị, tải ảnh. Combo đã có trong đơn hàng cũ bị chặn xóa để giữ lịch sử đơn, quản trị viên ẩn combo thay thế.
- Quản lý quà tặng kèm ngay trong form sản phẩm; sản phẩm không thể là quà của chính nó, quà phải đang kinh doanh.
- Tải ảnh từ máy lên trong form sản phẩm, banner, bài viết và combo: xem trước trước khi lưu, chỉ nhận JPG, PNG, WebP tối đa 3 MB, kiểm tra đuôi file, loại nội dung và chữ ký đầu file ở máy chủ, lưu vào `wwwroot/uploads` theo nhóm; vẫn nhập đường dẫn ảnh bằng tay được, để trống đường dẫn khi tải file vẫn lưu được.
- Quản lý đơn hàng: danh sách, tìm kiếm, lọc trạng thái, chi tiết dạng hóa đơn gồm dòng combo, thành phần và dòng quà, trạng thái thanh toán và mã giao dịch VNPay, cập nhật trạng thái. Hủy đơn hoàn tồn kho gồm quà và thành phần combo; mở lại đơn đã hủy phải đủ tồn kho mới cho mở; hủy đơn đã thanh toán trực tuyến có cảnh báo hoàn tiền ngoài hệ thống.
- Quản lý người dùng (chỉ quản trị viên): danh sách, tìm kiếm, tạo tài khoản kèm vai trò, sửa họ tên, email, điện thoại và vai trò, khóa và mở khóa đăng nhập, đặt lại mật khẩu tạm (hệ thống sinh mật khẩu ngẫu nhiên mạnh, hiển thị đúng một lần). Hệ thống chặn tự khóa, tự đổi vai trò của chính mình và khóa hay hạ quyền quản trị viên cuối cùng còn hoạt động.
- Báo cáo doanh thu và sản phẩm bán chạy theo khoảng ngày (giờ Việt Nam), danh sách tồn kho thấp.

## Công nghệ

- ASP.NET Core MVC trên .NET 10 LTS, Razor View, Layout, Partial View, View Component.
- Entity Framework Core Code First, LINQ, Migrations.
- SQLite mặc định để chạy demo ngay; SQL Server (LocalDB) chuyển đổi bằng cấu hình.
- ASP.NET Core Identity: đăng ký, đăng nhập, khóa tài khoản, phân quyền Admin, Staff, Customer.
- HTML, CSS tự viết theo hệ navy/đỏ/trắng, Bootstrap 5.3, jQuery và Ajax theo chương trình môn học (không dùng HTMX và SignalR).
- RESTful API phục vụ Ajax (gợi ý tìm kiếm, tải thêm sản phẩm, kiểm tra voucher), tài liệu API bằng Swagger.
- Dependency Injection cho các dịch vụ nghiệp vụ.
- Kiểm thử tự động bằng xUnit: 26 test.

## Cấu trúc thư mục

```text
HutechStore (thư mục mã nguồn)
  Chay-HutechStore.bat      File chạy nhanh trên Windows
  NexTechStore.sln          Solution (tên kỹ thuật giữ nguyên)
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

## Dữ liệu mẫu

Lần chạy đầu hệ thống nạp: 13 danh mục (5 danh mục cha, 8 danh mục con), 8 thương hiệu, 24 sản phẩm, 3 banner, 4 bài viết, 3 mã voucher (WELCOME10, TECH200K, FREESHIP50), 2 combo (mỗi combo 3 thành phần), 6 đánh giá, 12 đơn hàng mẫu và 3 tài khoản demo. Hai sản phẩm có quà tặng kèm sẵn: Galaxy A55 tặng ốp lưng chống sốc, iPhone 15 tặng kính cường lực. Mã đơn mẫu có dạng `HTDEMO001`, mã SKU có dạng `HT-P001`.

## Cấu hình cơ sở dữ liệu

Mặc định hệ thống dùng SQLite, file `nextechstore.db` tự tạo khi chạy lần đầu, không cần cài thêm gì.

Để dùng SQL Server LocalDB, mở `src/NexTechStore/appsettings.json` và đổi `"Database": { "Provider": "SqlServer" }`. Chuỗi kết nối SQL Server nằm ở khóa `ConnectionStrings:SqlServer` trong cùng file. Khi đổi nhà cung cấp cơ sở dữ liệu, dữ liệu mẫu được tạo lại từ đầu trên cơ sở dữ liệu mới.

Migration gồm `InitialCreate`, `ComboOrderComponents` và `FinalPaymentAndGiftOrderLines`, tạo với nhà cung cấp SQLite và áp dụng tự động khi chạy SQLite. Với SQL Server, hệ thống tạo bảng trực tiếp từ Model khi chạy lần đầu; nếu muốn có migration riêng cho SQL Server, chạy lệnh sau sau khi đã đổi cấu hình sang SqlServer:

```powershell
dotnet ef migrations add InitialCreateSqlServer --project src/NexTechStore --output-dir Data/MigrationsSqlServer
```

## Thanh toán VNPay

Luồng thanh toán VNPay triển khai theo tài liệu sandbox chính thức của VNPay, phiên bản 2.1.0, chữ ký HMAC SHA512:

- Tạo URL thanh toán ký HMAC SHA512: tham số sắp xếp theo tên, mã hóa URL, số tiền nhân 100, giờ tạo và hết hạn theo GMT+7, mã tham chiếu giao dịch duy nhất cho mỗi lần thanh toán.
- Nhận IPN tại `/thanh-toan/vnpay-ipn` và Return tại `/thanh-toan/vnpay-return`. Cả hai đều kiểm chữ ký, mã website, số tiền và chống trùng trước khi đổi trạng thái thanh toán; chỉ callback hợp lệ cho đơn chọn VNPay mới ghi nhận đã thanh toán. IPN trả JSON `RspCode`/`Message` theo tài liệu: 00 thành công, 01 không tìm thấy đơn, 02 đơn đã được xác nhận trước đó, 04 sai số tiền, 97 sai chữ ký.
- Thanh toán thất bại thì đơn giữ ở trạng thái chờ, khách thanh toán lại được từ trang kết quả, trang đặt hàng thành công hoặc lịch sử đơn hàng.
- Trạng thái thanh toán (chưa thanh toán, đã thanh toán, thanh toán thất bại) tách khỏi trạng thái giao hàng và hiển thị ở mặt tiền lẫn quản trị.

Cấu hình tại mục `VnPay` trong `src/NexTechStore/appsettings.json` hoặc biến môi trường `VnPay__TmnCode`, `VnPay__HashSecret`, `VnPay__Url`, `VnPay__ReturnUrl`. Không ghi khóa thật vào mã nguồn.

**Trạng thái hiện tại: chưa nối VNPay sandbox thật vì thiếu mã website TmnCode và khóa bí mật HashSecret** do VNPay cấp khi đăng ký đối tác sandbox. Khi hai thông tin này để trống, hệ thống tự chạy chế độ mô phỏng nội bộ: khách được chuyển tới trang cổng thanh toán giả lập ngay trong website, ghi rõ là mô phỏng, không phải trang của VNPay và không có giao dịch tiền thật. Trang mô phỏng vẫn ký yêu cầu, dựng callback có chữ ký, xử lý như IPN rồi chuyển về trang Return đúng thuật toán để kiểm chứng toàn bộ luồng. Khi có thông tin sandbox, chỉ cần điền cấu hình, hệ thống sẽ chuyển khách sang `https://sandbox.vnpayment.vn/paymentv2/vpcpay.html` thật; lưu ý IPN của VNPay không gọi vào được `localhost`, cần địa chỉ public có HTTPS để nhận IPN khi thử sandbox thật.

## Phạm vi cắt và giới hạn thật

- Kiểm duyệt bình luận: không thuộc phạm vi đồ án. Đánh giá bằng tài khoản hệ thống giữ nguyên, hiển thị ngay sau khi gửi.
- Gửi email thật: không thuộc phạm vi đồ án. Hệ thống ghi nhật ký email vào bảng EmailLogs để kiểm chứng luồng thông báo, không cấu hình SMTP. Liên kết đặt lại mật khẩu nằm trong nhật ký đó.
- Bình luận bằng Facebook hoặc Google và hộp thích trang Facebook: không làm vì dịch vụ đã cũ và cần ứng dụng Meta đã duyệt, thay bằng đánh giá tài khoản hệ thống và nút chia sẻ.
- Chat trực tiếp bằng SignalR và HTMX: không đưa vào để bám chương trình môn học dạy jQuery và Ajax.
- VietQR chỉ ghi nhận phương thức thanh toán, chưa đối soát tự động. COD và VietQR ở trạng thái chưa thanh toán cho tới khi cửa hàng xác nhận thủ công ngoài hệ thống.
- VNPay chưa nối sandbox thật vì thiếu TmnCode và HashSecret, đang chạy mô phỏng nội bộ như đã ghi rõ ở trên.
- Quà tặng kèm áp dụng cho sản phẩm mua lẻ, mỗi sản phẩm tặng 1 quà; thành phần trong combo không phát sinh quà riêng. Mỗi sản phẩm chỉ gắn được một loại quà.
- Trang đặt hàng thành công và thanh toán lại truy cập bằng mã đơn hàng, chưa yêu cầu đăng nhập; phù hợp phạm vi đồ án, khi triển khai thật cần thêm xác thực chủ đơn.
- Ảnh sản phẩm, banner và bài viết là ảnh minh họa tự tạo, không phải ảnh thật. Bản đồ liên hệ là Google Maps nhúng, cần kết nối Internet để tải.

## Kiểm thử

```powershell
dotnet build
dotnet test
```

Bản hiện tại biên dịch 0 cảnh báo, 0 lỗi và đạt 26/26 test, gồm test hồi quy cho mã giảm giá sai bị từ chối, lọc giá theo giá hiệu lực và callback VNPay không áp cho đơn COD.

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

## Ảnh chụp giao diện

20 ảnh chụp từ ứng dụng chạy thật với dữ liệu mẫu, ở ba kích thước 1440px, 820px và 390px. Danh sách chi tiết trong `screenshots-final/README-anh.md`.

### Trang chủ (1440px)

![Trang chủ Hutech Store](screenshots-final/01-trang-chu-desktop.png)

Banner chia đôi chữ và ảnh, danh mục đánh số, sản phẩm nổi bật.

### Danh sách và lọc sản phẩm (1440px)

![Danh sách sản phẩm lọc theo danh mục](screenshots-final/02-danh-sach-loc-san-pham.png)

Lọc theo danh mục Điện thoại, sắp xếp giá tăng dần; giá khuyến mãi đỏ, nhãn giảm giá góc vuông.

### Chi tiết sản phẩm: quà tặng kèm và gợi ý mua cùng (1440px)

![Chi tiết sản phẩm Galaxy A55](screenshots-final/03-chi-tiet-san-pham-qua-tang-goi-y.png)

Quà tặng kèm ốp lưng, đánh giá của khách, gợi ý thường mua cùng nhau suy ra từ đơn hàng.

### Danh sách combo (1440px)

![Danh sách combo tiết kiệm](screenshots-final/04-danh-sach-combo.png)

Combo kèm thành phần, giá combo, số tiền tiết kiệm và số combo còn đủ hàng.

### Giỏ hàng: quà tặng kèm và combo (1440px)

![Giỏ hàng có quà tặng và combo](screenshots-final/05-gio-hang-qua-tang-combo.png)

Dòng sản phẩm lẻ kèm quà miễn phí, dòng combo kèm thành phần, gợi ý mua kèm dưới giỏ.

### Thanh toán: voucher và chọn VNPay (1440px)

![Trang thanh toán áp mã WELCOME10](screenshots-final/06-thanh-toan-voucher-vnpay.png)

Áp mã WELCOME10 giảm 300.000đ, chọn thanh toán VNPay mô phỏng nội bộ.

### Cổng VNPay mô phỏng nội bộ (1440px)

![Cổng thanh toán VNPay mô phỏng](screenshots-final/07-cong-vnpay-mo-phong.png)

Trang ghi rõ là mô phỏng nội bộ vì chưa cấu hình TmnCode và HashSecret của đối tác sandbox, không phải trang của VNPay.

### Đăng nhập (1440px)

![Trang đăng nhập](screenshots-final/08-dang-nhap.png)

Đăng nhập bằng tài khoản demo khách, nhân viên hoặc quản trị viên.

### Lịch sử đơn hàng của khách (1440px)

![Lịch sử đơn hàng](screenshots-final/09-lich-su-don-hang-khach.png)

Mã đơn, ngày đặt, sản phẩm, tổng tiền, trạng thái thanh toán và trạng thái đơn bằng tiếng Việt.

### Bài viết Góc công nghệ (1440px)

![Danh sách bài viết](screenshots-final/10-bai-viet-goc-cong-nghe.png)

Bài viết công nghệ kèm ngày đăng và tóm tắt.

### Liên hệ và bản đồ (1440px)

![Trang liên hệ](screenshots-final/11-lien-he-ban-do.png)

Biểu mẫu liên hệ, bản đồ Google Maps nhúng, nút chỉ đường và chat Zalo.

### Quản trị tổng quan (1440px)

![Quản trị tổng quan](screenshots-final/12-quan-tri-tong-quan.png)

Số liệu hệ thống, biểu đồ doanh thu 7 ngày và đơn hàng gần nhất.

### Quản trị sản phẩm (1440px)

![Quản trị sản phẩm](screenshots-final/13-quan-tri-san-pham.png)

Tìm kiếm theo tên hoặc SKU, cột quà tặng kèm, tồn kho và trạng thái hiển thị.

### Quản trị combo (1440px)

![Quản trị combo](screenshots-final/14-quan-tri-combo.png)

Thành phần, giá combo so với giá lẻ cộng lại, số combo đủ hàng, ẩn/hiện và xóa.

### Quản trị đơn hàng (1440px)

![Quản trị đơn hàng](screenshots-final/15-quan-tri-don-hang.png)

Tìm kiếm, lọc trạng thái, trạng thái thanh toán tách khỏi trạng thái giao hàng.

### Quản trị người dùng (1440px)

![Quản trị người dùng](screenshots-final/16-quan-tri-nguoi-dung.png)

Vai trò Admin, Staff, Customer; khóa tài khoản và đặt lại mật khẩu tạm.

### Báo cáo quản trị (1440px)

![Báo cáo thống kê](screenshots-final/17-bao-cao-quan-tri.png)

Doanh thu trong kỳ, sản phẩm bán chạy và tồn kho thấp.

### Trang chủ điện thoại (390px)

![Trang chủ trên điện thoại](screenshots-final/18-trang-chu-dien-thoai-390.png)

Đầu trang thu gọn, tìm kiếm toàn chiều ngang, banner xếp dọc, không tràn ngang.

### Lọc sản phẩm trên điện thoại (390px)

![Bộ lọc sản phẩm trên điện thoại](screenshots-final/19-loc-san-pham-dien-thoai-390.png)

Bộ lọc dạng khối gập mở bằng nút, trường nhập đủ lớn để chạm.

### Quản trị trên máy tính bảng (820px)

![Quản trị tổng quan trên máy tính bảng](screenshots-final/20-quan-tri-may-tinh-bang-820.png)

Menu quản trị chuyển thành hàng cuộn ngang, thẻ số liệu hai cột.
