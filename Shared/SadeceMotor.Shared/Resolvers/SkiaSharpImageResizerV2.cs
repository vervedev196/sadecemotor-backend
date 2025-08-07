using SkiaSharp;
using ExifLib;
using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Resolvers
{
    public static class SkiaSharpImageResizerV2
    {
        // Draw watermark with image
        public static async Task<byte[]> DrawWatermark(byte[] fileContents, CancellationToken cancellationToken,
            SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp, string watermarkPath = "Assets/sadecemotor-logo-grey.png")
        {
            var watermarkImage = await File.ReadAllBytesAsync(watermarkPath, cancellationToken);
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

        public static byte[] ResizeWithRotate(byte[] fileContents,
            int rotateDegree = 0, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp)
        {
            using var memoryStream = new MemoryStream(fileContents);
            using var sourceBitmap = SKBitmap.Decode(memoryStream);

            SKEncodedOrigin orientation = GetImageOrientation(fileContents);
            SKBitmap orientedBitmap = sourceBitmap.Oriented(orientation);
            SKBitmap finalBitmap = orientedBitmap.Rotated(rotateDegree);

            using var scaledImage = SKImage.FromBitmap(finalBitmap);
            using var data = scaledImage.Encode(imageFormat, 90);

            return data.ToArray();
        }

        public static async Task<byte[]> FetchImage(string url,
            int rotateDegree = 0, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp)
        {
            using var httpClient = new HttpClient();
            var imageStream = await httpClient.GetStreamAsync(url);
            using var memoryStream = new MemoryStream();
            await imageStream.CopyToAsync(memoryStream);
            byte[] fileContents = memoryStream.ToArray();

            using var sourceBitmap = SKBitmap.Decode(fileContents);

            SKEncodedOrigin orientation = GetImageOrientation(fileContents);
            SKBitmap orientedBitmap = sourceBitmap.Oriented(orientation);
            SKBitmap finalBitmap = orientedBitmap.Rotated(rotateDegree);

            using var scaledImage = SKImage.FromBitmap(finalBitmap);
            using var data = scaledImage.Encode(imageFormat, 90);

            return data.ToArray();
        }
        
        public static async Task<byte[]> ImageData(IFormFile file,
            int rotateDegree = 0, SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp)
        {
            return ResizeWithRotate(await file.GetBytes(), rotateDegree = rotateDegree, imageFormat = imageFormat);
        }
        
        // Helper methods
        private static async Task<byte[]> GetBytes(this IFormFile file)
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var result = stream.ToArray();
            return result;
        }
        
        private static (byte[] FileContents, int Height, int Width) Resize(byte[] fileContents, int maxWidth,
            int maxHeight,
            SKEncodedImageFormat imageFormat = SKEncodedImageFormat.Webp,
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
        
        private static SKBitmap Rotated(this SKBitmap bitmap, int rotateDegree)
        {
            int newWidth = (rotateDegree % 180 == 0) ? bitmap.Width : bitmap.Height;
            int newHeight = (rotateDegree % 180 == 0) ? bitmap.Height : bitmap.Width;

            var rotatedBitmap = new SKBitmap(newWidth, newHeight);
            using var surface = new SKCanvas(rotatedBitmap);

            surface.Clear(SKColors.Transparent);
            surface.Translate(newWidth / 2f, newHeight / 2f);
            surface.RotateDegrees(rotateDegree);
            surface.Translate(-bitmap.Width / 2f, -bitmap.Height / 2f);
            surface.DrawBitmap(bitmap, 0, 0);

            return rotatedBitmap;
        }

        private static SKBitmap Oriented(this SKBitmap bitmap, SKEncodedOrigin orientation)
        {
            switch (orientation)
            {
                case SKEncodedOrigin.RightTop:
                    return bitmap.Rotated(90);
                case SKEncodedOrigin.LeftBottom:
                    return bitmap.Rotated(270);
                case SKEncodedOrigin.BottomRight:
                    return bitmap.Rotated(180);
                default:
                    return bitmap;
            }
        }

        private static SKEncodedOrigin GetImageOrientation(byte[] fileContents)
        {
            try
            {
                using var memoryStream = new MemoryStream(fileContents);
                using var reader = new ExifReader(memoryStream);

                if (reader.GetTagValue(ExifTags.Orientation, out ushort orientation))
                {
                    return (SKEncodedOrigin)orientation;
                }
            }
            catch (ExifLibException ex)
            {
                Console.WriteLine($"EXIF verisi okunamadı: {ex.Message}");
            }

            return SKEncodedOrigin.TopLeft;
        }
    }
}