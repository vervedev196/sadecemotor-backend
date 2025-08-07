using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Comments;

public sealed class GetCommentByEventPostIdSpecification : BaseSpecification<Comment>
{
    public GetCommentByEventPostIdSpecification(Guid eventPostId, params string[] includes)
    {
        Criteria = comment => comment.EventPostId == eventPostId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetCommentByEventPostIdSpecification(Guid eventPostId, Guid commentId, params string[] includes)
    {
        Criteria = comment => comment.EventPostId == eventPostId &&
                              comment.CommentId == commentId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}