using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.AlbumImages;

public sealed class GetAlbumImageByIdSpecification : BaseSpecification<AlbumImage>
{
    public GetAlbumImageByIdSpecification(Guid albumId, Guid albumImageId, params string[] includes)
    {
        Criteria = image => image.AlbumImageId == albumImageId && image.AlbumId == albumId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}