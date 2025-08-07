using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Posts.Search;

public class SearchPostRequestHandler(IElasticPostRepository elasticPostRepository, IMapper mapper) : IRequestHandler<SearchPostRequest, PagedResponse<SearchPostResponse>>
{
    public async Task<PagedResponse<SearchPostResponse>> Handle(SearchPostRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var postResponse = await elasticPostRepository.Search(request.Keyword, request.PostFilterType, pageIndex, request.PageSize, cancellationToken);
        var posts = postResponse.Hits.Select(hit => hit.Source);

        var result = mapper.Map<List<SearchPostResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId);
        
        var response = new PagedResponse<SearchPostResponse>(result, (int)postResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }

    private List<SearchPostResponse> DeterminePostLikes(List<SearchPostResponse> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<SearchPostResponseComment> DetermineCommentLikes(List<SearchPostResponseComment> comments, Guid accountId)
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