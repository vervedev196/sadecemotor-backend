using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("listing_filters")]
public class ClassifiedAdFiltersController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(Response<List<GetClassifiedAdFiltersByTypeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilters(ClassifiedAdFilterType filterType)
    {
        var request = new GetClassifiedAdFiltersByTypeRequest(filterType);
        var response = await sender.Send(request);
        return Ok(response);
    }
}