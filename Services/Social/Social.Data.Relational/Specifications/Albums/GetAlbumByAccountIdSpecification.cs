using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Albums;

public sealed class GetAlbumByAccountIdSpecification : BaseSpecification<Album>
{
    public GetAlbumByAccountIdSpecification(Guid accountId, Guid albumId, params string[] includes)
    {
        Criteria = album => album.AlbumId == albumId &&
                            album.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}