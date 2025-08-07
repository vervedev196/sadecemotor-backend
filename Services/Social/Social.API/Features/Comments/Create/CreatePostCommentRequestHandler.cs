using System.Web;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.Posts;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Comments.Create;

public class CreatePostCommentRequestHandler(IPostRepository postRepository, ICommentRepository commentRepository, MassTransit.IBus bus)
    : IRequestHandler<CreatePostCommentRequest, Response<CreatePostCommentResponse>>
{
    public async Task<Response<CreatePostCommentResponse>> Handle(CreatePostCommentRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        
        var postSpecification = new GetPostByIdSpecification(request.PostId);
        var post = postRepository.Get(postSpecification);

        if (post == null)
        {
            throw new PostNotFoundException(ErrorMessages.PostNotFound);
        }

        Comment parentComment = null;
        if (request.ParentCommentId.HasValue)
        {
            var commentSpecification = new GetCommentByPostIdSpecification(request.PostId, request.ParentCommentId.Value);
            parentComment = commentRepository.Get(commentSpecification);
            if (parentComment == null)
            {
                throw new CommentNotFoundException(ErrorMessages.CommentNotFound);
            }
        }

        var comment = new Comment(request.AccountId, post.PostId, null, request.ParentCommentId, HttpUtility.HtmlEncode(request.Message), request.CreatedBy);
        comment.ChangeAccountInformation(fullName, identity.ImageUrl, identity.UserName);
        commentRepository.Add(comment);

        await commentRepository.SaveAsync(cancellationToken);
        await bus.Publish(new PostUpdated(post.PostId), cancellationToken);
        
        if (post.AccountId != request.AccountId && parentComment?.AccountId != request.AccountId)
        {
            await bus.Publish(new PostCommented(post.PostId, post.AccountId, fullName, identity.ImageUrl), cancellationToken);    
        }
        
        postSpecification = new GetPostByIdSpecification(request.PostId, "Comments");
        post = postRepository.Get(postSpecification);
        
        var result = new CreatePostCommentResponse
        {
            PostId = post.PostId,
            CommentId = comment.CommentId,
            Message = comment.Message,
            CreatedAt = comment.CreatedUtc,
            FullName = comment.FullName,
            ProfilePicture = comment.ProfilePicture?.ToAbsoluteUrl(),
            Username = comment.Username
        };

        var response = new Response<CreatePostCommentResponse>(result);
        return response;
    }
}