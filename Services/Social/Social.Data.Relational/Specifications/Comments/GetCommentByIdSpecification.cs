using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Comments;

public sealed class GetCommentByIdSpecification : BaseSpecification<Comment>
{
    public GetCommentByIdSpecification(Guid commentId, params string[] includes)
    {
        Criteria = comment => comment.CommentId == commentId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}