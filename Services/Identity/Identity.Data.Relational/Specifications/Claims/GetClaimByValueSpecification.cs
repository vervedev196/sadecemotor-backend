using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Claims;

public class GetClaimByValueSpecification : BaseSpecification<Claim>
{
    public GetClaimByValueSpecification(string value, params string[] includes)
    {
        Criteria = claim => claim.Value == value;

        ApplyNoTrack(true);

        foreach (var include in includes) AddInclude(include);
    }
}