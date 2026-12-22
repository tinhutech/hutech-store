using System.Globalization;
using System.Text;

namespace NexTechStore.Services;

// Tạo slug từ tên tiếng Việt: bỏ dấu, chữ thường, nối bằng dấu gạch ngang.
public static class SlugHelper
{
    public static string ToSlug(string text)
    {
        var normalized = (text ?? "").Trim().ToLowerInvariant()
            .Replace('đ', 'd').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        var lastDash = false;
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;
            if (char.IsLetterOrDigit(ch)) { sb.Append(ch); lastDash = false; }
            else if (!lastDash && sb.Length > 0) { sb.Append('-'); lastDash = true; }
        }
        return sb.ToString().Trim('-');
    }
}
