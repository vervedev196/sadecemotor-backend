using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Claims;

public class GetClaimByIdSpecification : BaseSpecification<Claim>
{
    public GetClaimByIdSpecification(Guid id, params string[] includes)
    {
        Criteria = claim => claim.ClaimId == id;

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}