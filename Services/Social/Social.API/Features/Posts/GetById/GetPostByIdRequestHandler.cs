using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;

namespace Social.API.Features.Posts.GetById;

public class GetPostByIdRequestHandler(
    IElasticPostRepository elasticPostRepository,
    IAccountCommunityRepository accountCommunityRepository,
    IMapper mapper)
    : IRequestHandler<GetPostByIdRequest, Response<GetPostByIdResponse>>
{
    public async Task<Response<GetPostByIdResponse>> Handle(GetPostByIdRequest request,
        CancellationToken cancellationToken)
    {
        var postResponse = await elasticPostRepository.GetPostById(request.PostId, cancellationToken);
        if (postResponse.Total == 0)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        var post = postResponse.Hits.First().Source;

        if (post.ShareType == ElasticPostShareType.PrivateCommunity)
        {
            var membersSpecification = new GetAllCommunityAccountsSpecification(post.PostCommunities.First().Id,
                CommunityAcceptanceType.Accepted, 0, 100000);
            var members = accountCommunityRepository.GetAll(membersSpecification);

            if (request.Role.Contains(RoleNames.SuperAdmin))
            {
                var accepted = members.Any(p =>
                    p.AccountId == request.AccountId && p.AcceptanceStatus == CommunityAcceptanceType.Accepted);

                if (!accepted)
                {
                    throw new ForbiddenException(ErrorMessages.Forbidden);
                }
            }
        }

        var result = mapper.Map<GetPostByIdResponse>(post);
        result = DeterminePostLikes(result, request.AccountId);
        var response = new Response<GetPostByIdResponse>(result);

        return response;
    }

    private GetPostByIdResponse DeterminePostLikes(GetPostByIdResponse post, Guid accountId)
    {
        post.Likes = post.PostLikes.Count;
        post.HasLiked = post.PostLikes.Exists(like => like.AccountId == accountId);
        post.Comments = DetermineCommentLikes(post.Comments, accountId);
        return post;
    }

    private List<GetPostByIdResponseComment> DetermineCommentLikes(List<GetPostByIdResponseComment> comments,
        Guid accountId)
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