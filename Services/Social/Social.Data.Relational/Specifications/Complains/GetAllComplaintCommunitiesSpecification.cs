using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Complains;

public sealed class GetAllComplainCommunitiesSpecification:BaseSpecification<CommunityComplain>
{
    public GetAllComplainCommunitiesSpecification(Guid? communityId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<CommunityComplain>(true);

        if (communityId.HasValue)
        {
            Criteria = Criteria.And(communityComplain => communityComplain.CommunityId == communityId.Value);
        }
        
        
        ApplyNoTrack(true);
        ApplyOrderByDescending(p=>p.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}