using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;
using Notifications.API.Features.ClassifiedAdNotificationSettings.Update;
using SadeceMotor.Shared.Extensions;

namespace Notifications.API.Controllers;

[ApiController, Route("listing-notification")]
public class ClassifiedAdNotificationSettingController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{listingId:guid}"), Authorize]
    [ProducesResponseType(typeof(GetByClassifiedAdResponse), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid listingId)
    {
        var request = new GetByClassifiedAdRequest(User.GetUserId(), listingId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPut, Route("{listingId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid listingId, UpdateClassifiedAdNotificationSettingRequest request)
    {
        request.ClassifiedAdId = listingId;
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
}