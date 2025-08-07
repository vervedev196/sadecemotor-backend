using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.CmsGetAllAcceleratePackages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("cms")]
public class CmsController(ISender sender) : ControllerBase
{
    [HttpGet, Route("product-types"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<CmsGetAllAcceleratePackagesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new CmsGetAllAcceleratePackagesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
}