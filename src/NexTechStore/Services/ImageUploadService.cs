namespace NexTechStore.Services;

// Tải ảnh trong quản trị: chỉ nhận JPG, PNG, WebP tối đa 3 MB.
// Kiểm tra ở máy chủ gồm đuôi file, loại nội dung và chữ ký đầu file,
// tên file sinh tự động để tránh trùng và tránh đường dẫn nguy hiểm.
public interface IImageUploadService
{
    Task<(string? Path, string? Error)> SaveAsync(IFormFile file, string group);
    void DeleteIfUploaded(string? imageUrl);
}

public class ImageUploadService : IImageUploadService
{
    public const long MaxBytes = 3 * 1024 * 1024;
    private readonly IWebHostEnvironment _env;
    public ImageUploadService(IWebHostEnvironment env) => _env = env;

    private static readonly Dictionary<string, string[]> Allowed = new()
    {
        [".jpg"] = new[] { "image/jpeg" },
        [".jpeg"] = new[] { "image/jpeg" },
        [".png"] = new[] { "image/png" },
        [".webp"] = new[] { "image/webp" }
    };

    public async Task<(string? Path, string? Error)> SaveAsync(IFormFile file, string group)
    {
        if (file.Length == 0) return (null, "File ảnh đang trống.");
        if (file.Length > MaxBytes) return (null, "Ảnh vượt quá dung lượng tối đa 3 MB.");
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.TryGetValue(extension, out var contentTypes)
            || !contentTypes.Contains(file.ContentType.ToLowerInvariant()))
            return (null, "Chỉ nhận ảnh JPG, PNG hoặc WebP.");

        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (!HasValidSignature(extension, header, read))
            return (null, "File không phải ảnh JPG, PNG hoặc WebP hợp lệ.");
        stream.Position = 0;

        var safeGroup = group is "products" or "banners" or "articles" or "combos" or "categories" ? group : "products";
        var folder = Path.Combine(_env.WebRootPath, "uploads", safeGroup);
        Directory.CreateDirectory(folder);
        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);
        await using (var output = File.Create(fullPath))
            await stream.CopyToAsync(output);
        return ($"/uploads/{safeGroup}/{fileName}", null);
    }

    private static bool HasValidSignature(string extension, byte[] header, int read)
    {
        if (extension is ".jpg" or ".jpeg")
            return read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        if (extension == ".png")
            return read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        if (extension == ".webp")
            return read >= 12
                && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
                && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P';
        return false;
    }

    // Chỉ xóa ảnh do quản trị tải lên trong wwwroot/uploads,
    // không bao giờ xóa ảnh minh họa dùng chung trong wwwroot/images.
    public void DeleteIfUploaded(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)
            || !imageUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)) return;
        var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
        var fullPath = Path.GetFullPath(Path.Combine(_env.WebRootPath,
            imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
        if (!fullPath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return;
        if (File.Exists(fullPath)) File.Delete(fullPath);
    }
}
