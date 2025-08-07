using Identity.Data.Relational.Enums;
using Identity.API.Features.AccountPackages.Check;
using Identity.API.Features.AccountPackages.GetActivePackageByType;
using Identity.API.Features.Packages.GetByPackageType;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("packages")]
public class PackageController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<List<GetPackagesByTypeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(PackageType packageType)
    {
        var request = new GetPackagesByTypeRequest(packageType);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("check"), Authorize]
    [ProducesResponseType(typeof(Response<CheckAccountPackageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Check(PackageFeatureType packageActionType)
    {
        var request = new CheckAccountPackageRequest(User.GetUserId(), packageActionType);
        var response = await sender.Send(request);
        return Ok(response);
    }
   
    // ORTAK
    [HttpGet, Route("active"), Authorize]
    [ProducesResponseType(typeof(Response<GetActivePackageByTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Active(PackageType packageType)
    {
        var request = new GetActivePackageByTypeRequest(User.GetUserId(), packageType);
        var response = await sender.Send(request);
        return Ok(response);
    }
}