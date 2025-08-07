using Identity.API.Features.Versions.GetLatest;
using Identity.API.Features.Versions.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("appsettings"), Route("version")]
public class VersionController(ISender sender) : ControllerBase
{
    [HttpGet, Route("latest")]
    [ProducesResponseType(typeof(Response<GetLatestVersionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatestVersion()
    {
        var request = new GetLatestVersionRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPut, Route("latest"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateLatestVersion(UpdateAppVersionRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
}