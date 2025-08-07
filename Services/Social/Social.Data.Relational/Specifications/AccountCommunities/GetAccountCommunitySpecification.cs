using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.AccountCommunities;

public sealed class GetAccountCommunitySpecification : BaseSpecification<AccountCommunity>
{
    public GetAccountCommunitySpecification(Guid accountId, Guid communityId, params string[] includes)
    {
        Criteria = community => community.AccountId == accountId && 
                                community.CommunityId == communityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetAccountCommunitySpecification(Guid communityId, CommunityAcceptanceType acceptanceType, params string[] includes)
    {
        Criteria = community => community.CommunityId == communityId &&
                                community.AcceptanceStatus == acceptanceType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetAccountCommunitySpecification(Guid accountId, Guid communityId, CommunityAcceptanceType acceptanceType, params string[] includes)
    {
        Criteria = community => community.AccountId == accountId && 
                                community.CommunityId == communityId &&
                                community.AcceptanceStatus == acceptanceType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}