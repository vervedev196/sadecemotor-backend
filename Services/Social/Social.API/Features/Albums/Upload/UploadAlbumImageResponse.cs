namespace Social.API.Features.Albums.Upload;

public class UploadAlbumImageResponse(string url)
{
    public string Url { get; } = url;
}