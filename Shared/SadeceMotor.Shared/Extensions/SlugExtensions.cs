using System.Text.RegularExpressions;

namespace SadeceMotor.Shared.Extensions;

public static class SlugExtensions
{
    public static string GenerateSlug(this string? text)
    {
        if (text is null) return string.Empty;
        // Türkçe karakterleri İngilizce karşılıkları ile değiştir
        var chars = new string[] { "ç", "Ç", "ğ", "Ğ", "ı", "İ", "ö", "Ö", "ş", "Ş", "ü", "Ü" };
        var replacements = new string[] { "c", "c", "g", "g", "i", "i", "o", "o", "s", "s", "u", "u" };

        for (var i = 0; i < chars.Length; i++)
        {
            text = text.Replace(chars[i], replacements[i]);
        }

        // Boşlukları ve özel karakterleri '-' ile değiştir
        text = Regex.Replace(text, @"\s+", "-").ToLower();

        // Sadece harf, rakam ve '-' karakterlerini kabul et, gerisini sil
        text = Regex.Replace(text, @"[^a-z0-9\-]", "");

        return text;
    }
}