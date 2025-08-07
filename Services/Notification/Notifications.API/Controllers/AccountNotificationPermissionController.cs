using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.API.Features.AccountNotificationPermission.GetByModule;
using Notifications.API.Features.AccountNotificationPermission.UpdateAllPermission;
using Notifications.API.Features.AccountNotificationPermission.UpdatePermission;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Controllers;

[ApiController, Route("notification-permission")]
public class AccountNotificationPermissionController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<List<GetNotificationPermissionsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(NotificationModuleType moduleType)
    {
        var accountId = User.GetUserId();
        var request = new GetNotificationPermissionsRequest(accountId, moduleType);
        var response = await sender.Send(request);
        return Ok(response);
    }
   
    // ORTAK
    [HttpPut, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetHistory([FromBody] UpdateNotificationPermissionRequest request)
    {
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpPut, Route("all"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetHistory([FromBody] UpdateAllNotificationPermissionRequest request)
    {
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
}