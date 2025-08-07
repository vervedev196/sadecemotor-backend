using MimeKit;
using SadeceMotor.Shared.Extensions;
using SkiaSharp;

namespace SadeceMotor.Shared.Resolvers;

public static class CertificateResolver
{
    private const int DescriptionMaxWidth = 998;
    private const int SignMaxWidth = 353;
    private const int BodyMaxY = 633;
    private const int Padding = 176;
    private const string TextColor = "#010101";
    private const string DefaultFontName = "Arial";
    private const string UserNameFontName = "Dancing Script";

    public static async Task<MemoryStream> CreateCertificateStreamAsync(
        string header,
        string userFullName,
        string trainerName,
        string trainerTitle,
        string subTitle = "Eğitimi başarıyla tamamladınız!",
        string headText = "Belge Sahibi",
        string leftText = "Sadece Motor")
    {
        var imageUrl = "/academy/certificate/empty/certificate_empty.png".ToAbsoluteUrl();
        using var client = new HttpClient();
        var imageBytes = await client.GetByteArrayAsync(imageUrl);
        using var ms = new MemoryStream(imageBytes);
        using var skImage = SKImage.FromEncodedData(ms);
        using var skBitmap = SKBitmap.FromImage(skImage);
        using var canvas = new SKCanvas(skBitmap);

        var yPosition = 193f;
        yPosition = canvas.WriteTextHeader(header, skBitmap, yPosition);
        yPosition = canvas.WriteTextSubHeader(subTitle, skBitmap, yPosition, 8);
        var headTextHeight = headText.TextHeight(DefaultFontName, 36, SKFontStyle.Normal, DescriptionMaxWidth);
        var nameTextHeight = userFullName.TextHeight(DefaultFontName, 68, SKFontStyle.Normal, DescriptionMaxWidth);
        yPosition += (BodyMaxY - yPosition - headTextHeight - nameTextHeight) / 2;
        yPosition = canvas.WriteTextDescriptionHeader(headText, skBitmap, yPosition);
        yPosition = canvas.WriteTextName(userFullName, skBitmap, yPosition);
        //yPosition = canvas.WriteTextDescriptionFooter("Yaz okulu tarafından 1 Temmuz - 31 Ağustos Tarihleri arasında verilen tüm dersleri başarıyla tamamlayarak bu belgeyi almaya hak kazandınız.", skBitmap, yPosition);

        canvas.WriteTextLeftSignName(leftText, skBitmap);
        canvas.WriteTextRightSignName(trainerName, skBitmap);
        canvas.WriteTextRightSignTitle(trainerTitle, skBitmap);

        var outputStream = new MemoryStream();
        using var image = SKImage.FromBitmap(skBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Webp, 90);
        data.SaveTo(outputStream);

        outputStream.Position = 0;
        return outputStream;
    }

    private static float WriteText(this SKCanvas canvas, string text, SKBitmap bitmap, float y, string fontFamily, float textSize, SKFontStyle fontStyle, SKTypeface typeface, SKColor color,
        int maxWidth, int spacing = 0, SKTextAlign align = SKTextAlign.Center)
    {
        var paint = new SKPaint
        {
            Color = color,
            TextSize = textSize,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName(fontFamily, fontStyle)
        };

        // FontMetrics kullanımı
        var fontMetrics = paint.FontMetrics;
        var lineHeight = fontMetrics.Descent - fontMetrics.Ascent; // Satır yüksekliği

        var lines = text.WrapText(paint, maxWidth);

        foreach (var line in lines)
        {
            float x = align switch
            {
                SKTextAlign.Center => (bitmap.Width - paint.MeasureText(line)) / 2, // Ortalamak için
                SKTextAlign.Left => Padding + ((SignMaxWidth - paint.MeasureText(text)) / 2),
                SKTextAlign.Right => bitmap.Width - Padding - paint.MeasureText(text) - ((SignMaxWidth - paint.MeasureText(text)) / 2),
                _ => throw new ArgumentOutOfRangeException(nameof(align), "Unsupported alignment")
            };
            var adjustedY = y - fontMetrics.Ascent; // Baseline düzeltme
            canvas.DrawText(line, x, adjustedY, paint);
            y += lineHeight + 8; // Satır yüksekliği ve satır aralığı
        }

        return y + spacing;
    }

    private static float TextHeight(this string text, string fontFamily, float textSize, SKFontStyle fontStyle, int maxWidth)
    {
        float height = 0;
        var paint = new SKPaint
        {
            TextSize = textSize,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName(fontFamily, fontStyle)
        };

        // FontMetrics kullanımı
        var fontMetrics = paint.FontMetrics;
        var lineHeight = fontMetrics.Descent - fontMetrics.Ascent; // Satır yüksekliği

        var lines = text.WrapText(paint, maxWidth);

        foreach (var line in lines)
        {
            var adjustedY = height - fontMetrics.Ascent;
            height += lineHeight + 8; // Satır yüksekliği ve satır aralığı
        }

        return height;
    }


    private static List<string> WrapText(this string text, SKPaint paint, float maxWidth)
    {
        var words = text.Split(' ');
        var lines = new List<string>();
        var currentLine = "";

        foreach (var word in words)
        {
            var testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
            var width = paint.MeasureText(testLine);

            if (width <= maxWidth)
            {
                currentLine = testLine;
            }
            else
            {
                if (!string.IsNullOrEmpty(currentLine))
                {
                    lines.Add(currentLine);
                }

                currentLine = word;
            }
        }

        if (!string.IsNullOrEmpty(currentLine))
        {
            lines.Add(currentLine);
        }

        return lines;
    }

    public static float WriteTextHeader(this SKCanvas canvas, string text, SKBitmap bitmap, float y, int spacing = 0)
    {
        return canvas.WriteText(text, bitmap, y + spacing, DefaultFontName, 48, SKFontStyle.Bold, SKTypeface.Default, SKColor.Parse(TextColor), DescriptionMaxWidth, spacing);
    }

    public static float WriteTextSubHeader(this SKCanvas canvas, string text, SKBitmap bitmap, float y, int spacing)
    {
        return canvas.WriteText(text, bitmap, y + spacing, DefaultFontName, 36, SKFontStyle.Normal, SKTypeface.Default, SKColor.Parse(TextColor), DescriptionMaxWidth, spacing);
    }

    public static float WriteTextDescriptionHeader(this SKCanvas canvas, string text, SKBitmap bitmap, float y, int spacing = 0)
    {
        return canvas.WriteText(text, bitmap, y + spacing, DefaultFontName, 36, SKFontStyle.Normal, SKTypeface.Default, SKColor.Parse(TextColor), DescriptionMaxWidth, spacing);
    }

    public static float WriteTextName(this SKCanvas canvas, string text, SKBitmap bitmap, float y, int spacing = 0)
    {
        return canvas.WriteText(text, bitmap, y + spacing, UserNameFontName, 68, SKFontStyle.Italic, SKTypeface.Default, SKColor.Parse(TextColor), DescriptionMaxWidth, spacing);
    }

    public static float WriteTextDescriptionFooter(this SKCanvas canvas, string text, SKBitmap bitmap, float y, int spacing = 0)
    {
        return canvas.WriteText(text, bitmap, y + spacing, DefaultFontName, 24, SKFontStyle.Normal, SKTypeface.Default, SKColor.Parse(TextColor), DescriptionMaxWidth, spacing);
    }

    public static void WriteTextLeftSignName(this SKCanvas canvas, string text, SKBitmap bitmap)
    {
        canvas.WriteText(text, bitmap, 672, DefaultFontName, 32, SKFontStyle.Bold, SKTypeface.Default, SKColor.Parse(TextColor), SignMaxWidth, 0, SKTextAlign.Left);
    }

    public static void WriteTextLeftSignTitle(this SKCanvas canvas, string text, SKBitmap bitmap)
    {
        canvas.WriteText(text, bitmap, 736, DefaultFontName, 24, SKFontStyle.Normal, SKTypeface.Default, SKColor.Parse(TextColor), SignMaxWidth, 0, SKTextAlign.Left);
    }

    public static void WriteTextRightSignName(this SKCanvas canvas, string text, SKBitmap bitmap)
    {
        canvas.WriteText(text, bitmap, 672, DefaultFontName, 24, SKFontStyle.Bold, SKTypeface.Default, SKColor.Parse(TextColor), SignMaxWidth, 0, SKTextAlign.Right);
    }

    public static void WriteTextRightSignTitle(this SKCanvas canvas, string text, SKBitmap bitmap)
    {
        canvas.WriteText(text, bitmap, 700, DefaultFontName, 24, SKFontStyle.Normal, SKTypeface.Default, SKColor.Parse(TextColor), SignMaxWidth, 0, SKTextAlign.Right);
    }
}