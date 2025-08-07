using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Interfaces;

public interface IStorage
{
    Task<string> UploadFileAsync(string directoryName, string fileName, string contentType, byte[] bytes);
    Task<string> UploadFileAsync(string directoryName, string fileName, string contentType, Stream stream);
    Task<string> UploadFileAsync(string directoryName, string fileName, IFormFile file);
    Task<string> UploadFileAsync(string directoryName, IFormFile file);
    Task<string> UploadConvertedVideoAsync(string directoryPath, string fileName, string contentType, byte[] bytes);
    Task<Stream?> DownloadFileAsync(string fileName);
}