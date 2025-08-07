using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetCommunityByIdSpecification : BaseSpecification<Community>
{
    public GetCommunityByIdSpecification(Guid communityId, params string[] includes)
    {
        Criteria = community => community.CommunityId == communityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}