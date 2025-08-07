using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.GetPosts;

public class GetEventPostRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<GetEventPostRequest, PagedResponse<GetEventPostResponse>>
{
    public async Task<PagedResponse<GetEventPostResponse>> Handle(GetEventPostRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var eventResponse = await elasticEventRepository.GetEventPosts(request.EventId, pageIndex, request.PageSize, cancellationToken);
        var total = 0;
        var postCount = eventResponse.Aggregations.FirstOrDefault(p => p.Key == "posts").Value;
        if (postCount != null)
        {
            total = (int)(postCount as Nest.SingleBucketAggregate).DocCount;
        }

        var posts = new List<EventPost>();
        var hits = eventResponse.Hits.FirstOrDefault(p => p.InnerHits.Keys.Contains("posts"));
        if (hits != null)
        {
            posts = hits.InnerHits.FirstOrDefault().Value.Hits.Documents<EventPost>().ToList();
        }

        var result = mapper.Map<List<GetEventPostResponse>>(posts);
        result = DeterminePostLikes(result, request.AccountId);
        var response = new PagedResponse<GetEventPostResponse>(result, total, request.PageIndex, request.PageSize);

        return response;
    }
    
    private List<GetEventPostResponse> DeterminePostLikes(List<GetEventPostResponse> posts, Guid accountId)
    {
        foreach (var post in posts)
        {
            post.Likes = post.PostLikes.Count;
            post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
            post.Comments = DetermineCommentLikes(post.Comments, accountId);
        }

        return posts;
    }

    private List<GetEventPostResponseComment> DetermineCommentLikes(List<GetEventPostResponseComment> comments, Guid accountId)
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