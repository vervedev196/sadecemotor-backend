using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.PostLikes;

public sealed class GetEventPostLikeByEventPostIdSpecification : BaseSpecification<PostLike>
{
    public GetEventPostLikeByEventPostIdSpecification(Guid eventPostId, params string[] includes)
    {
        Criteria = like => like.EventPostId == eventPostId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetEventPostLikeByEventPostIdSpecification(Guid eventPostId, int pageIndex = 1, int pageSize = 10, params string[] includes)
    {
        Criteria = like => like.EventPostId == eventPostId;
        
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}