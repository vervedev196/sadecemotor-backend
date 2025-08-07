using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Albums;

public sealed class GetAlbumByNameSpecification : BaseSpecification<Album>
{
    public GetAlbumByNameSpecification(Guid accountId, string name, params string[] includes)
    {
        Criteria = album => album.AccountId == accountId &&
                            album.Name == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}