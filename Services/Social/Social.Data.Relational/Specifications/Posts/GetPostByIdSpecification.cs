using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public sealed class GetPostByIdSpecification : BaseSpecification<Post>
{
    public GetPostByIdSpecification(Guid postId, params string[] includes)
    {
        Criteria = post => post.PostId == postId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}