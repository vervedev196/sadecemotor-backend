using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.PostCommunities;

public sealed class GetPostCommunityByPostIdSpecification : BaseSpecification<PostCommunity>
{
    public GetPostCommunityByPostIdSpecification(Guid postId, params string[] includes)
    {
        Criteria = postCommunity => postCommunity.PostId == postId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetPostCommunityByPostIdSpecification(Guid postId, Guid communityId, params string[] includes)
    {
        Criteria = postCommunity => postCommunity.PostId == postId &&
                                    postCommunity.CommunityId == communityId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}