using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AppVersions;

public sealed class GetLatestAppVersionSpecification : BaseSpecification<AppVersion>
{
    public GetLatestAppVersionSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<AppVersion>(true);
        ApplyOrderByDescending(version => version.CreatedAt);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}