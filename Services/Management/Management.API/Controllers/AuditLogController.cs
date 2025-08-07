using Management.API.Features.Audits.Create;
using Management.API.Features.Audits.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Management.API.Controllers;

[ApiController, Route("logs"), Authorize]
public class AuditLogController(ISender sender) : ControllerBase
{
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(PagedResponse<GetAllAuditLogsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(int pageIndex = 1, int pageSize = 10)
    {
        var roleName = User.GetRoleName();
        var request = new GetAllAuditLogsRequest(roleName, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateAuditLogRequest request)
    {
        request.AccountId = User.GetUserId();
        request.RoleName = User.GetRoleName();
        request.FullName = User.GetFullName();
        request.Email = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
}