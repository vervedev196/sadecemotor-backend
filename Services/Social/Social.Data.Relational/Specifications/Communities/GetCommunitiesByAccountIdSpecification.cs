using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetCommunitiesByAccountIdSpecification : BaseSpecification<Community>
{
    public GetCommunitiesByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = community => community.AccountCommunities.Any(ac => ac.AccountId == accountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetCommunitiesByAccountIdSpecification(Guid accountId, CommunityAcceptanceType status,  params string[] includes)
    {
        Criteria = community => community.AccountCommunities.Any(ac => ac.AccountId == accountId && ac.AcceptanceStatus == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}