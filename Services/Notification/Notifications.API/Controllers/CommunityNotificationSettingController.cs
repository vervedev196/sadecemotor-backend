using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.API.Features.CommunityNotificationSettings.GetById;
using Notifications.API.Features.CommunityNotificationSettings.Update;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Controllers;

[ApiController, Route("community_notification")]
public class CommunityNotificationSettingController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{communityId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetCommunityNotificationSettingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCommunityNotificationSetting(Guid communityId)
    {
        var accountId = User.GetUserId();
        var request = new GetCommunityNotificationSettingRequest(accountId, communityId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateCommunityNotificationSetting(Guid communityId, UpdateCommunityNotificationSettingRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CommunityId = communityId;
        await sender.Send(request);
        return NoContent();
    }
}