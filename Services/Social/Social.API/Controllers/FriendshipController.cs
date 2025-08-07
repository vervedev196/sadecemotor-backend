using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Friendships.Accept;
using Social.API.Features.Friendships.Create;
using Social.API.Features.Friendships.GetMyFriends;
using Social.API.Features.Friendships.GetProfileById;
using Social.API.Features.Friendships.PendingRequests;
using Social.API.Features.Friendships.Remove;
using Social.API.Features.Friendships.RemovePending;

namespace Social.API.Controllers;

[ApiController, Route("friendships")]
public class FriendshipController(ISender sender) :ControllerBase
{
    // ORTAK
    [HttpPost, Route("{accountId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<CreateFriendshipResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(Guid accountId)
    {
        var request = new CreateFriendshipRequest(User.GetUserId(), accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPut, Route("{accountId:guid}/accept"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Accept(Guid accountId)
    {
        var request = new AcceptFriendshipRequest(User.GetUserId(), accountId);
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpDelete, Route("{accountId:guid}/remove_pending"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemovePending(Guid accountId)
    {
        var request = new RemovePendingFriendshipRequest(User.GetUserId(), accountId);
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpDelete, Route("{accountId:guid}/remove"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(Guid accountId)
    {
        var request = new RemoveFriendshipRequest(User.GetUserId(), accountId);
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpGet, Route("{accountId:guid}/profile")]
    [ProducesResponseType(typeof(Response<GetProfileByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfileById(Guid accountId)
    {
        var request = new GetProfileByIdRequest(User.GetUserId(), accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("pending_requests"), Authorize]
    [ProducesResponseType(typeof(Response<List<GetPendingFriendshipResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingRequests()
    {
        var accountId = User.GetUserId();
        var request = new GetPendingFriendshipRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("my_friends"), Authorize]
    [ProducesResponseType(typeof(Response<List<GetMyFriendsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyFriends()
    {
        var accountId = User.GetUserId();
        var request = new GetMyFriendsRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
}