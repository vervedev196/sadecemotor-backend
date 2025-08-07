namespace Social.API.Features.Albums.GetById;

public class GetAlbumByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Brand { get; set; }
    public bool IsDefault { get; set; }
    public int TotalImages { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<GetAlbumByIdResponseImage> Images { get; set; }
}

public class GetAlbumByIdResponseImage
{
    public Guid Id { get; set; }
    public string? ImageUrl { get; set; }
}