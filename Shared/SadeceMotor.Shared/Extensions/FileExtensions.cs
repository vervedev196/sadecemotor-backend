using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Extensions
{
    public static class FileExtensions
    {
        public static bool FileIsImage(this IFormFile? formFile)
        {
            List<string> acceptableExtensions = [".png", ".jpg", ".jpeg", ".webp", "gif", "jfif"];
            var extension = Path.GetExtension(formFile?.FileName);
            return acceptableExtensions.Contains(extension ?? "");
        }

        public static async Task<byte[]> FileGetByte(this IFormFile formFile)
        {
            using var stream = new MemoryStream();
            await formFile.CopyToAsync(stream);
            var result = stream.ToArray();
            return result;
        }
        
        public static bool IsVideo(this IFormFile? formFile)
        {
            List<string> acceptableExtensions = [".mp4", ".avi", ".flv", ".wmv", ".mov", ".3gp", ".mkv"];
            var extension = Path.GetExtension(formFile?.FileName);
            return acceptableExtensions.Contains(extension ?? "");
        }
    }
}
