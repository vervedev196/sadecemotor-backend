using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetRecommendedCommunitiesSpecification : BaseSpecification<Community>
{
    public GetRecommendedCommunitiesSpecification(Guid accountId, Guid? communityId, CommunityListType listType, int pageIndex = 1, int pageSize = 14, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Community>(true);
        if (accountId != Guid.Empty)
        {
            Criteria = community => community.OwnerId != accountId && community.AccountCommunities.All(account => account.AccountId != accountId);
        }
        
        if (communityId.HasValue)
        {
            Criteria = Criteria.And(community => community.CommunityId != communityId);
        }

        if (listType is CommunityListType.All or CommunityListType.New or CommunityListType.Newest)
        {
            ApplyOrderByDescending(community => community.CreatedUtc);
        }
        else if (listType == CommunityListType.Oldest)
        {
            ApplyOrderBy(community => community.CreatedUtc);
        }
        else if (listType == CommunityListType.FromAtoZ)
        {
            ApplyOrderBy(community => community.Name);
        }
        else if (listType == CommunityListType.FromZtoA)
        {
            ApplyOrderByDescending(community => community.Name);
        }
        else if (listType == CommunityListType.Popular)
        {
            ApplyOrderByDescending(community => community.AccountCommunities.Count(ac => ac.AcceptanceStatus == CommunityAcceptanceType.Accepted));
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}