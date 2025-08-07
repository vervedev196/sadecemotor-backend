using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public sealed class GetPostsByAccountIdSpecification : BaseSpecification<Post>
{
    public GetPostsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = post => post.AccountId == accountId || (post.Comments != null && post.Comments.Any(c => c.AccountId == accountId));

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}