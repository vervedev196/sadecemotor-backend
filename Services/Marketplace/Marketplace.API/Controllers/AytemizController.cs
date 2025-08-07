using Marketplace.API.Features.Aytemiz.CheckCustomer;
using Marketplace.API.Features.Aytemiz.GetCities;
using Marketplace.API.Features.Aytemiz.GetCounties;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("aytemiz"), AllowAnonymous]
public class AytemizController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Route("cities")]
    [ProducesResponseType(typeof(Response<List<GetCitiesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCities()
    {
        var request = new GetCitiesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet]
    [Route("{countyCode}/counties")]
    [ProducesResponseType(typeof(Response<List<GetCountiesByCityCodeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCountiesByCityCode(string countyCode)
    {
        var request = new GetCountiesByCityCodeRequest(countyCode);
        var response = await sender.Send(request);
        return Ok(response);
    }
    //
    // [HttpGet]
    // [Route("CheckCustomer"),AllowAnonymous]
    // [Obsolete]
    // [ProducesResponseType(typeof(Response<CheckCustomerResponse>), StatusCodes.Status200OK)]
    // public async Task<IActionResult> CheckCustomer()
    // {
    //     var userId = Guid.Parse("6b445c5f-85ab-44b2-98a6-b7010e5cb9e8");
    //     var request = new CheckCustomerRequest(userId);
    //     var response = await sender.Send(request);
    //     
    //     return Ok(response);
    // }
    
}