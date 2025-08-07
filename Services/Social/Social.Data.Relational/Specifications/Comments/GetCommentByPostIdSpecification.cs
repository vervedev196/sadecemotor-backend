using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Comments;

public sealed class GetCommentByPostIdSpecification : BaseSpecification<Comment>
{
    public GetCommentByPostIdSpecification(Guid postId, params string[] includes)
    {
        Criteria = comment => comment.PostId == postId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetCommentByPostIdSpecification(Guid postId, Guid commentId, params string[] includes)
    {
        Criteria = comment => comment.PostId == postId &&
                              comment.CommentId == commentId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}