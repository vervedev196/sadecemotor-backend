using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Comments.Create;
using Social.API.Features.Comments.Delete;
using Social.API.Features.Comments.Dislikes;
using Social.API.Features.Comments.Likes;
using Social.API.Features.Posts.Complain;
using Social.API.Features.Posts.GetComplainedPosts;
using Social.API.Features.Posts.Create;
using Social.API.Features.Posts.Delete;
using Social.API.Features.Posts.Dislikes;
using Social.API.Features.Posts.ElasticSearchReIndex;
using Social.API.Features.Posts.GetById;
using Social.API.Features.Posts.GetPostLikes;
using Social.API.Features.Posts.HasNewPosts;
using Social.API.Features.Posts.Likes;
using Social.API.Features.Posts.Search;
using Social.API.Features.Posts.Share;
using Social.API.Features.Posts.ShareWithDirectMessage;
using Social.API.Features.Posts.Upload;

namespace Social.API.Controllers;

[ApiController, Route("posts")]
public class PostController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreatePostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePost(CreatePostRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{postId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetPostByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPostById(Guid postId)
    {
        var roleName = User.GetRoleName();
        var accountId = User.GetUserId();
        var request = new GetPostByIdRequest(accountId, postId, roleName);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{postId:guid}/share"), Authorize]
    [ProducesResponseType(typeof(Response<PostShareResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Share(Guid postId, PostShareRequest request)
    {
        request.AccountId = User.GetUserId();
        request.PostId = postId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("{postId:guid}/share_with_direct_message"), Authorize]
    [ProducesResponseType(typeof(Response<ShareWithDirectMessageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ShareWithDirectMessage(Guid postId, ShareWithDirectMessageRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("{postId:guid}/likes"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetPostLikesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLikes(Guid postId, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetPostLikesRequest(accountId, postId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{postId:guid}/like"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LikePost(Guid postId)
    {
        var accountId = User.GetUserId();
        var request = new LikePostRequest(accountId, postId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{postId:guid}/dislike"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DislikePost(Guid postId)
    {
        var accountId = User.GetUserId();
        var request = new DislikePostRequest(accountId, postId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{postId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid postId)
    {
        var accountId = User.GetUserId();
        var roleName = User.GetRoleName();
        var request = new DeletePostRequest(accountId, postId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("search"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchPostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchPostRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("images"), Authorize]
    [ProducesResponseType(typeof(Response<UploadImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        var accountId = User.GetUserId();
        var createdBy = User.GetFullName();
        var request = new UploadImageRequest(accountId, file, createdBy);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{postId:guid}/comments"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<CreatePostCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateComment(Guid postId, CreatePostCommentRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        request.PostId = postId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{postId:guid}/comments/{commentId:guid}/like"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LikeComment(Guid postId, Guid commentId)
    {
        var accountId = User.GetUserId();
        var request = new LikeCommentRequest(accountId, commentId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{postId:guid}/comments/{commentId:guid}/dislike"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DislikeComment(Guid postId, Guid commentId)
    {
        var accountId = User.GetUserId();
        var request = new DislikeCommentRequest(accountId, commentId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{postId:guid}/comments/{commentId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteComment(Guid postId, Guid commentId)
    {
        var accountId = User.GetUserId();
        var roleName = User.GetRoleName();
        var request = new DeletePostCommentRequest(accountId, postId, commentId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("{postId:guid}/comments/{commentId:guid}/comment"), Authorize]
    [ProducesResponseType(typeof(Response<CreatePostCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateChildComment(Guid postId, Guid commentId, CreatePostCommentRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        request.PostId = postId;
        request.ParentCommentId = commentId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("complained-posts"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedPostsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplainedPosts(int pageIndex, int pageSize)
    {
        var request = new GetComplainedPostsRequest(pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{postId:guid}/complaint"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedPostsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Complaint(Guid postId, PostComplainRequest request)
    {
        request.AccountId = User.GetUserId();
        request.PostId = postId;
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPost, Route("has-new-posts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> HasNewPosts(HasNewPostsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("es/re-index")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReIndex()
    {
        var request = new ElasticSearchReIndexRequest();
        await sender.Send(request);
        return NoContent();
    }
}