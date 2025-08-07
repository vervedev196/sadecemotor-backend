using Content.API.Features.IYS.FeedIYS;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Content.API.Controllers;

[ApiController, Route("iys"), Authorize]
public class IysController(ISender sender) : ControllerBase
{
    [HttpPost, Route("FeedIys")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FeedIys()
    {
        await sender.Send(new FeedIysRequest());
        return NoContent();
    }

}