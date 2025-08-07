using Identity.API.Features.Iys.FeedIYS;
using Identity.API.Features.Notifications.GetAll;
using Identity.API.Features.Notifications.Permissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("notifications"), Authorize]
public class NotificationController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(PagedResponse<GetAllNotificationsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(int pageIndex = 1, int pageSize = 15)
    {
        var request = new GetAllNotificationsRequest(pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("account_permissions")]
    [ProducesResponseType(typeof(Response<List<GetAllNotificationPermissionsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountPermissions()
    {
        var accountId = User.GetUserId();
        var request = new GetAllNotificationPermissionsRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("feed-iys")]
    public async Task<IActionResult> FeedIys()
    {
        var request = new FeedIYSRequest();
        await sender.Send(request);
        return Ok();
    }
}