using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetAllCommunitiesSpecification : BaseSpecification<Community>
{
    public GetAllCommunitiesSpecification(CommunityListType listType, int pageIndex = 1, int pageSize = 14, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Community>(true);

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

        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetAllCommunitiesSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Community>(true);
        ApplyOrderByDescending(community => community.CreatedUtc);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}