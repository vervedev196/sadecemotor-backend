using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notifications.API.Features.AccountNotification.Delete;
using Notifications.API.Features.AccountNotification.GetAll;
using Notifications.API.Features.AccountNotification.GetAllByGrouping;
using Notifications.API.Features.AccountNotification.GetStats;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Controllers;

[ApiController, Route("notifications")]
public class AccountNotificationController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<List<GetAllNotificationsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(NotificationModuleType moduleType, int pageIndex, int pageSize)
    {
        var accountId = User.GetUserId();
        var request = new GetAllNotificationsRequest(accountId, moduleType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("group-by-date"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<List<GetAllNotificationsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistoryByDate(NotificationModuleType moduleType, int pageIndex, int pageSize)
    {
        var accountId = User.GetUserId();
        var request = new GetAllByGroupingNotificationsRequest(accountId, moduleType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("stats"), Authorize]
    [ProducesResponseType(typeof(Response<GetNotificationStatsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory([FromQuery] NotificationModuleType moduleType)
    {
        var accountId = User.GetUserId();
        var request = new GetNotificationStatsRequest(moduleType, accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpDelete, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetHistory([FromBody] DeleteAccountNotificationRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
}