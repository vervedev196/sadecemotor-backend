using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetMyCommunitiesSpecification : BaseSpecification<Community>
{
    public GetMyCommunitiesSpecification(Guid accountId, CommunityListType listType, bool includePending = false, int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        if (includePending)
        {
            Criteria = community => community.AccountCommunities.Any(ac => ac.AccountId == accountId && ac.AcceptanceStatus != CommunityAcceptanceType.Rejected);    
        }
        else
        {
            Criteria = community => community.AccountCommunities.Any(ac => ac.AccountId == accountId && ac.AcceptanceStatus == CommunityAcceptanceType.Accepted);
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
            ApplyOrderByDescending(community => community.AccountCommunities.Count);
        }
        
        ApplyNoTrack(true);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}