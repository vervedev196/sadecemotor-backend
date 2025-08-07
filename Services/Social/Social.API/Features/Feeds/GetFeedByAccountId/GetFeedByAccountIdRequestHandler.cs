using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Feeds.GetFeedByAccountId;

public class GetFeedByAccountIdRequestHandler(IElasticPostRepository elasticPostRepository, IMapper mapper) : IRequestHandler<GetFeedByAccountIdRequest, PagedResponse<GetFeedByAccountIdResponse>>
{
    public async Task<PagedResponse<GetFeedByAccountIdResponse>> Handle(GetFeedByAccountIdRequest request, CancellationToken cancellationToken)
    {
        if (request.ProfileAccountId != Guid.Empty)
        {
            var identity = await IdentityGrpcClient.GetAccountById(request.ProfileAccountId, cancellationToken);
            if (identity == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }
        }

        var pageIndex = request.PageIndex - 1;
        var id = request.ProfileAccountId == Guid.Empty ? request.AccountId : request.ProfileAccountId;
        var postsResult = await elasticPostRepository.GetFeedByAccountId(id, request.FilterType, pageIndex, request.PageSize, cancellationToken);
        var posts = postsResult.Hits.Select(post => post.Source);

        var result = mapper.Map<List<GetFeedByAccountIdResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId, request.ProfileAccountId);

        var response = new PagedResponse<GetFeedByAccountIdResponse>(result, (int)postsResult.Total, request.PageIndex, request.PageSize);
        return response;
    }

    private List<GetFeedByAccountIdResponse> DeterminePostLikes(List<GetFeedByAccountIdResponse> posts, Guid accountId, Guid profileAccountId)
    {
        foreach (var post in posts)
        {
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.TotalComments = post.Comments.Count;
            post.Comments = post.Comments.Where(c => c.AccountId == profileAccountId).OrderBy(c => c.CreatedAt).ToList();
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<GetFeedByAccountIdResponseComment> DetermineCommentLikes(List<GetFeedByAccountIdResponseComment> comments, Guid accountId)
    {
        foreach (var comment in comments)
        {
            comment.Likes = comment.CommentLikes.Count;
            comment.HasLiked = comment.CommentLikes.Exists(like => like.AccountId == accountId);
            comment.Comments = comment.Comments.OrderBy(c => c.CreatedAt).Take(3).ToList();
            comment.Comments = DetermineCommentLikes(comment.Comments, accountId);
        }

        return comments;
    }
}