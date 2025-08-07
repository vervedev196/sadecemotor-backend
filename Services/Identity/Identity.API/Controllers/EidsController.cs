using Identity.API.Features.Eids.Validate;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services.Eids;

namespace Identity.API.Controllers;

[ApiController, Route("eids")]
public class EidsController(ISender sender, IEidsClient eidsClient) : ControllerBase
{
    [HttpGet, Route("authorize")]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    public async Task<IActionResult> AuthorizeWithEids()
    {
        return RedirectPermanent(eidsClient.GetAuthenticationUrl());
    }

    [HttpPost, Route("authorize"), Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> AuthorizeWithEidsCallback([FromQuery] string yetkiKodu)
    {
        var accountId = User.GetUserId();
        var request = new EidsValidationRequest(accountId, yetkiKodu);
        var response = await sender.Send(request);
        return Ok(response);
    }
}