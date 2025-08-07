using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.GetPostById;

public class GetEventPostByIdHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<GetEventPostByIdRequest, Response<GetEventPostByIdResponse>>
{
    public async Task<Response<GetEventPostByIdResponse>> Handle(GetEventPostByIdRequest request, CancellationToken cancellationToken)
    {
        var eventResponse = await elasticEventRepository.GetEventPostById(request.EventId, request.EventPostId, cancellationToken);

        if (eventResponse.Hits.Count == 0)
        {
            throw new EventPostNotFoundException(ErrorMessages.EventPostNotFound);
        }
        var eventPost = eventResponse.Hits.First().Source;

        var post = eventPost.EventPosts?.FirstOrDefault(p => p.Id == request.EventPostId);
        if (post == null)
        {
            throw new EventPostNotFoundException(ErrorMessages.EventPostNotFound);
        }
        
        var result = mapper.Map<GetEventPostByIdResponse>(post);
        result = DeterminePostLikes(result, request.AccountId);
        
        var response = new Response<GetEventPostByIdResponse>(result);

        return response;
    }

    private GetEventPostByIdResponse DeterminePostLikes(GetEventPostByIdResponse post, Guid accountId)
    {
        post.Likes = post.PostLikes.Count;
        post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
        post.Comments = DetermineCommentLikes(post.Comments, accountId);

        return post;
    }

    private List<GetEventPostByIdResponseComment> DetermineCommentLikes(List<GetEventPostByIdResponseComment> comments, Guid accountId)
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