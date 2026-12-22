using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Models;

namespace NexTechStore.Data;

// Dữ liệu mẫu phục vụ học tập. Tên cửa hàng, giá và thông số đều là dữ liệu demo,
// không phải giá bán thật của bất kỳ cửa hàng nào.
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (db.Database.IsSqlite() && db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Admin", "Staff", "Customer" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await EnsureUser(userManager, "admin@nextech.local", "Admin@123", "Quản trị viên demo", "Admin");
        await EnsureUser(userManager, "staff@nextech.local", "Staff@123", "Nhân viên demo", "Staff");
        var customer = await EnsureUser(userManager, "customer@nextech.local", "Customer@123", "Khách hàng demo", "Customer");

        if (await db.Products.AnyAsync()) return;

        var phone = new Category { Name = "Điện thoại", Slug = "dien-thoai", SortOrder = 1, ImageUrl = "/images/categories/cat-dien-thoai.jpg" };
        var laptop = new Category { Name = "Laptop", Slug = "laptop", SortOrder = 2, ImageUrl = "/images/categories/cat-laptop.jpg" };
        var audio = new Category { Name = "Âm thanh", Slug = "am-thanh", SortOrder = 3, ImageUrl = "/images/categories/cat-am-thanh.jpg" };
        var accessory = new Category { Name = "Phụ kiện", Slug = "phu-kien", SortOrder = 4, ImageUrl = "/images/categories/cat-phu-kien.jpg" };
        var watch = new Category { Name = "Đồng hồ thông minh", Slug = "dong-ho-thong-minh", SortOrder = 5, ImageUrl = "/images/categories/cat-dong-ho.jpg" };
        db.Categories.AddRange(phone, laptop, audio, accessory, watch);
        await db.SaveChangesAsync();
        var android = new Category { Name = "Điện thoại Android", Slug = "dien-thoai-android", ParentId = phone.Id, SortOrder = 1 };
        var iphone = new Category { Name = "iPhone", Slug = "iphone", ParentId = phone.Id, SortOrder = 2 };
        var laptopOffice = new Category { Name = "Laptop văn phòng", Slug = "laptop-van-phong", ParentId = laptop.Id, SortOrder = 1 };
        var laptopGaming = new Category { Name = "Laptop gaming", Slug = "laptop-gaming", ParentId = laptop.Id, SortOrder = 2 };
        var earbuds = new Category { Name = "Tai nghe", Slug = "tai-nghe", ParentId = audio.Id, SortOrder = 1 };
        var speaker = new Category { Name = "Loa", Slug = "loa", ParentId = audio.Id, SortOrder = 2 };
        var charger = new Category { Name = "Sạc và cáp", Slug = "sac-va-cap", ParentId = accessory.Id, SortOrder = 1 };
        var caseCat = new Category { Name = "Ốp lưng và bảo vệ", Slug = "op-lung", ParentId = accessory.Id, SortOrder = 2 };
        db.Categories.AddRange(android, iphone, laptopOffice, laptopGaming, earbuds, speaker, charger, caseCat);
        await db.SaveChangesAsync();

        var brands = new[] { "Samsung", "Apple", "Xiaomi", "Sony", "Logitech", "ASUS", "Anker", "JBL" }
            .Select(n => new Brand { Name = n, Slug = n.ToLowerInvariant() }).ToList();
        db.Brands.AddRange(brands);
        await db.SaveChangesAsync();
        Brand B(string name) => brands.First(b => b.Name == name);

        var now = DateTime.UtcNow;
        Product P(string sku, string name, string slug, Category cat, Brand brand, decimal price, decimal? sale,
            int stock, bool featured, bool isNew, int daysAgo, string desc) => new()
            {
                Sku = sku, Name = name, Slug = slug, CategoryId = cat.Id, BrandId = brand.Id,
                Price = price, SalePrice = sale, Stock = stock, IsFeatured = featured, IsNew = isNew,
                ShortDescription = desc, Description = desc + " Sản phẩm mẫu trong đồ án, thông tin chỉ dùng để demo giao diện và chức năng.",
                ImageUrl = $"/images/products/{slug}.jpg", CreatedAt = now.AddDays(-daysAgo)
            };

        var products = new List<Product>
        {
            P("HT-P001","Điện thoại Galaxy A55 5G 8GB/256GB","galaxy-a55-5g",android,B("Samsung"),10990000,9490000,42,true,true,3,"Màn hình 6.6 inch 120Hz, camera 50MP, pin 5000mAh."),
            P("HT-P002","Điện thoại Galaxy S24 8GB/256GB","galaxy-s24",android,B("Samsung"),22990000,19990000,18,true,false,20,"Máy cao cấp gọn nhẹ, camera zoom quang học, kháng nước IP68."),
            P("HT-P003","iPhone 15 128GB","iphone-15-128gb",iphone,B("Apple"),22990000,20990000,25,true,false,15,"Chip A16, camera 48MP, cổng USB-C."),
            P("HT-P004","iPhone 16 Pro 256GB","iphone-16-pro-256gb",iphone,B("Apple"),34990000,null,12,true,true,2,"Khung titan, camera 48MP, màn hình ProMotion 120Hz."),
            P("HT-P005","Điện thoại Redmi Note 13 8GB/128GB","redmi-note-13",android,B("Xiaomi"),5990000,4990000,60,false,false,30,"Màn hình AMOLED, sạc nhanh 33W, giá dễ tiếp cận."),
            P("HT-P006","Điện thoại Xiaomi 14T 12GB/256GB","xiaomi-14t",android,B("Xiaomi"),12990000,11490000,22,false,true,5,"Camera Leica, màn hình 144Hz, sạc nhanh 67W."),
            P("HT-L001","Laptop ASUS Vivobook 15 i5/16GB/512GB","asus-vivobook-15",laptopOffice,B("ASUS"),15990000,14490000,15,true,false,25,"Laptop văn phòng mỏng nhẹ, màn hình 15.6 inch Full HD."),
            P("HT-L002","Laptop ASUS TUF Gaming F15 i7/16GB/512GB","asus-tuf-f15",laptopGaming,B("ASUS"),24990000,22990000,9,true,false,18,"Card đồ họa rời, màn hình 144Hz cho chơi game và đồ họa."),
            P("HT-L003","MacBook Air M2 8GB/256GB","macbook-air-m2",laptopOffice,B("Apple"),27990000,25490000,11,false,false,40,"Chip Apple M2, mỏng nhẹ, pin dùng cả ngày làm việc."),
            P("HT-L004","Laptop Samsung Galaxy Book4 i5/16GB/512GB","galaxy-book4",laptopOffice,B("Samsung"),19990000,null,7,false,true,6,"Màn hình AMOLED, đồng bộ tốt với điện thoại Galaxy."),
            P("HT-A001","Tai nghe Sony WH-1000XM5 chống ồn","sony-wh-1000xm5",earbuds,B("Sony"),8990000,7490000,30,true,false,22,"Chống ồn chủ động, pin 30 giờ, đeo êm cả ngày."),
            P("HT-A002","Tai nghe AirPods Pro 2 USB-C","airpods-pro-2",earbuds,B("Apple"),6490000,5790000,35,true,false,12,"Chống ồn gấp đôi thế hệ trước, hộp sạc USB-C."),
            P("HT-A003","Tai nghe Redmi Buds 5","redmi-buds-5",earbuds,B("Xiaomi"),1290000,990000,80,false,false,28,"Tai nghe không dây giá tốt, pin 38 giờ kèm hộp sạc."),
            P("HT-A004","Loa JBL Flip 6 chống nước","jbl-flip-6",speaker,B("JBL"),3290000,2790000,26,false,false,16,"Loa di động chống nước IP67, pin 12 giờ."),
            P("HT-A005","Loa Sony SRS-XE300","sony-srs-xe300",speaker,B("Sony"),4490000,null,14,false,true,4,"Âm thanh lan tỏa rộng, pin 24 giờ, kháng nước IP67."),
            P("HT-K001","Sạc nhanh Anker 65W GaN 3 cổng","anker-65w-gan",charger,B("Anker"),890000,690000,120,true,false,10,"Sạc GaN nhỏ gọn, sạc cùng lúc laptop và điện thoại."),
            P("HT-K002","Cáp sạc nhanh USB-C Anker 1.8m","cap-anker-usbc",charger,B("Anker"),290000,220000,200,false,false,35,"Cáp bọc dù bền, hỗ trợ sạc nhanh 100W."),
            P("HT-K003","Pin dự phòng Xiaomi 20000mAh 22.5W","pin-du-phong-xiaomi-20000",charger,B("Xiaomi"),590000,450000,95,false,false,14,"Dung lượng lớn, sạc nhanh hai chiều qua USB-C."),
            P("HT-K004","Ốp lưng chống sốc Galaxy A55","op-lung-galaxy-a55",caseCat,B("Samsung"),250000,180000,150,false,false,8,"Ốp trong suốt chống sốc, viền nâng bảo vệ camera."),
            P("HT-K005","Kính cường lực iPhone 15","kinh-cuong-luc-iphone-15",caseCat,B("Apple"),190000,null,180,false,false,9,"Kính cường lực độ cứng 9H, dán dễ không bọt khí."),
            P("HT-W001","Đồng hồ Galaxy Watch6 44mm","galaxy-watch6-44mm",watch,B("Samsung"),7990000,6490000,20,true,false,21,"Đo giấc ngủ và thành phần cơ thể, màn hình AMOLED."),
            P("HT-W002","Apple Watch Series 9 45mm GPS","apple-watch-s9-45mm",watch,B("Apple"),10990000,9490000,16,false,false,17,"Màn hình sáng gấp đôi, thao tác chạm hai ngón tay."),
            P("HT-W003","Vòng đeo tay Xiaomi Smart Band 8","xiaomi-band-8",watch,B("Xiaomi"),1090000,850000,70,false,true,7,"Theo dõi vận động và giấc ngủ, pin 16 ngày."),
            P("HT-K006","Chuột không dây Logitech M331 Silent","logitech-m331",accessory,B("Logitech"),399000,320000,88,false,false,26,"Chuột yên tĩnh cho văn phòng, pin 24 tháng."),
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();
        // Tặng kèm: mua Galaxy A55 tặng ốp lưng, mua iPhone 15 tặng kính cường lực.
        products[0].GiftProductId = products[18].Id;
        products[2].GiftProductId = products[19].Id;
        await db.SaveChangesAsync();

        db.Banners.AddRange(
            new Banner { Title = "Tuần lễ công nghệ", Subtitle = "Giảm tới 20% điện thoại và phụ kiện chọn lọc (dữ liệu demo)", ImageUrl = "/images/banners/banner-1.jpg", LinkUrl = "/san-pham", SortOrder = 1 },
            new Banner { Title = "Âm thanh đỉnh cao", Subtitle = "Tai nghe chống ồn từ Sony, Apple, JBL", ImageUrl = "/images/banners/banner-2.jpg", LinkUrl = "/san-pham?categoryId=" + audio.Id, SortOrder = 2 },
            new Banner { Title = "Laptop cho học tập và làm việc", Subtitle = "Mẫu mã cho học tập và làm việc, dữ liệu demo", ImageUrl = "/images/banners/banner-3.jpg", LinkUrl = "/san-pham?categoryId=" + laptop.Id, SortOrder = 3 });

        db.Articles.AddRange(
            new Article { Title = "Cách chọn tai nghe chống ồn phù hợp nhu cầu", Slug = "chon-tai-nghe-chong-on", Summary = "Ba tiêu chí quan trọng nhất khi chọn tai nghe chống ồn: độ kín, pin và cảm giác đeo.", Content = "Khi chọn tai nghe chống ồn, trước hết hãy xác định môi trường sử dụng chính. Văn phòng mở cần chống tiếng nói chuyện, đi máy bay cần chống tiếng ồn trầm đều. Tiếp theo là thời lượng pin thực tế và tốc độ sạc nhanh. Cuối cùng, cảm giác đeo quyết định bạn có dùng lâu được hay không, nên hãy đeo thử ít nhất mười phút nếu có điều kiện.", ImageUrl = "/images/articles/article-1.jpg", CreatedAt = now.AddDays(-6) },
            new Article { Title = "Laptop văn phòng cần cấu hình tối thiểu nào năm nay", Slug = "cau-hinh-laptop-van-phong", Summary = "RAM 16GB và ổ SSD 512GB đang là mức tối thiểu dễ chịu cho công việc văn phòng.", Content = "Với công việc văn phòng gồm trình duyệt nhiều thẻ, bộ ứng dụng văn phòng và họp trực tuyến, RAM 16GB giúp máy không giật khi chuyển ứng dụng. Ổ SSD 512GB đủ cho hệ điều hành, ứng dụng và tài liệu vài năm. Màn hình nên từ Full HD và độ sáng tối thiểu 300 nit để làm việc gần cửa sổ.", ImageUrl = "/images/articles/article-2.jpg", CreatedAt = now.AddDays(-12) },
            new Article { Title = "Sạc nhanh GaN là gì và vì sao củ sạc ngày càng nhỏ", Slug = "sac-nhanh-gan-la-gi", Summary = "Vật liệu GaN giúp củ sạc nhỏ hơn, mát hơn và sạc được nhiều thiết bị cùng lúc.", Content = "GaN là vật liệu bán dẫn gallium nitride, chịu nhiệt và chuyển mạch nhanh hơn silicon truyền thống. Nhờ đó củ sạc 65W ngày nay nhỏ bằng củ sạc 20W vài năm trước, đồng thời sạc được cả laptop lẫn điện thoại. Khi mua, hãy kiểm tra chuẩn sạc nhanh mà thiết bị của bạn hỗ trợ.", ImageUrl = "/images/articles/article-3.jpg", CreatedAt = now.AddDays(-3) },
            new Article { Title = "Năm thói quen giúp pin điện thoại bền hơn", Slug = "thoi-quen-giu-pin-dien-thoai", Summary = "Giữ pin trong khoảng 20 đến 80 phần trăm và tránh nhiệt độ cao là hai thói quen quan trọng nhất.", Content = "Pin lithium bền nhất khi tránh sạc đầy và xả cạn thường xuyên. Hãy bật giới hạn sạc nếu máy hỗ trợ, tháo ốp dày khi sạc nhanh và không để máy trong xe nóng. Cập nhật hệ điều hành cũng giúp tối ưu mức tiêu thụ pin nền.", ImageUrl = "/images/articles/article-4.jpg", CreatedAt = now.AddDays(-18) });

        db.Vouchers.AddRange(
            new Voucher { Code = "WELCOME10", DiscountType = DiscountType.Percent, Value = 10, MinOrderAmount = 500_000, MaxDiscountAmount = 300_000, StartAt = now.AddDays(-7), EndAt = now.AddMonths(2), UsageLimit = 200 },
            new Voucher { Code = "TECH200K", DiscountType = DiscountType.Amount, Value = 200_000, MinOrderAmount = 3_000_000, StartAt = now.AddDays(-7), EndAt = now.AddMonths(1), UsageLimit = 100 },
            new Voucher { Code = "FREESHIP50", DiscountType = DiscountType.Amount, Value = 50_000, MinOrderAmount = 300_000, StartAt = now.AddDays(-7), EndAt = now.AddMonths(3), UsageLimit = 500 });

        var combo1 = new Combo { Name = "Combo Galaxy A55 bảo vệ toàn diện", Slug = "combo-galaxy-a55", Description = "Điện thoại Galaxy A55 kèm ốp lưng chống sốc và sạc nhanh 65W.", Price = 9_990_000, ImageUrl = "/images/combos/combo-galaxy-a55.jpg" };
        var combo2 = new Combo { Name = "Combo làm việc di động", Slug = "combo-lam-viec-di-dong", Description = "Laptop Vivobook kèm chuột không dây và pin dự phòng.", Price = 14_990_000, ImageUrl = "/images/combos/combo-lam-viec-di-dong.jpg" };
        db.Combos.AddRange(combo1, combo2);
        await db.SaveChangesAsync();
        db.ComboItems.AddRange(
            new ComboItem { ComboId = combo1.Id, ProductId = products[0].Id },
            new ComboItem { ComboId = combo1.Id, ProductId = products[18].Id },
            new ComboItem { ComboId = combo1.Id, ProductId = products[15].Id },
            new ComboItem { ComboId = combo2.Id, ProductId = products[6].Id },
            new ComboItem { ComboId = combo2.Id, ProductId = products[23].Id },
            new ComboItem { ComboId = combo2.Id, ProductId = products[17].Id });

        db.Reviews.AddRange(
            new Review { ProductId = products[0].Id, UserId = customer.Id, UserName = "Khách hàng demo", Rating = 5, Comment = "Máy mượt, màn hình đẹp, giao hàng nhanh.", CreatedAt = now.AddDays(-2) },
            new Review { ProductId = products[0].Id, UserName = "Minh Anh", Rating = 4, Comment = "Camera chụp đêm ổn, máy hơi nặng khi cầm lâu.", CreatedAt = now.AddDays(-5) },
            new Review { ProductId = products[10].Id, UserName = "Tuấn Kiệt", Rating = 5, Comment = "Chống ồn rất tốt khi làm việc ở quán cà phê.", CreatedAt = now.AddDays(-4) },
            new Review { ProductId = products[15].Id, UserName = "Hoàng Nam", Rating = 5, Comment = "Sạc laptop và điện thoại cùng lúc vẫn nhanh.", CreatedAt = now.AddDays(-1) },
            new Review { ProductId = products[2].Id, UserName = "Thu Hằng", Rating = 5, Comment = "Máy đẹp, pin dùng đủ một ngày.", CreatedAt = now.AddDays(-7) },
            new Review { ProductId = products[20].Id, UserName = "Đức Huy", Rating = 4, Comment = "Đo giấc ngủ khá chính xác, dây đeo hơi cứng.", CreatedAt = now.AddDays(-3) });

        // Đơn hàng mẫu nhiều sản phẩm để dashboard, danh sách bán chạy và
        // gợi ý thường mua cùng nhau đều có dữ liệu thật từ cơ sở dữ liệu.
        // Mỗi đơn là danh sách (chỉ số sản phẩm, số lượng).
        var sampleOrders = new[]
        {
            (new[] { (0, 1), (18, 1), (15, 1) }, OrderStatus.Completed, 1),
            (new[] { (10, 1), (17, 1) }, OrderStatus.Completed, 2),
            (new[] { (2, 1), (19, 1), (11, 1) }, OrderStatus.Completed, 3),
            (new[] { (15, 2), (16, 1) }, OrderStatus.Shipping, 1),
            (new[] { (4, 1), (12, 1) }, OrderStatus.Processing, 0),
            (new[] { (11, 1), (19, 1) }, OrderStatus.Pending, 0),
            (new[] { (0, 1), (18, 1) }, OrderStatus.Completed, 6),
            (new[] { (20, 1), (15, 1) }, OrderStatus.Cancelled, 5),
            (new[] { (5, 1), (17, 1), (12, 1) }, OrderStatus.Completed, 8),
            (new[] { (10, 1), (15, 1) }, OrderStatus.Completed, 10),
            (new[] { (0, 1), (15, 1), (16, 2) }, OrderStatus.Completed, 12),
            (new[] { (6, 1), (23, 1), (17, 1) }, OrderStatus.Completed, 9),
        };
        var seq = 1;
        foreach (var (lines, status, daysAgo) in sampleOrders)
        {
            var details = lines.Select(line => new OrderDetail
            {
                ProductId = products[line.Item1].Id,
                ProductName = products[line.Item1].Name,
                UnitPrice = products[line.Item1].EffectivePrice,
                Quantity = line.Item2
            }).ToList();
            var subtotal = details.Sum(d => d.UnitPrice * d.Quantity);
            var shipping = subtotal >= 500_000 ? 0 : 30_000;
            db.Orders.Add(new Order
            {
                Code = $"HTDEMO{seq:000}", UserId = customer.Id, CustomerName = "Khách hàng demo",
                Email = "customer@nextech.local", Phone = "0900000000", Address = "Địa chỉ demo, TP. Hồ Chí Minh",
                Subtotal = subtotal, ShippingFee = shipping, Total = subtotal + shipping,
                PaymentMethod = "COD", Status = status, CreatedAt = now.AddDays(-daysAgo).AddHours(-seq),
                Details = details
            });
            seq++;
        }
        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUser(UserManager<ApplicationUser> userManager,
        string email, string password, string fullName, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Không tạo được tài khoản demo " + email + ": " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
