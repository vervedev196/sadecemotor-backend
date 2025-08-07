using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.PostLikes;

public sealed class GetPostLikeByAccountIdSpecification : BaseSpecification<PostLike>
{
    public GetPostLikeByAccountIdSpecification(Guid accountId, Guid postId, params string[] includes)
    {
        Criteria = like => like.AccountId == accountId && 
                           like.PostId == postId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}