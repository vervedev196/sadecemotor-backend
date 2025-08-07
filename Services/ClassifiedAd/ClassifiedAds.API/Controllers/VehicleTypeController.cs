using ClassifiedAds.API.Features.VehicleTypes.Create;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.VehicleTypes.GetAll;
using ClassifiedAds.API.Features.VehicleTypes.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("vehicle_type")]
public class VehicleTypeController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [OutputCache(Duration = 300)]
    [ProducesResponseType(typeof(Response<List<GetAllResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(bool getActive = false)
    {
        var request = new GetAllRequest(getActive);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<CreateVehicleTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromForm] CreateVehicleTypeRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPut, Route("{vehicleTypeId}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<UpdateVehicleTypeResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid vehicleTypeId, [FromForm] UpdateVehicleTypeRequest request)
    {
        request.VehicleTypeId = vehicleTypeId;
        await sender.Send(request);
        return NoContent();
    }
}