using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Marketplace.API.Features.Cities.GetAll;
using Marketplace.API.Features.Towns.GetAllByCityId;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Controllers;

[ApiController, Route("city")]
public class CityController(ISender sender) : ControllerBase
{
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<List<GetAllCitiesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCities()
    {
        var request = new GetAllCitiesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("{cityId:guid}/towns"), Authorize]
    [ProducesResponseType(typeof(Response<List<GetAllTownsByCityIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTownsByCityId(Guid cityId)
    {
        var request = new GetAllTownsByCityIdRequest(cityId);
        var response = await sender.Send(request);
        return Ok(response);
    }
}