using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public sealed class HasNewPostsSpecification : BaseSpecification<Post>
{
    public HasNewPostsSpecification(DateTime from, params string[] includes)
    {
        Criteria = post => post.CreatedUtc >= from;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}