using Management.API.Features.Dashboards.GetAll;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Management.API.Controllers;

[ApiController, Route("dashboards")]
public class DashboardController(ISender sender) : ControllerBase
{
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<GetAllDashboardResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var roleName = User.GetRoleName();
        var bearerToken = Request.Headers.Authorization.ToString();
        var request = new GetAllDashboardRequest(roleName, bearerToken);
        var response = await sender.Send(request);
        return Ok(response);
    }
}