using Content.API.Features.AuthorApplications.BecomeAuthor;
using Content.API.Features.AuthorApplications.ChangeStatus;
using Content.API.Features.AuthorApplications.GetAll;
using Content.API.Features.BlogContents.GetAll;
using Content.API.Features.BlogContents.Create;
using Content.API.Features.BlogContents.Get;
using Content.API.Features.BlogContents.GetById;
using Content.API.Features.BlogContents.GetContentOfDay;
using Content.API.Features.BlogContents.SetEmojiPoint;
using Content.API.Features.BlogContents.RemoveCoverImage;
using Content.API.Features.BlogContents.RemoveThumbnailImage;
using Content.API.Features.BlogContents.Search;
using Content.API.Features.BlogContents.Update;
using Content.API.Features.BlogContents.UploadFile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("blog_contents")]
public class BlogContentController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllBlogContentsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTodayContent([FromQuery] GetAllBlogContentsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{contentId}"), Authorize, AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetContentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBlogAccount(Guid contentId)
    {
        var request = new GetContentRequest(contentId, User.GetUserId(), null);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("content"), Authorize, AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetContentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromQuery] Guid? contentId, [FromQuery] string? contentSlug)
    {
        var request = new GetContentRequest(contentId, User.GetUserId(), contentSlug);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("today"), AllowAnonymous]
    [OutputCache(Duration = 300)]
    [ProducesResponseType(typeof(Response<GetContentOfDayResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTodayContent()
    {
        var response = await sender.Send(new GetContentOfDayRequest());
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateBlogContentResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateBlogContentRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { blogContentId = response.Data.Id }, response);
    }

    [HttpPut, Route("{blogContentId:Guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid blogContentId, [FromForm] UpdateBlogContentRequest request)
    {
        request.BlogContentId = blogContentId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpPost, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchBlogContentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchBlogContentRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("detail/{blogContentId:Guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetBlogContentByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid blogContentId)
    {
        var request = new GetBlogContentByIdRequest(blogContentId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Yazarlar
    [HttpGet, Route("become_author"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetBecomeAuthors([FromQuery] GelAllBecomeAuthorsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPost, Route("become_author"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> BecomeAuthor(string email)
    {
        var request = new BecomeAuthorRequest(email);
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpPut, Route("become_author"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> BecomeAuthor(ChangeBecomeAuthorStatus request)
    {
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpPost, Route("{contentId}/set-emoji-point"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetEmojiPoint(Guid contentId, SetEmojiPointRequest request)
    {
        request.BlogContentId = contentId;
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{blogContentId:Guid}/cover_image"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveCoverImage(Guid blogContentId)
    {
        var request = new RemoveBlogContentCoverImageRequest(blogContentId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{blogContentId:Guid}/thumbnail_image"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveThumbnailImage(Guid blogContentId)
    {
        var request = new RemoveBlogContentThumbnailImageRequest(blogContentId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpPost, Route("upload")]
    [ProducesResponseType(typeof(Response<UploadFileResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Upload(IFormFile upload)
    {
        var request = new UploadFileRequest(upload);
        var response = await sender.Send(request);
        return Ok(response);
    }
}