using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class AlbumImage : IEntity, ISoftDelete
{
    public Guid AlbumImageId { get; protected set; }
    public Guid AlbumId { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedUtc { get; set; }
    
    public virtual Album? Album { get; protected set; }

    private AlbumImage()
    {
        
    }

    public AlbumImage(Guid albumId, string? imageUrl)
    {
        AlbumImageId = Guid.NewGuid();
        AlbumId = albumId;
        ImageUrl = imageUrl;
    }
}