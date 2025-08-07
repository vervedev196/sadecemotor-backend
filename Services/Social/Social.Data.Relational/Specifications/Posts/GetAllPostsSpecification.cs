using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public sealed class GetAllPostsSpecification : BaseSpecification<Post>
{
    public GetAllPostsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Post>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}