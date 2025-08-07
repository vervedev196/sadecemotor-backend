namespace Social.API.Features.Posts.Upload;

public class UploadImageResponse(string url)
{
    public string Url { get; } = url;
}