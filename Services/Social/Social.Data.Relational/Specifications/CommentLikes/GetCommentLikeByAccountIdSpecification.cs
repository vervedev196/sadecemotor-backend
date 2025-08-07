using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.CommentLikes;

public sealed class GetCommentLikeByAccountIdSpecification : BaseSpecification<CommentLike>
{
    public GetCommentLikeByAccountIdSpecification(Guid accountId, Guid commentId, params string[] includes)
    {
        Criteria = like => like.AccountId == accountId && like.CommentId == commentId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}