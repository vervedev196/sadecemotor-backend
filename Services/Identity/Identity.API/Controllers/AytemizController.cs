using Identity.API.Features.Aytemiz.CheckAytemizCustomer;
using Identity.API.Features.Aytemiz.RegisterAytemizCustomer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("aytemiz"), Authorize]
public class AytemizController(ISender sender) : ControllerBase
{
    [HttpGet, Route("check_customer")]
    [ProducesResponseType(typeof(Response<CheckAytemizCustomerResponse>),StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckAytemizCustomer()
    {
        var accountId = User.GetUserId();
        var request = new CheckAytemizCustomerRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    

    [HttpPost, Route("register_customer")]
    [ProducesResponseType(typeof(Response<RegisterAytemizCustomerResponse>),StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterAytemizCustomer(RegisterAytemizCustomerRequest request)
    {
        var accountId = User.GetUserId();
        request.AccountId = accountId;
        var response = await sender.Send(request);
        return Ok(response);
    }
}