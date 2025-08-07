using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Accounts.GetMyListings;

namespace Social.API.Controllers;

[ApiController, Route("accounts")]
public class AccountController(ISender sender) : ControllerBase
{
    [HttpGet, Route("my_listings"), Authorize]
    [ProducesResponseType(typeof(Response<GetMyListingsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyListings()
    {
        var accountId = User.GetUserId();
        var request = new GetMyListingsRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
}