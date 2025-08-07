using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AppVersions;

public sealed class GetAppVersionByIdSpecification : BaseSpecification<AppVersion>
{
    public GetAppVersionByIdSpecification(Guid id, params string[] includes)
    {
        Criteria = version => version.AppVersionId == id;
        ApplyOrderByDescending(version => version.CreatedAt);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}