using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Roles;

public sealed class GetAllRolesSpecification : BaseSpecification<Role>
{
    public GetAllRolesSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Role>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}