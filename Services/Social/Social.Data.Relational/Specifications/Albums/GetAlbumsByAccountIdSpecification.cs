using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Albums;

public sealed class GetAlbumsByAccountIdSpecification : BaseSpecification<Album>
{
    public GetAlbumsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = album => album.AccountId == accountId;

        ApplyNoTrack(true);
        ApplyOrderByDescending(album => album.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}