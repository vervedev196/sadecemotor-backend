using ClassifiedAds.API.Features.Categories.Search;
using ClassifiedAds.API.Features.Motorcycles.Create;
using ClassifiedAds.API.Features.Motorcycles.Delete;
using ClassifiedAds.API.Features.Motorcycles.GetById;
using ClassifiedAds.API.Features.Motorcycles.Search;
using ClassifiedAds.API.Features.Motorcycles.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("motorcycles")]
public class MotorcyclesController(ISender sender) : ControllerBase
{
    [HttpGet, Route("{motorcycleId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(MassTransit.Response<GetMotorcycleByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid motorcycleId)
    {
        var request = new GetMotorcycleByIdRequest(motorcycleId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(MassTransit.Response<CreateMotorcycleResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateMotorcycleRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { motorcycleId = response.Data?.Id }, response);
    }

    [HttpDelete, Route("{motorcycleId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid motorcycleId)
    {
        var deletedBy = User.GetEmailAddress();
        var request = new DeleteMotorcycleRequest(motorcycleId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }


    [HttpPut, Route("{motorcycleId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid motorcycleId, UpdateMotorcycleRequest request)
    {
        request.MotorcycleId = motorcycleId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
    
    
    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchMotorcycleResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] SearchMotorcycleRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
}