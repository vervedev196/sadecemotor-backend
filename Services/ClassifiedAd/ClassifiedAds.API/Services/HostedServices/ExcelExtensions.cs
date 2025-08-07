using OfficeOpenXml;

namespace ClassifiedAds.API.Services.HostedServices;

public static class ExcelExtensions
{
    public static int? GetInt(this ExcelRangeBase cell)
    {
        var text = cell?.Text?.Trim();
        if (int.TryParse(text, out int result))
        {
            return result;
        }

        return null;
    }

    public static string? GetText(this ExcelRangeBase cell)
    {
        var text = cell?.Text?.Trim();
        if (string.IsNullOrEmpty(text) || text == "?")
        {
            return null;
        }

        return text;
    }
}