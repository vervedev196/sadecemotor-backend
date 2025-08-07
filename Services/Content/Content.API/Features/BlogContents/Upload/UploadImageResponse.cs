namespace Content.API.Features.BlogContents.Upload;

public class UploadImageResponse(string url)
{
    public string Url { get; } = url;
}