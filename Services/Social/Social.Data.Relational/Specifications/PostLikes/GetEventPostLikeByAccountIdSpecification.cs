using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.PostLikes;

public sealed class GetEventPostLikeByAccountIdSpecification : BaseSpecification<PostLike>
{
    public GetEventPostLikeByAccountIdSpecification(Guid accountId, Guid eventPostId, params string[] includes)
    {
        Criteria = like => like.AccountId == accountId && 
                           like.EventPostId == eventPostId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}