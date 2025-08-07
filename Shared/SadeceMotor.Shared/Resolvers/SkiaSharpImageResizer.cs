using SkiaSharp;

namespace SadeceMotor.Shared.Resolvers;

public static class SkiaSharpImageResizer
{
    public static byte[] DrawWatermark(byte[] fileContents, byte[] watermarkImage, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp)
    {
        using var memoryStream = new MemoryStream(fileContents);
        using var mainBitmap = SKBitmap.Decode(memoryStream);
        using var image = SKImage.FromBitmap(mainBitmap);
        using var surface = SKSurface.Create(new SKImageInfo(mainBitmap.Width, mainBitmap.Height));
        using var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.DrawImage(image, 0, 0);
        var watermarkWidth = (int)(mainBitmap.Width * 0.80);
        var watermarkHeight = (int)(mainBitmap.Height * 0.15);
        var resizedWatermark = Resize(watermarkImage, watermarkWidth, watermarkHeight, SKEncodedImageFormat.Png);
        using var watermarkBitmap = SKBitmap.Decode(resizedWatermark.FileContents);
        using var compose = SKImage.FromBitmap(watermarkBitmap);
        var watermarkX = (mainBitmap.Width - watermarkBitmap.Width) / 2;
        var watermarkY = (mainBitmap.Height - watermarkBitmap.Height) / 2;
        canvas.DrawImage(compose, watermarkX, watermarkY);
        using var data = surface.Snapshot().Encode(imageFormat, 90);
        return data.ToArray();
    }

    public static byte[] DrawWatermark(byte[] fileContents, string watermarkText, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp)
    {
        using var ms = new MemoryStream(fileContents);
        using var sourceBitmap = SKBitmap.Decode(ms);
        using var image = SKImage.FromBitmap(sourceBitmap);
        using var surface = SKSurface.Create(new SKImageInfo(sourceBitmap.Width, sourceBitmap.Height));
        using var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.DrawImage(image, 0, 0);
        using var paint = new SKPaint();
        paint.Color = new SKColor(237, 85, 40, 150);
        paint.TextSize = 100;
        paint.IsAntialias = true;
        paint.Style = SKPaintStyle.Fill;
        canvas.DrawText(watermarkText, 100, 100, paint);
        using var data = surface.Snapshot().Encode(imageFormat, 90);
        return data.ToArray();
    }

    public static (byte[] FileContents, int Height, int Width) Resize(string file, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp, SKFilterQuality quality = SKFilterQuality.None)
    {
        using var fileStream = File.OpenRead(file);
        using var memoryStream = new MemoryStream();
        fileStream.CopyTo(memoryStream);
        return Resize(memoryStream.ToArray(), imageFormat, quality);
    }

    public static (byte[] FileContents, int Height, int Width) Resize(string file, int maxWidth, int maxHeight, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp,
        SKFilterQuality quality = SKFilterQuality.None)
    {
        using var fileStream = File.OpenRead(file);
        using var memoryStream = new MemoryStream();
        fileStream.CopyTo(memoryStream);
        return Resize(memoryStream.ToArray(), maxWidth, maxHeight, imageFormat, quality);
    }

    public static (byte[] FileContents, int Height, int Width) Resize(byte[] fileContents, int maxWidth, int maxHeight, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp,
        SKFilterQuality quality = SKFilterQuality.None)
    {
        using var memoryStream = new MemoryStream(fileContents);
        using var sourceBitmap = SKBitmap.Decode(memoryStream);

        var widthRatio = (float)maxWidth / (float)sourceBitmap.Width;
        var heightRatio = (float)maxHeight / (float)sourceBitmap.Height;
        var aspectRatio = Math.Min(widthRatio, heightRatio);
        var width = (int)(sourceBitmap.Width * aspectRatio);
        var height = (int)(sourceBitmap.Height * aspectRatio);

        using var scaledBitmap = sourceBitmap.Resize(new SKImageInfo(width, height), quality);
        using var scaledImage = SKImage.FromBitmap(scaledBitmap);
        using var data = scaledImage.Encode(imageFormat, 90);

        return (data.ToArray(), height, width);
    }

    public static (byte[] FileContents, int Height, int Width) Resize(byte[] fileContents, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp, SKFilterQuality quality = SKFilterQuality.None)
    {
        using var memoryStream = new MemoryStream(fileContents);
        using var memoryStreamCopy = new MemoryStream(fileContents);
        using var sourceBitmap = SKBitmap.Decode(memoryStream);
        using var inputStream = new SKManagedStream(memoryStreamCopy);
        using var codec = SKCodec.Create(inputStream);
        using var orientedSourceBitmap = HandleOrientation(sourceBitmap, codec.EncodedOrigin);

        using var scaledBitmap = orientedSourceBitmap.Resize(new SKImageInfo(orientedSourceBitmap.Width, orientedSourceBitmap.Height), quality);
        using var scaledImage = SKImage.FromBitmap(scaledBitmap);
        using var data = scaledImage.Encode(imageFormat, 90);

        return (data.ToArray(), orientedSourceBitmap.Height, orientedSourceBitmap.Width);
    }
    
    public static (byte[] FileContents, int Height, int Width) ResizeWithRotate(string file, int rotateDegree = 0, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp,
        SKFilterQuality quality = SKFilterQuality.None)
    {
        using var fileStream = File.OpenRead(file);
        using var memoryStream = new MemoryStream();
        fileStream.CopyTo(memoryStream);
        return ResizeWithRotate(memoryStream.ToArray(), rotateDegree, imageFormat, quality);
    }
    
    public static (byte[] FileContents, int Height, int Width) ResizeWithRotate(byte[] fileContents, int rotateDegree = 0, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp,
        SKFilterQuality quality = SKFilterQuality.None)
    {
        using var memoryStream = new MemoryStream(fileContents);
        using var memoryStreamCopy = new MemoryStream(fileContents);
        using var sourceBitmap = SKBitmap.Decode(memoryStream);
        using var inputStream = new SKManagedStream(memoryStreamCopy);
        using var codec = SKCodec.Create(inputStream);
        using var orientedSourceBitmap = HandleOrientation(sourceBitmap, codec.EncodedOrigin);
        using var scaledBitmap = orientedSourceBitmap.Resize(new SKImageInfo(orientedSourceBitmap.Width, orientedSourceBitmap.Height), quality);

        using var rotatedBitmap = RotateBitmap(scaledBitmap, rotateDegree);

        using var scaledImage = SKImage.FromBitmap(rotatedBitmap);
        using var data = scaledImage.Encode(imageFormat, 90);

        return (data.ToArray(), orientedSourceBitmap.Height, orientedSourceBitmap.Width);
    }
    
    public static SKBitmap RotateBitmap(SKBitmap bitmap, int rotateDegree)
    {
        int width, height;
        if (rotateDegree % 180 == 0)
        {
            width = bitmap.Width;
            height = bitmap.Height;
        }
        else
        {
            width = bitmap.Height;
            height = bitmap.Width;
        }
        var center = new SKPoint(bitmap.Width / 2f, bitmap.Height / 2f);
        var rotatedBitmap = new SKBitmap(width, height);
        using var surface = new SKCanvas(rotatedBitmap);
        surface.Translate(center.X, center.Y);
        surface.RotateDegrees(rotateDegree);
        surface.Translate(-center.X, -center.Y);
        surface.DrawBitmap(bitmap, 0, 0);

        return rotatedBitmap;
    }

    public static SKBitmap HandleOrientation(SKBitmap bitmap, SKEncodedOrigin orientation)
    {
        SKBitmap rotated;
        switch (orientation)
        {
            case SKEncodedOrigin.BottomRight:

                using (var surface = new SKCanvas(bitmap))
                {
                    surface.RotateDegrees(180, bitmap.Width / 2, bitmap.Height / 2);
                    surface.DrawBitmap(bitmap.Copy(), 0, 0);
                }

                return bitmap;

            case SKEncodedOrigin.RightTop:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);

                using (var surface = new SKCanvas(rotated))
                {
                    surface.Translate(rotated.Width, 0);
                    surface.RotateDegrees(90);
                    surface.DrawBitmap(bitmap, 0, 0);
                }

                return rotated;

            case SKEncodedOrigin.LeftBottom:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);

                using (var surface = new SKCanvas(rotated))
                {
                    surface.Translate(0, rotated.Height);
                    surface.RotateDegrees(270);
                    surface.DrawBitmap(bitmap, 0, 0);
                }

                return rotated;

            default:
                return bitmap;
        }
    }
}