using SadeceMotor.Shared.Constants;

namespace SadeceMotor.Shared.Extensions;

public static class StringExtensions
{
    public static string ToAbsoluteUrl(this string? text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (text.StartsWith("http://") || text.StartsWith("https://")) return text;
        return $"{StorageConstants.StorageBaseUrl}{text}";
    }
}