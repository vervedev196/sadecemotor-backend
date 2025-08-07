namespace Social.API.Features.Albums.GetAll;

public class GetAllAlbumsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Brand { get; set; }
    public bool IsDefault { get; set; }
    public int TotalImages { get; set; }
    public string CoverUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}