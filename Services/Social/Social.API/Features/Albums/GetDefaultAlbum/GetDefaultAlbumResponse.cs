namespace Social.API.Features.Albums.GetDefaultAlbum;

public class GetDefaultAlbumResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Brand { get; set; }
    public bool IsDefault { get; set; }
    public int TotalImages { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<GetDefaultAlbumResponseImage> Images { get; set; }
}

public class GetDefaultAlbumResponseImage
{
    public string? ImageUrl { get; set; }
}