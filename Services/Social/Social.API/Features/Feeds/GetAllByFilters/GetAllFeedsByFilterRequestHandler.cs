using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Feeds.GetAllByFilters;

public class GetAllFeedsByFilterRequestHandler(IElasticPostRepository elasticPostRepository, IMapper mapper) : IRequestHandler<GetAllFeedsByFilterRequest, PagedResponse<GetAllFeedsByFilterResponse>>
{
    public async Task<PagedResponse<GetAllFeedsByFilterResponse>> Handle(GetAllFeedsByFilterRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var postsResponse = await elasticPostRepository.GetFeedByFilter(request.Keyword, request.PostFilterType, pageIndex, request.PageSize, cancellationToken);
        var posts = postsResponse.Hits.Select(post => post.Source);
        
        var result = mapper.Map<List<GetAllFeedsByFilterResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId);
        foreach (var data in result)
        {
            data.TotalComments = data.Comments?.Count ?? 0;
            var comments = data.Comments?.Take(3).ToList();
            if (comments?.Count > 0)
            {
                data.Comments = comments.ToList();
            }
        }
        
        var response = new PagedResponse<GetAllFeedsByFilterResponse>(result, (int)postsResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }
    
    private List<GetAllFeedsByFilterResponse> DeterminePostLikes(List<GetAllFeedsByFilterResponse> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<GetAllFeedsByFilterResponseComment> DetermineCommentLikes(List<GetAllFeedsByFilterResponseComment> comments, Guid accountId)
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