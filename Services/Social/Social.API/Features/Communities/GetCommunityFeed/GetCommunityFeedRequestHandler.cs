using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.GetCommunityFeed;

public class GetCommunityFeedRequestHandler(
    ICommunityRepository communityRepository,
    IAccountCommunityRepository accountCommunityRepository,
    IElasticPostRepository elasticPostRepository,
    IMapper mapper) : IRequestHandler<GetCommunityFeedRequest, PagedResponse<GetCommunityFeedResponse>>
{
    public async Task<PagedResponse<GetCommunityFeedResponse>> Handle(GetCommunityFeedRequest request, CancellationToken cancellationToken)
    {
        var communitySpecification = new GetCommunityByIdSpecification(request.CommunityId);
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new CommunityNotFoundException(ErrorMessages.CommunityNotFound);
        }

        if (community.PrivacyType == CommunityPrivacyType.Private)
        {
            var accountCommunitySpecification = new GetAccountCommunitySpecification(request.AccountId, request.CommunityId);
            var accountCommunity = accountCommunityRepository.Get(accountCommunitySpecification);

            if (accountCommunity is not { AcceptanceStatus: CommunityAcceptanceType.Accepted } && request.Role != RoleNames.SuperAdmin)
            {
                throw new ForbiddenException(ErrorMessages.Forbidden);
            }
        }

        var pageIndex = request.PageIndex - 1;
        var postsResponse = await elasticPostRepository.GetPostsByCommunityId(request.CommunityId, request.PostType, request.SortType, pageIndex, request.PageSize, cancellationToken);
        var posts = postsResponse.Hits.Select(post => post.Source);

        var result = mapper.Map<List<GetCommunityFeedResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId);
        var response = new PagedResponse<GetCommunityFeedResponse>(result, (int)postsResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }

    private List<GetCommunityFeedResponse> DeterminePostLikes(List<GetCommunityFeedResponse> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            post.TotalComments = post.Comments.Count;
            var totalComments = post.Comments.Count >= 3 ? 3 : post.Comments.Count;
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.Comments = post.Comments.OrderBy(comment => comment.CreatedAt).ThenBy(comment => comment.Comments.OrderBy(c => c.CreatedAt)).Take(totalComments).ToList();
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<GetCommunityFeedResponseComment> DetermineCommentLikes(List<GetCommunityFeedResponseComment> comments, Guid accountId)
    {
        foreach (var comment in comments)
        {
            comment.Likes = comment.CommentLikes.Count;
            comment.HasLiked = comment.CommentLikes.Exists(like => like.AccountId == accountId);

            for (var i = 0; i < comment.Comments.Count; i++)
            {
                comment.Comments = comment.Comments?.OrderBy(p => p.CreatedAt).ToList();
                comment.Comments = DetermineCommentLikes(comment.Comments, accountId);
            }
        }

        return comments;
    }
}