namespace Social.API.Features.Albums.GetDefaultAlbumByAccountId;

public class GetDefaultAlbumByAccountIdResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Brand { get; set; }
    public List<GetDefaultAlbumByAccountIdImage> Images { get; set; }
}

public class GetDefaultAlbumByAccountIdImage
{
    public Guid Id { get; set; }
    public string? ImageUrl { get; set; }
}