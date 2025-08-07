using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.AccountAttributes;

public sealed class GetAllAccountAttributesSpecification : BaseSpecification<Entities.AccountAttributes>
{
    public GetAllAccountAttributesSpecification(params string[] includes)
    {
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}