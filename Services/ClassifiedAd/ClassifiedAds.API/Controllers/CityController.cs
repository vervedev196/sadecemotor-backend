using ClassifiedAds.API.Features.Cities.GetAll;
using ClassifiedAds.API.Features.Towns.GetAllByCityId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("city")]
public class CityController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [OutputCache(Duration = 60, VaryByQueryKeys = new[] { "brandId", "brandModelId" })]
    [ProducesResponseType(typeof(Response<List<GetAllCitiesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCities(Guid? brandId, Guid? brandModelId)
    {
        var request = new GetAllCitiesRequest(brandId, brandModelId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{cityId:guid}/towns"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetAllTownsByCityIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTownsByCityId(Guid cityId)
    {
        var request = new GetAllTownsByCityIdRequest(cityId);
        var response = await sender.Send(request);
        return Ok(response);
    }
}