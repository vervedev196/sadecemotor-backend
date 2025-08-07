using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Discovers.GetAll;
using Social.API.Features.Discovers.MarkAsSeen;

namespace Social.API.Controllers;

[ApiController, Route("discovery")]
public class DiscoveryController(ISender sender) : ControllerBase
{
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllDiscoversResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(GetAllDiscoversRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("mark_as_seen/{listingId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAll(Guid listingId)
    {
        var request = new MarkAsSeenRequest(listingId);
        await sender.Send(request);
        return NoContent();
    }
}