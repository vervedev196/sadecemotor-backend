using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Communities;

public sealed class GetCommunityByNameSpecification : BaseSpecification<Community>
{
    public GetCommunityByNameSpecification(string name, params string[] includes)
    {
        Criteria = community => community.Name.ToLower() == name;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}