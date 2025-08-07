using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;


namespace Social.API.Features.Feeds.GetAll;

public class GetAllFeedsRequestHandler(IElasticPostRepository postRepository, IMapper mapper) : IRequestHandler<GetAllFeedsRequest, PagedResponse<GetAllFeedsResponse>>
{
    public async Task<PagedResponse<GetAllFeedsResponse>> Handle(GetAllFeedsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var postsResponse = await postRepository.GetFeed(request.PostFilterType, pageIndex, request.PageSize, cancellationToken);
        var posts = postsResponse.Hits.Select(post => post.Source);

        var result = mapper.Map<List<GetAllFeedsResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId);
        foreach (var data in result)
        {
            data.TotalComments = data.Comments?.Count ?? 0;
            var comments = data.Comments?.OrderBy(p => p.CreatedAt).ToList();
            if (comments?.Count > 0)
            {
                data.Comments = comments.OrderBy(p => p.CreatedAt).ThenBy(p => p.Comments?.OrderBy(pp => pp.CreatedAt)).Take(3).ToList();
            }
        }
        
        var response = new PagedResponse<GetAllFeedsResponse>(result, (int)postsResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }

    private List<GetAllFeedsResponse> DeterminePostLikes(List<GetAllFeedsResponse> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<GetAllFeedsResponseComment> DetermineCommentLikes(List<GetAllFeedsResponseComment> comments, Guid accountId)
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