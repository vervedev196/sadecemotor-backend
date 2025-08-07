namespace Social.API.Features.Albums.AddImage;

public class AddAlbumImageResponse(string url)
{
    public string Url { get; } = url;
}