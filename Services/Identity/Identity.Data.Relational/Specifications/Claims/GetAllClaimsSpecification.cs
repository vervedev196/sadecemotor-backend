using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Claims
{
    public class GetAllClaimsSpecification : BaseSpecification<Claim>
    {
        public GetAllClaimsSpecification(params string[] includes)
        {
            Criteria = PredicateBuilder.New<Claim>(true);

            ApplyNoTrack(true);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }

        public GetAllClaimsSpecification(List<Guid> claims, params string[] includes)
        {
            Criteria = claim => claims.Contains(claim.ClaimId);

            ApplyNoTrack(true);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
