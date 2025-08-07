using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;
using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Delete;
using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Get;
using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;
using ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Update;
using ClassifiedAds.API.Features.FavoriteClassifiedAds.Create;
using ClassifiedAds.API.Features.FavoriteClassifiedAds.Delete;
using ClassifiedAds.API.Features.FavoriteClassifiedAds.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("favorite_lists")]
public class FavoriteClassifiedAdController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<GetAllFavoriteClassifiedAdListsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllFavoriteClassifiedAdListsRequest();
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("{listId}"), Authorize]
    [ProducesResponseType(typeof(Response<GetAllFavoriteClassifiedAdListsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid listId)
    {
        var request = new GetFavoriteClassifiedAdListsRequest(User.GetUserId(), listId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateFavoriteClassifiedAdListResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateList(CreateFavoriteClassifiedAdListRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetAll), response);
    }
    
    [HttpPut, Route("{listId}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateList(Guid listId, UpdateFavoriteClassifiedAdListRequest request)
    {
        request.ListId = listId;
        request.ModifiedBy = User.GetEmailAddress();
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{listId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteList(Guid listId)
    {
        var request = new DeleteFavoriteClassifiedAdListRequest(listId);
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpGet, Route("{listId:guid}/listings"), Authorize]
    [ProducesResponseType(typeof(Response<GetFavoriteClassifiedAdsByListIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListingsByListId(Guid listId)
    {
        var request = new GetFavoriteClassifiedAdsByListIdRequest(User.GetUserId(), listId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("{listId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<CreateFavoriteClassifiedAdResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(Guid listId, CreateFavoriteClassifiedAdRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        request.FavoriteClassifiedAdListId  = listId;
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetListingsByListId), new { listId = listId }, response);
    }

    // ORTAK
    [HttpDelete, Route("listing/{listingId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid listingId)
    {
        var request = new DeleteFavoriteClassifiedAdRequest(User.GetUserId(), listingId);
        await sender.Send(request);
        return NoContent();
    }
}