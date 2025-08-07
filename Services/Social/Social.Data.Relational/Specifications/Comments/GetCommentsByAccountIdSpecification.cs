using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Comments;

public sealed class GetCommentsByAccountIdSpecification : BaseSpecification<Comment>
{
    public GetCommentsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = comment => comment.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}