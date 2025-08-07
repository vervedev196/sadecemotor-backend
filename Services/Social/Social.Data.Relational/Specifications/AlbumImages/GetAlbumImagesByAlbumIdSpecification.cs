using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.AlbumImages;

public sealed class GetAlbumImagesByAlbumIdSpecification : BaseSpecification<AlbumImage>
{
    public GetAlbumImagesByAlbumIdSpecification(Guid albumId, params string[] includes)
    {
        Criteria = image => image.AlbumId == albumId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}