using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Albums.AddImage;
using Social.API.Features.Albums.Create;
using Social.API.Features.Albums.Delete;
using Social.API.Features.Albums.DeleteImage;
using Social.API.Features.Albums.GetAll;
using Social.API.Features.Albums.GetById;
using Social.API.Features.Albums.GetDefaultAlbum;
using Social.API.Features.Albums.GetDefaultAlbumByAccountId;
using Social.API.Features.Albums.MarkAsDefault;
using Social.API.Features.Albums.Update;
using Social.API.Features.Albums.Upload;

namespace Social.API.Controllers;

[ApiController, Route("albums")]
public class AlbumController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<List<GetAllAlbumsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllAlbumsRequest(User.GetUserId());
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{albumId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetAlbumByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid albumId)
    {
        var request = new GetAlbumByIdRequest(User.GetUserId(), albumId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateAlbumResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(CreateAlbumRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("account-album/{accountId:guid}")]
    [ProducesResponseType(typeof(Response<GetDefaultAlbumByAccountIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDefaultAlbumByAccountId(Guid accountId)
    {
        var request = new GetDefaultAlbumByAccountIdRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPut, Route("{albumId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid albumId, UpdateAlbumRequest request)
    {
        request.AlbumId = albumId;
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{albumId:guid}/mark_album_as_default"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAsDefault(Guid albumId)
    {
        var request = new MarkAlbumAsDefaultRequest(User.GetUserId(), albumId);
        await sender.Send(request);
        return NoContent();
    }

    [HttpPost, Route("{albumId:guid}/upload"), Authorize]
    [ProducesResponseType(typeof(Response<UploadAlbumImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Upload(Guid albumId, IFormFile file)
    {
        var accountId = User.GetUserId();
        var request = new UploadAlbumImageRequest(accountId, albumId, file);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPost, Route("add_image"), Authorize]
    [ProducesResponseType(typeof(Response<AddAlbumImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddImage(IFormFile file)
    {
        var accountId = User.GetUserId();
        var request = new AddAlbumImageRequest(accountId, file);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("default"), Authorize]
    [ProducesResponseType(typeof(Response<GetDefaultAlbumResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDefaultAlbum()
    {
        var request = new GetDefaultAlbumRequest(User.GetUserId());
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpDelete, Route("{albumId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid albumId)
    {
        var accountId = User.GetUserId();
        var request = new DeleteAlbumRequest(accountId, albumId);
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpDelete, Route("{albumId:guid}/image/{imageId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteImage(Guid albumId, Guid imageId)
    {
        var accountId = User.GetUserId();
        var request = new DeleteAlbumImageRequest(accountId, albumId, imageId);
        await sender.Send(request);
        return NoContent();
    }
}