using Identity.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Roles;

public sealed class GetRoleByIdSpecification : BaseSpecification<Role>
{
    public GetRoleByIdSpecification(Guid roleId, params string[] includes)
    {
        Criteria = role => role.Id == roleId;

        ApplyNoTrack(true);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}