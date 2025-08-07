using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Albums;

public sealed class GetDefaultAlbumByAccountIdSpecification : BaseSpecification<Album>
{
    public GetDefaultAlbumByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = album => album.AccountId == accountId && album.IsDefault;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}