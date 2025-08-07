using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SadeceMotor.Shared.Interfaces;

namespace SadeceMotor.Shared.Services;

public class S3StorageService(IAmazonS3 amazonS3, IConfiguration configuration) : IStorage
{
    private readonly string? _bucket = configuration.GetValue<string>("AWS:S3:Bucket");

    public async Task<string> UploadFileAsync(string directoryPath, string fileName, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var extension = Path.GetExtension(file.FileName);
        var imagePath = $"{directoryPath}/{fileName}{extension}";
        var objectRequest = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = imagePath,
            InputStream = stream
        };

        objectRequest.Metadata.Add("Content-Type", file.ContentType);
        var result = await amazonS3.PutObjectAsync(objectRequest);

        if (result.HttpStatusCode == HttpStatusCode.OK)
        {
            return $"/{imagePath}";
        }

        return string.Empty;
    }
    
    public async Task<string> UploadFileAsync(string directoryPath, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var photoGuid = Guid.NewGuid();
        var extension = Path.GetExtension(file.FileName);
        var imagePath = $"{directoryPath}/{photoGuid}{extension}";
        var objectRequest = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = imagePath,
            InputStream = stream
        };

        objectRequest.Metadata.Add("Content-Type", file.ContentType);
        var result = await amazonS3.PutObjectAsync(objectRequest);

        if (result.HttpStatusCode == HttpStatusCode.OK)
        {
            return $"/{imagePath}";
        }

        return string.Empty;
    }
    
    public async Task<string> UploadConvertedVideoAsync(string directoryPath, string fileName, string contentType, byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        var imagePath = $"{directoryPath}/{fileName}";
        var objectRequest = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = imagePath,
            InputStream = stream
        };

        objectRequest.Metadata.Add("Content-Type", contentType);
        var result = await amazonS3.PutObjectAsync(objectRequest);

        return result.HttpStatusCode == HttpStatusCode.OK ? imagePath : string.Empty;
    }
    
    public async Task<string> UploadFileAsync(string directoryPath, string fileName, string contentType, byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        var extension = Path.GetExtension(fileName);
        var imagePath = $"{directoryPath}/{fileName}";
        var objectRequest = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = imagePath,
            InputStream = stream
        };

        objectRequest.Metadata.Add("Content-Type", contentType);
        var result = await amazonS3.PutObjectAsync(objectRequest);

        if (result.HttpStatusCode == HttpStatusCode.OK)
        {
            return $"/{imagePath}";
        }

        return string.Empty;
    }

    public async Task<string> UploadFileAsync(string directoryName, string fileName, string contentType, Stream stream)
    {
        byte[] bytes;
        using (var memoryStream = new MemoryStream())
        {
            await stream.CopyToAsync(memoryStream);
            bytes = memoryStream.ToArray();
        }
        
        return await UploadFileAsync(directoryName, fileName, contentType, bytes);
    }

    public async Task<Stream?> DownloadFileAsync(string fileName)
    {
        var file = await amazonS3.GetObjectAsync(_bucket, fileName);
        return file?.ResponseStream;
    }

    private S3CannedACL GetPermission()
    {
#if DEBUG
        var environment = "Debug";
#else
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ??
                          Environment.GetEnvironmentVariable("RELEASE_TYPE");
#endif
        if (environment == "PreProduction")
        {
            return null;
        }
        var result = environment == "Production" ? S3CannedACL.Private : S3CannedACL.PublicRead;
        return result;
    }
}