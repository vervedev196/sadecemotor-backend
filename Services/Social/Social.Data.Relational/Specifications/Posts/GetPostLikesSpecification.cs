using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public class GetPostLikesSpecification : BaseSpecification<PostLike>
{
    public GetPostLikesSpecification(Guid postId, int pageIndex = 1, int pageSize = 10, params string[] includes)
    {
        Criteria = postLike => postLike.PostId == postId;
        
        ApplyOrderByDescending(p => p.LikeDate);
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}